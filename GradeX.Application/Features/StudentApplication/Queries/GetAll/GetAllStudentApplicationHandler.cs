
using RazorLight.Extensions;

namespace GradeX.Application.Features.StudentApplications.Queries.GetAll
{
    public class GetAllStudentApplicationHandler(IUnitOfWork _unitOfWork) : IRequestHandler<GetAllStudentApplicationsQuery, ResponseResult<GetAllStudentApplicationDto>>
    {


        public async Task<ResponseResult<GetAllStudentApplicationDto>> Handle(GetAllStudentApplicationsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<StudentApplication>()
                       .GetAllAsTracking(request.PageIndex, request.PageSize, ref pagination)
                      .Select(x => new StudentApplicationDto
                      {
                          Id = x.Id,
                          StudentId = x.StudentId,
                          SchoolBrancheId = x.SchoolBrancheId,
                          SchoolName = x.SchoolBranche.School.NameEn,
                          SecondName = x.Student.SecondName,
                          FirstName = x.Student.FirstName,
                          ThirdName = x.Student.ThirdName,
                          FourthName = x.Student.FourthName,
                          GradeId = x.GradeId,
                          GradeName = x.Grade.NameEn,
                          GuardianName = x.GuardianName,
                          Status = x.Status,
                          StudentPhotoPath = x.StudentPhotoPath,
                          HasPreviousSchool = x.HasPreviousSchool,
                          PreviousSchoolName = x.PreviousSchoolName,
                          GuardianIdentityPath = x.GuardianIdentityPath,
                          lKPaymentMethodId = x.lKPaymentMethodId,
                          EducationalCustodyPath = x.EducationalCustodyPath,
                          Total = x.Total,
                          TuitionFeesId = x.TuitionFeesId,
                          TuitionAmount = x.TuitionFees.TuitionAmount,
                          PaymentMethod = x.lKPaymentMethod.EnglishName,
                          VaccinationCertificatePath = x.VaccinationCertificatePath,
                          RelationshipType = x.RelationshipType,
                          LastEducationCertificatePath = x.LastEducationCertificatePath,
                          Services = x.TuitionFees.Services.Select(x => x.NameEn).ToList(),
                          Offers = x.StudentApplicationOffers.Select(o=>new StudentOffer
                          {
                              Id = o.OfferId,
                              OfferType=o.Offer.OfferType,
                              Amount=o.Offer.Amount,
                              Name=o.Offer.NameEn,
                              Percentage=o.Offer.Percentage,


                          }).ToList(),
                          PaidServices=x.StudentAspplicationPaidService.Select(s=> new StudentPaidService
                          {
                              Id= s.TuitionFeesPaidServiceId,
                              Name=s.TuitionFeesPaidService.NameEn,
                              Amount=s.TuitionFeesPaidService.Amount,

                          }).ToList(),

                      })
                        .ToList();



            if (!items.Any())
                return ResponseResult<GetAllStudentApplicationDto>.Error("NOT_FOUND");


            var response = new GetAllStudentApplicationDto
            {
                StudentApplicationDto = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllStudentApplicationDto>.Success(response, "RETRIEVED_SUCCESSFULLY");
        }
    }

}