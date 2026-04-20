using GradeX.Domain.Entities.Parents;
using GradeX.Domain.Entities.School.RegistrationAnouncements;
using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.School.School.Queries.GetAll
{
    public class GetSchoolsByDistanceQuery
        : IRequest<ResponseResult<GetAllSchooDistancelResponseDto>>
    {
        public bool? IsFavorite { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; }
        public Guid? AcademicSystemId { get; set; }
        public SchoolGender? SchoolGender { get; set; }
        public List<Guid>? LKSchoolStageIds { get; set; }
        public decimal? MinTuitionAmount { get; set; }
        public decimal? MaxTuitionAmount { get; set; }
        public bool IsNearset { get; set; } = true;
        public string? SearchName { get; set; }
        public bool? IsAvailableRegistration { get; set; }

        public class GetSchoolsByDistanceQueryHandler(
            IUnitOfWork _unitOfWork,
            ICurrentUser _currentUser,
            UserManager<Domain.Entities.UserManagement.ApplicationUser> _userManager,
            IStringLocalizer<SharedResource> _localizer, ICurrentLanguage _currentLanguage)
            : IRequestHandler<GetSchoolsByDistanceQuery, ResponseResult<GetAllSchooDistancelResponseDto>>
        {
            public async Task<ResponseResult<GetAllSchooDistancelResponseDto>> Handle(
                GetSchoolsByDistanceQuery request,
                CancellationToken cancellationToken)
            {
                try
                {
                    var lang = _currentLanguage.Language;

                    #region User Location
                    double userLat, userLng;

                    if (request.Latitude.HasValue && request.Longitude.HasValue)
                    {
                        userLat = request.Latitude.Value;
                        userLng = request.Longitude.Value;
                    }
                    else
                    {
                        var user = await _userManager.Users
                            .AsNoTracking()
                            .FirstOrDefaultAsync(x => x.Id == _currentUser.Id.ToString(), cancellationToken);

                        if (user == null || user.Latitude == null || user.Longitude == null)
                            return ResponseResult<GetAllSchooDistancelResponseDto>
                                .Error(_localizer["USER_LOCATION_NOT_FOUND"]);

                        userLat = user.Latitude.Value;
                        userLng = user.Longitude.Value;
                    }
                    #endregion

                    var parent = await _unitOfWork
                    .Repository<Domain.Entities.Parents.Parent>()
                    .GetAllAsNoTracking(t => t.UserId == _currentUser.Id.ToString())
                    .FirstOrDefaultAsync(cancellationToken);

                    if (parent == null)
                        return ResponseResult<GetAllSchooDistancelResponseDto>.Error(_localizer["PARENT_NOT_FOUND"]);

                    var branchesQuery = _unitOfWork
                        .Repository<Domain.Entities.School.SchoolBranches>()
                        .GetAllAsNoTracking(b =>
                            !b.IsDeleted &&
                            b.Latitude.HasValue &&
                            b.Longitude.HasValue &&
                            b.School.SchoolStatus == SchoolStatus.Accept);

                    var favorites = await _unitOfWork
                    .Repository<ParentFavoriteSchool>()
                    .GetAllAsNoTracking(f => f.ParentId == parent.Id)
                    .Select(f => new
                    {
                        f.Id,
                        f.SchoolBranchId
                    })
                    .ToListAsync(cancellationToken);

                    var RegistrationAnouncement = await _unitOfWork
                  .Repository<Domain.Entities.School.RegistrationAnouncements.RegistrationAnouncement>()
                  .GetAllAsNoTracking(f => branchesQuery.Any(b => b.Id == f.schoolBranchId) && f.RegistrationAnouncementStatus== RegistrationAnouncementStatus.Valid)
                  .Select(f => new
                  {
                      f.Id,
                      f.schoolBranchId
                  })
                  .ToListAsync(cancellationToken);
                    var distanceSetting = _unitOfWork
                    .Repository<Domain.Entities.SystemSetting>()
                    .GetAllAsNoTracking(x => true)
                    .Select(x => x.SchoolDistance)
                    .FirstOrDefault();


                    #region Filters
                    var registerBranchIds = RegistrationAnouncement
                    .Select(f => f.schoolBranchId)
                    .ToList();

                    if (request.IsAvailableRegistration == true)
                    {
                        branchesQuery = branchesQuery
                            .Where(j => registerBranchIds.Contains(j.Id));
                    }
                    else if (request.IsAvailableRegistration == false)
                    {
                        branchesQuery = branchesQuery
                         .Where(j => !registerBranchIds.Contains(j.Id));
                    }
                    var favoriteBranchIds = favorites
                       .Select(f => f.SchoolBranchId)
                       .ToList();

                    if (request.IsFavorite == true)
                    {
                        branchesQuery = branchesQuery
                            .Where(j => favoriteBranchIds.Contains(j.Id));
                    }
                    else if (request.IsFavorite == false)
                    {
                        branchesQuery = branchesQuery
                         .Where(j => !favoriteBranchIds.Contains(j.Id));
                    }

                    if (request.AcademicSystemId.HasValue)
                        branchesQuery = branchesQuery
                            .Where(b => b.School.AcademicSystemSchools.Any(x => x.AcademicSystemId == request.AcademicSystemId));

                    if (request.SchoolGender.HasValue)
                        branchesQuery = branchesQuery
                            .Where(b => b.School.SchoolGender == request.SchoolGender);

                    if (request.LKSchoolStageIds != null && request.LKSchoolStageIds.Any())
                        branchesQuery = branchesQuery
                            .Where(b => b.School.SchoolStages
                                .Any(ss => request.LKSchoolStageIds.Contains(ss.LKSchoolStageId)));

                    var term = request.SearchName?.Trim();

                    if (!string.IsNullOrWhiteSpace(term))
                    {
                        if (lang == AppLanguage.Arabic)
                        {
                            branchesQuery = branchesQuery.Where(b =>
                                EF.Functions.Like(b.School.NameAr ?? "", $"%{term}%"));
                        }
                        else
                        {
                            branchesQuery = branchesQuery.Where(b =>
                                EF.Functions.Like(b.School.NameEn ?? "", $"%{term}%"));
                        }
                    }

                    if (request.MinTuitionAmount.HasValue)
                        branchesQuery = branchesQuery.Where(b =>
                            b.TuitionFees.Any(tf => tf.TuitionAmount >= request.MinTuitionAmount.Value));

                    if (request.MaxTuitionAmount.HasValue)
                        branchesQuery = branchesQuery.Where(b =>
                            b.TuitionFees.Any(tf => tf.TuitionAmount <= request.MaxTuitionAmount.Value));
                    #endregion

                    #region Projection 
                    var rawData = branchesQuery
                        .Select(b => new
                        {
                            BranchId = b.Id,
                            b.CodeSchoolCity,
                            b.City,
                            b.Latitude,
                            b.Longitude,
                            b.Address,
                            b.Neighborhood,
                            b.Region,
                            b.Street,
                            RegistrationAnouncement = b.RegistrationAnouncement.
                            Select(r => new
                            {
                                r.StartDate,
                                r.EndDate,
                                r.RegistrationAnouncementStatus,

                            }).ToList(),
                            SchoolId = b.School.Id,
                            AcademicSubSystems = b.School.AcademicSubSystemSchools
                            .Select(x => new
                            {
                                Id = x.AcademicSubSystemId,
                                Name = lang.Localize(
                                    x.AcademicSubSystem.NameAr ?? "",
                                    x.AcademicSubSystem.NameEn ?? "")
                            })
                            .ToList(),
                            SchoolName = lang.Localize(b.School.NameAr ?? "", b.School.NameEn ?? ""),
                            TuitionFee = b.TuitionFees
                            .OrderBy(tf => tf.TuitionAmount)
                            .Select(tf => tf.TuitionAmount)
                            .FirstOrDefault(),
                            SchoolImageAttachments = b.School.SchoolBranches
                            .Where(sb => sb.Id == b.Id)
                            .SelectMany(sb => sb.SchoolAttacments)
                            .Select(att => new GetAllSchoolImageAttachmentsDistaneDto
                            {
                                Id = att.Id,
                                AttachmentFile = att.FileUrl
                            })
                            .ToList()
                        })
                        .ToList();
                    #endregion

                    #region Calculate Distance
                    var withDistance = rawData
                        .Select(x => new
                        {
                            Data = x,
                            DistanceKm = DistanceHelpers.CalculateDistance(
                                userLat,
                                userLng,
                                x.Latitude.Value,
                                x.Longitude.Value)
                        });
                    //.Where(x => x.DistanceKm <= distanceSetting);
                    #endregion

                    withDistance = request.IsNearset
                        ? withDistance.OrderBy(x => x.DistanceKm)
                        : withDistance.OrderByDescending(x => x.DistanceKm);

                    #region Pagination
                    var totalItems = withDistance.Count();
                    var totalPages = (int)Math.Ceiling(totalItems / (double)request.PageSize);

                    var page = withDistance
                        .Skip((request.PageIndex - 1) * request.PageSize)
                        .Take(request.PageSize)
                        .ToList();
                    #endregion

                    #region Mapping Dto
                    var items = page.Select(x =>
                    {
                        var favDict = favorites
                        .GroupBy(f => f.SchoolBranchId)
                        .ToDictionary(g => g.Key, g => g.First().Id);
                        var regDict = RegistrationAnouncement
                                .GroupBy(f => f.schoolBranchId)
                                .ToDictionary(g => g.Key, g => g.First().Id);

                        return new GetAllSchoolDistaneDto
                        {
                            IsFavorite = favDict.ContainsKey(x.Data.BranchId),
                            FavoriteId = favDict.GetValueOrDefault(x.Data.BranchId),
                            IsAvailavleRegisteration = regDict.ContainsKey(x.Data.BranchId),
                            AcademicSubSystems = x.Data.AcademicSubSystems
                                .Select(a => new GetAllSchooAcademicSubSystemDto
                                {
                                    Id = a.Id,
                                    Name = a.Name
                                }).ToList(),

                            CodeSchoolCity = x.Data.CodeSchoolCity,
                            Id=x.Data.BranchId,
                            NameBranch=x.Data.SchoolName,
                            City = x.Data.City,
                            Neighborhood = x.Data.Neighborhood,
                            Region = x.Data.Region,
                            Street = x.Data.Street,
                            Latitude = x.Data.Latitude,
                            Longitude = x.Data.Longitude,
                            Address = x.Data.Address,
                            DistanceKm = x.DistanceKm,
                            TuitionAmount = x.Data.TuitionFee,
                            SchoolImageAttachments = x.Data.SchoolImageAttachments
                        };
                    }).ToList();
                    #endregion

                    return ResponseResult<GetAllSchooDistancelResponseDto>.Success(
                        new GetAllSchooDistancelResponseDto
                        {
                            Items = items,
                            TotalItems = totalItems,
                            TotalPages = totalPages,
                            PageIndex = request.PageIndex,
                            PageSize = request.PageSize
                        },
                        _localizer["RETRIEVED_SUCCESSFULLY"]);
                }
                catch (Exception)
                {
                    throw;
                }
                }
        }
    }
}