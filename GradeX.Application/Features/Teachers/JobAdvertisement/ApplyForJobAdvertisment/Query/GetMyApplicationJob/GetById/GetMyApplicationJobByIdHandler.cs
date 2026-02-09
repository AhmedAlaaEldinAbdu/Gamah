using GradeX.Application.Common.Response.Exceptions;
using GradeX.Application.Helpers;
using GradeX.Infrastructure.Interfaces;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetById
{
    public class GetMyApplicationJobByIdHandler(
        IUnitOfWork _unitOfWork, ICurrentLanguage _currentLanguage)
        : IRequestHandler<GetMyApplicationJobByIdQuery, TeacherResponseResult<GetMyApplicationJobByIdDto>>
    {
        public async Task<TeacherResponseResult<GetMyApplicationJobByIdDto>> Handle(
            GetMyApplicationJobByIdQuery request,
            CancellationToken cancellationToken)
        {
            var lang = _currentLanguage.Language;


            var dto = await _unitOfWork.Repository<ApplicationsJobAdvertisement>()
                .GetAllAsNoTracking(x => x.Id == request.ApplicationJobId)
                .AsSplitQuery()
                .Select(application => new GetMyApplicationJobByIdDto
                {
                    Id = application.Id,

                    SchoolBranchId = application.JobAdvertisement.SchoolBranches.Id,
                    SchoolName = lang.Localize(
                    application.JobAdvertisement.SchoolBranches.School.NameAr ?? "",
                    application.JobAdvertisement.SchoolBranches.School.NameEn ?? ""),
                    Email = application.JobAdvertisement.SchoolBranches.School.Email ?? "",
                    PhoneNumber = application.JobAdvertisement.SchoolBranches.School.PhoneNumber ?? "",
                    City = application.JobAdvertisement.SchoolBranches.City ?? "",
                    Neighborhood = application.JobAdvertisement.SchoolBranches.Neighborhood ?? "",
                    Region = application.JobAdvertisement.SchoolBranches.Region ?? "",
                    Street = application.JobAdvertisement.SchoolBranches.Street ?? "",
                    Latitude = application.JobAdvertisement.SchoolBranches.Latitude ?? 0.00,
                    Longitude = application.JobAdvertisement.SchoolBranches.Longitude ?? 0.00,
                    Address = application.JobAdvertisement.SchoolBranches.Address ?? "",

                    JobAdvertisementId = application.JobAdvertisement.Id,
                    ApplicationStatus = (ApplicationStatus)application.JobAdvertisement.ApplicationsJobAdvertisements.Where(a => a.Id == application.Id).Select(a => a.ApplicationStatus).FirstOrDefault(),

                    InterviewId = application.JobAdvertisement.Interviews.Select(j => j.Id).FirstOrDefault(),
                    InterviewDate = application.JobAdvertisement.Interviews.Select(j => j.InterviewDate).FirstOrDefault(),
                    StartTime = application.JobAdvertisement.Interviews.Select(j => j.StartTime).FirstOrDefault(),
                    EndTime = application.JobAdvertisement.Interviews.Select(j => j.EndTime).FirstOrDefault(),

                    Salary = application.JobAdvertisement.Salary,
                    MinimumSalary = application.JobAdvertisement.MinimumSalary ?? 0,
                    MaximumSalary = application.JobAdvertisement.MaximumSalary ?? 0,
                    YearsExperience = application.JobAdvertisement.YearsExperience,
                    WorkShedule = application.JobAdvertisement.WorkShedule,

                    JobAdvertismentMaterialDto = application.JobAdvertisement.JobAdvertismentMaterials
                        .Select(m => new GetMyApplicationJobByIdMaterialByDistanceDto
                        {
                            MaterialId = m.MaterialId,
                            MaterialName = lang.Localize(
                            m.Material.Name,
                            m.Material.NameEn)
                        }).ToList(),

                    JobAdvertisementSchoolStageDto = application.JobAdvertisement.JobAdvertisementSchoolStage
                        .Select(s => new GetMyApplicationJobByIdSchoolStageByDistanceDto
                        {
                            LKSchoolStageId = s.LKSchoolStageId,
                            LKSchoolStageName = lang.Localize(
                            s.LKSchoolStage.ArabicName,
                            s.LKSchoolStage.EnglishName)
                        }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (dto == null)
                throw new NotFoundException("NOT_FOUND");

            return TeacherResponseResult<GetMyApplicationJobByIdDto>.Success(dto, "RETRIEVED_SUCCESSFULLY");
        }
    }
}