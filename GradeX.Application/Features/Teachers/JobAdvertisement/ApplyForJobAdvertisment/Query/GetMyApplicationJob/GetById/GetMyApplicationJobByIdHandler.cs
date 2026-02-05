//using GradeX.Application.Common.Response.Exceptions;
//using GradeX.Application.Helpers;
//using GradeX.Domain.Entities.UserManagement;

//namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetById
//{
//    public class GetMyApplicationJobByIdHandler(IUnitOfWork _unitOfWork, ICurrentUser _currentUser)
//        : IRequestHandler<GetMyApplicationJobByIdCommand, TeacherResponseResult<GetMyApplicationJobByIdDto>>
//    {
//        public async Task<TeacherResponseResult<GetMyApplicationJobByIdDto>> Handle(
//            GetMyApplicationJobByIdCommand request,
//            CancellationToken cancellationToken)
//        {
//            var userId = _currentUser.Id.ToString();
//            var user = await _unitOfWork.UserRepository<ApplicationUser>()
//                .GetUserByIdAsync(Guid.Parse(userId));

//            var lang = user?.appLanguage ?? AppLanguage.Arabic;


//            var dto = await _unitOfWork.Repository<TeacherApplicationJob>()
//                .GetAllAsNoTracking(x => x.Id == request.dto.Id)
//                .AsSplitQuery()
//                .Select(application => new GetMyApplicationJobByIdDto
//                {
//                    Id = application.Id,

//                    SchoolBranchId = application.JobAdvertisement.SchoolBranches.Id,
//                    SchoolName = lang.Localize(
//                    application.JobAdvertisement.SchoolBranches.School.NameAr ?? "",
//                    application.JobAdvertisement.SchoolBranches.School.NameEn ?? ""),
//                    Email = application.JobAdvertisement.SchoolBranches.School.Email ?? "",
//                    PhoneNumber = application.JobAdvertisement.SchoolBranches.School.PhoneNumber ?? "",
//                    City = application.JobAdvertisement.SchoolBranches.City ?? "",
//                    Neighborhood = application.JobAdvertisement.SchoolBranches.Neighborhood ?? "",
//                    Region = application.JobAdvertisement.SchoolBranches.Region ?? "",
//                    Street = application.JobAdvertisement.SchoolBranches.Street ?? "",
//                    Latitude = application.JobAdvertisement.SchoolBranches.Latitude ?? 0.00,
//                    Longitude = application.JobAdvertisement.SchoolBranches.Longitude ?? 0.00,
//                    Address = application.JobAdvertisement.SchoolBranches.Address ?? "",

//                    JobAdvertisementId = application.JobAdvertisement.Id,
//                    Salary = application.JobAdvertisement.Salary,
//                    MinimumSalary = application.JobAdvertisement.MinimumSalary ?? 0,
//                    MaximumSalary = application.JobAdvertisement.MaximumSalary ?? 0,
//                    YearsExperience = application.JobAdvertisement.YearsExperience,
//                    WorkShedule = application.JobAdvertisement.WorkShedule,

//                    JobAdvertismentMaterialDto = application.JobAdvertisement.JobAdvertismentMaterials
//                        .Select(m => new GetMyApplicationJobByIdMaterialByDistanceDto
//                        {
//                            MaterialId = m.MaterialId,
//                            MaterialName = m.Material.Name
//                        }).ToList(),

//                    JobAdvertisementSchoolStageDto = application.JobAdvertisement.JobAdvertisementSchoolStage
//                        .Select(s => new GetMyApplicationJobByIdSchoolStageByDistanceDto
//                        {
//                            LKSchoolStageId = s.LKSchoolStageId,
//                            LKSchoolStageName = s.LKSchoolStage.Name
//                        }).ToList()
//                })
//                .FirstOrDefaultAsync(cancellationToken);

//            if (dto == null)
//                throw new NotFoundException("Application Job Not Found");

//            return TeacherResponseResult<GetMyApplicationJobByIdDto>.Success(dto);
//        }
//    }
//}