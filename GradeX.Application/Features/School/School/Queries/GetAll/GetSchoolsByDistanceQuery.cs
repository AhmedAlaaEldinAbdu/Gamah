using Microsoft.AspNetCore.Identity;

namespace GradeX.Application.Features.School.School.Queries.GetAll
{
    public class GetSchoolsByDistanceQuery
        : IRequest<ResponseResult<GetAllSchooDistancelResponseDto>>
    {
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
        public string Language { get; set; } = "ar";

        public class GetSchoolsByDistanceQueryHandler(
            IUnitOfWork _unitOfWork,
            ICurrentUser _currentUser,
            UserManager<Domain.Entities.UserManagement.ApplicationUser> _userManager)
            : IRequestHandler<GetSchoolsByDistanceQuery, ResponseResult<GetAllSchooDistancelResponseDto>>
        {
            public async Task<ResponseResult<GetAllSchooDistancelResponseDto>> Handle(
                GetSchoolsByDistanceQuery request,
                CancellationToken cancellationToken)
            {
                var lang = request.Language?.ToLower() ?? "ar";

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
                            .Error("USER_LOCATION_NOT_FOUND");

                    userLat = user.Latitude.Value;
                    userLng = user.Longitude.Value;
                }
                #endregion

                var distanceSetting = _unitOfWork
                .Repository<Domain.Entities.SystemSetting>()
                .GetAllAsNoTracking(x => true)
                .Select(x => x.SchoolDistance)
                .FirstOrDefault();

                var branchesQuery = _unitOfWork
                    .Repository<Domain.Entities.School.SchoolBranches>()
                    .GetAllAsNoTracking(b =>
                        !b.IsDeleted &&
                        b.Latitude.HasValue &&
                        b.Longitude.HasValue &&
                        b.School.SchoolStatus == SchoolStatus.Accept);

                #region Filters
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

                if (!string.IsNullOrWhiteSpace(request.SearchName))
                    branchesQuery = branchesQuery.Where(b =>
                        (lang == "en"
                            ? b.School.NameEn
                            : b.School.NameAr)
                        .Contains(request.SearchName));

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
                        SchoolId = b.School.Id,
                        SchoolName = lang == "en" ? b.School.NameEn : b.School.NameAr,
                        TuitionFee = b.TuitionFees
                        .OrderBy(tf => tf.TuitionAmount)
                        .Select(tf => tf.TuitionAmount)
                        .FirstOrDefault()
                    })
                    .ToList();
                #endregion

                #region Calculate Distance
                var withDistance = rawData
                    .Select(x => new
                    {
                        Data = x,
                        DistanceKm = CalculateDistance(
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

                #region 
                var items = page.Select(x => new GetAllSchoolDistaneDto
                {
                    Id = x.Data.BranchId,
                    NameBranch = x.Data.SchoolName,
                    CodeSchoolCity = x.Data.CodeSchoolCity,
                    City = x.Data.City,
                    Neighborhood = x.Data.Neighborhood,
                    Region = x.Data.Region,
                    Street = x.Data.Street,
                    Latitude = x.Data.Latitude,
                    Longitude = x.Data.Longitude,
                    Address = x.Data.Address,
                    DistanceKm = x.DistanceKm,
                    TuitionAmount = x.Data.TuitionFee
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
                    "RETRIEVED_SUCCESSFULLY");
            }

            #region Distance Helpers
            private static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
            {
                const double R = 6371;
                var dLat = ToRadians(lat2 - lat1);
                var dLon = ToRadians(lon2 - lon1);

                var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                        Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                        Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

                var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
                return R * c;
            }

            private static double ToRadians(double angle) =>
                Math.PI * angle / 180.0;
            #endregion
        }
    }
}