using GradeX.Application.Features.StudentApplication.Dtos;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace GradeX.Application.Features.StudentApplications.Queries.GetMyStudentApplications
{
    public class GetMyStudentApplicationsHandler(
        IUnitOfWork _unitOfWork, ICurrentUser _currentUser, IStringLocalizer<SharedResource> _localizer,
        ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetMyStudentApplicationsQuery, ResponseResult<GetMyStudentApplicationsDto>>
    {
        public async Task<ResponseResult<GetMyStudentApplicationsDto>> Handle(GetMyStudentApplicationsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();
            var UserId = _currentUser.Id;
            var lang = _currentLanguage.Language;

          
            var query = _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
         .GetAllAsTracking(x => x.CreatedById == UserId 
         && (request.Request.Status == null || x.Status == request.Request.Status) )
          .FilterByDate(request.Request.DateFilterType, request.Request.CustomDate)
         .ToList();

            #region pagination
            var apps = query
                .Skip((request.Request.PageIndex - 1) * request.Request.PageSize)
                .Take(request.Request.PageSize)
                .ToList();
            pagination.PageIndex = request.Request.PageIndex;
            pagination.PageSize = request.Request.PageSize;
            pagination.TotalItems = query.Count;
            pagination.TotalPages = (int)Math.Ceiling(
                pagination.TotalItems / (double)pagination.PageSize);
            #endregion
            var studentIds = apps.Select(a => a.StudentId).ToList();

            var interviews = _unitOfWork.Repository<StudentInterview>()
                .GetAllAsTracking(i => studentIds.Contains(i.StudentId))
                .ToList();

            var items = apps.Select(x => new StudentApplicationDto
            {

                Id = x.Id,
                StudentId = x.StudentId,
                InterviewDto = _unitOfWork.Repository<StudentInterview>()
                            .GetAllAsTracking(i =>
                                i.StudentId == x.StudentId &&
                                i.SchoolBranchesId == x.SchoolBrancheId)
                            .OrderBy(i => i.InterviewDate)
                            .Select(i => new StudentApplicationInterviewDto
                            {
                                InterviewDate = i.InterviewDate,
                                StartTime = i.StartTime,
                                EndTime = i.EndTime,
                            })
                            .FirstOrDefault(),
                SchoolBrancheId = x.SchoolBrancheId,
                SchoolName = lang.Localize(x.SchoolBranche.School.NameAr ?? "", x.SchoolBranche.School.NameEn ?? ""),
                SecondName = x.Student.SecondName,
                FirstName = x.Student.FirstName,
                ThirdName = x.Student.ThirdName,
                FourthName = x.Student.FourthName,
                GradeId = x.GradeId,
                GradeName = lang.Localize(x.Grade.NameAr ?? "", x.Grade.NameEn ?? ""),
                GuardianName = x.GuardianName,
                Status = x.Status,
                StudentPhotoPath = x.StudentPhotoPath,
                HasPreviousSchool = x.HasPreviousSchool,
                PreviousSchoolName = x.PreviousSchoolName,
                GuardianIdentityPath = x.GuardianIdentityPath,
                lKPaymentMethodId = x.lKPaymentMethodId,
                EducationalCustodyPath = x.EducationalCustodyPath,
                Total = x.Total,
                EditRequest = x.EditRequest,
                CreatedDate = x.Created,
                Classroomid = x.Student.ClassroomId,
                TuitionFeesId = x.TuitionFeesId,
                TuitionAmount = x.TuitionFees.TuitionAmount,
                PaymentMethod = lang.Localize(x.lKPaymentMethod.ArabicName ?? "", x.lKPaymentMethod.EnglishName ?? ""),
                VaccinationCertificatePath = x.VaccinationCertificatePath,
                RelationshipType = x.RelationshipType,
                LastEducationCertificatePath = x.LastEducationCertificatePath,
                FatherEducationalCertificatePath = x.FatherEducationalCertificatePath,
                FatherName = x.FatherName,
                FatherIdentityPath = x.FatherIdentityPath,
                MotherEducationalCertificatePath = x.MotherEducationalCertificatePath,
                MotherName = x.MotherName,
                MotherIdentityPath = x.MotherIdentityPath,
                Services = x.TuitionFees.Services.Select(x => lang.Localize(x.NameAr ?? "", x.NameEn ?? "")).ToList(),
                Offers = x.StudentApplicationOffers.Select(o => new StudentOffer
                {
                    Id = o.OfferId,
                    OfferType = o.Offer.OfferType,
                    Amount = o.Offer.Amount,
                    Name = lang.Localize(o.Offer.NameAr ?? "", o.Offer.NameEn ?? ""),
                    Percentage = o.Offer.Percentage,


                }).ToList(),
                PaidServices = x.StudentAspplicationPaidService.Select(s => new StudentPaidService
                {
                    Id = s.TuitionFeesPaidServiceId,
                    Name = lang.Localize(s.TuitionFeesPaidService.NameAr ?? "", s.TuitionFeesPaidService.NameEn ?? ""),
                    Amount = s.TuitionFeesPaidService.Amount,

                }).ToList(),
                Books = x.StudentApplicationBooks.Select(x=> new StudentBooks()
                {
                    Id = x.BookId,
                    Name = x.Book.Name,
                    Price = x.Book.Price,
                    FilePath = x.Book.FilePath,
                    FileName = x.Book.FileName,
                    Code = x.Book.Code,
                    
                }).ToList()

            })
        .ToList();


            var response = new GetMyStudentApplicationsDto
            {
                StudentApplicationDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetMyStudentApplicationsDto>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}