using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;


namespace GradeX.Application.Features.School.ApplicationsJobAdvertisement.Command.Create
{
    public class CreateApplicationsJobAdvertisementValidator : AbstractValidator<CreateApplicationsJobAdvertisementDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateApplicationsJobAdvertisementValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            RuleFor(s => s)
            .Must(s =>
            {
                var entity = _unitOfWork.Repository<Domain.Entities.School.JobAdvertisement>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.JobAdvertisementId).FirstOrDefault();

                return entity != null;

            }).WithMessage("JobAdvertisementNotFound")
           .Must(s =>
           {
               var entity = _unitOfWork.Repository<Domain.Entities.Teachers.Teacher>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.TeacherId).FirstOrDefault();

               return entity != null;

           }).WithMessage("TeacherNotFound")
           .Must(s =>
           {
               var entity = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKSchoolStage>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.LKSchoolStageId).FirstOrDefault();

               return entity != null;

           }).WithMessage("StageNotFound").Must(s =>
           {
               var entity = _unitOfWork.Repository<Domain.Entities.School.ApplicationsJobAdvertisement>().GetAllAsNoTracking(x => !x.IsDeleted && x.TeacherId == s.TeacherId && x.JobAdvertisementId == s.JobAdvertisementId ).FirstOrDefault();

               return entity == null;

           }).WithMessage("AlreadyAppliedForThisJobAdvertisement");
        }

    


    }
}
