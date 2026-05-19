
using GradeX.Application.Features.StudentApplication.Queries.GetAll;

namespace GradeX.Application.Features.StudentApplications.Queries.GetAll
{
    public class GetAllStudentApplicationHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer) : IRequestHandler<GetAllStudentApplicationsQuery, ResponseResult<GetAllStudentApplicationsResponse>>
    {


        public async Task<ResponseResult<GetAllStudentApplicationsResponse>> Handle(GetAllStudentApplicationsQuery request, CancellationToken cancellationToken)
        {
            var pagination = new PaginationResultDto();

            var items = _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
                       .GetAllAsTracking(x =>
                       x.SchoolBrancheId==request.Request.SchoolBranchesId &&
                       (request.Request.LKSchoolStageId == null || x.Grade.LKSchoolStageId == request.Request.LKSchoolStageId) &&
                       (request.Request.Status == null || x.Status == request.Request.Status) &&
                       (string.IsNullOrEmpty(request.Request.Search) ||
                       x.Student.FirstName.Contains(request.Request.Search) ||
                       x.Student.SecondName.Contains(request.Request.Search) ||
                       x.Student.ThirdName.Contains(request.Request.Search) ||
                       x.Student.FourthName.Contains(request.Request.Search)
                       ),
                       request.Request.PageIndex, request.Request.PageSize, ref pagination)
                      .Select(x => new GetAllStudentApplicationDto
                      {
                          Id = x.Id,
                          StudentId = x.StudentId,
                          SecondName = x.Student.SecondName,
                          FirstName = x.Student.FirstName,
                          ThirdName = x.Student.ThirdName,
                          FourthName = x.Student.FourthName,
                          Created = x.Created,
                          Status = x.Status,
                          StudentPhotoPath = x.StudentPhotoPath,
                          HasPreviousSchool = x.HasPreviousSchool,
                          PreviousSchoolName = x.PreviousSchoolName,
                          GuardianIdentityPath = x.GuardianIdentityPath,
                          EducationalCustodyPath = x.EducationalCustodyPath,
                          VaccinationCertificatePath = x.VaccinationCertificatePath,
                          LastEducationCertificatePath = x.LastEducationCertificatePath,
                          FatherIdentityPath = x.FatherIdentityPath,
                          FatherName =x.FatherName,
                          FatherEducationalCertificatePath = x.FatherEducationalCertificatePath,
                          MotherIdentityPath = x.MotherIdentityPath,
                          MotherName =x.MotherName,
                          MotherEducationalCertificatePath  =x.MotherEducationalCertificatePath,
                          LKSchoolStageId = x.Student.Grade.LKSchoolStageId,
                          LKSchoolStageNameEn = x.Grade.LKSchoolStage != null ? x.Grade.LKSchoolStage.EnglishName : null,
                          LKSchoolStageNameAr = x.Grade.LKSchoolStage != null ? x.Grade.LKSchoolStage.ArabicName : null,


                      })
                        .ToList();


            var response = new GetAllStudentApplicationsResponse
            {
                ApplicationDtos = items,
                TotalItems = pagination.TotalItems,
                TotalPages = pagination.TotalPages,
                PageIndex = pagination.PageIndex,
                PageSize = pagination.PageSize
            };

            return ResponseResult<GetAllStudentApplicationsResponse>.Success(response, _localizer["RETRIEVED_SUCCESSFULLY"]);
        }
    }

}