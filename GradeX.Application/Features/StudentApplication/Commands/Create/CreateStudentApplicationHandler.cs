using GradeX.Application.Features.StudentApplications.Queries.GetById;
using GradeX.Application.Helpers.UploadHelper;
using GradeX.Domain.Entities.Students;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Application.Features.StudentApplications.Commands.Create

{
    public class CreateStudentApplicationHandler(IWebHostEnvironment _hosting, IUnitOfWork _unitOfWork, IMapper _mapper, IMediator _mediator) : IRequestHandler<CreateStudentApplicationCommand, ResponseResult<StudentApplicationDto>>
    {


        public async Task<ResponseResult<StudentApplicationDto>> Handle(CreateStudentApplicationCommand request, CancellationToken cancellationToken)
        {


            var entity = new StudentApplication
            {
                SchoolBrancheId =request.Dto.SchoolBrancheId,
                StudentId=request.Dto.StudentId,
                GradeId=request.Dto.GradeId,
                TuitionFeesId=request.Dto.TuitionFeesId,
                lKPaymentMethodId=request.Dto.lKPaymentMethodId,
                Status = StudentApplicationStatus.Pending,
                Total=request.Dto.Total,
                HasPreviousSchool=request.Dto.HasPreviousSchool,
                PreviousSchoolName=request.Dto.PreviousSchoolName,
                GuardianName=request.Dto.GuardianName,
                InstallmentPlanId=request.Dto.InstallmentPlanId,
                RelationshipType=request.Dto.RelationshipType,
                
                StudentAspplicationPaidService = request.Dto.PaidServiceIds
                .Select(id => new StudentApplicationPaidService { TuitionFeesPaidServiceId = id })
                .ToList(),

                StudentApplicationOffers = request.Dto.OfferIds
                .Select(id => new StudentApplicationOffer { OfferId = id })
                .ToList(),

            };

            if (request.Dto.StudentPhoto != null)
            {
                entity.StudentPhotoPath = await Upload.UploadImage(request.Dto.StudentPhoto, _hosting, "StudentApplication/Images");
            }

            if (request.Dto.EducationalCustody != null)
            {
                entity.EducationalCustodyPath = await Upload.UploadImage(request.Dto.EducationalCustody, _hosting, "StudentApplication/Images");
            }
            if (request.Dto.GuardianIdentity != null)
            {
                entity.GuardianIdentityPath = await Upload.UploadImage(request.Dto.GuardianIdentity, _hosting, "StudentApplication/Images");
            }
            if (request.Dto.VaccinationCertificate != null)
            {
                entity.VaccinationCertificatePath = await Upload.UploadImage(request.Dto.VaccinationCertificate, _hosting, "StudentApplication/Images");
            }
            if (request.Dto.LastEducationCertificate != null)
            {
                entity.LastEducationCertificatePath = await Upload.UploadImage(request.Dto.LastEducationCertificate, _hosting, "StudentApplication/Images");
            }

            await _unitOfWork.Repository<StudentApplication>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentApplicationByIdQuery { Id = entity.Id });

            return ResponseResult<StudentApplicationDto>.Success(dto.Data, "ADDED_SUCCESSFULY");
        }
    }

}
