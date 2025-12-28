
namespace GradeX.Application.Features.School.Preparation.Command.Update
{
    public class UpdatePreparationValidator : AbstractValidator<UpdatePreparationCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        public UpdatePreparationValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Request.ContentAr)
               .Matches(@"^[\u0600-\u06FF\s]+$")
               .WithMessage("CONTENTAR_MUST_BE_ARABIC");

            RuleFor(x => x.Request.TopicAr)
                .Matches(@"^[\u0600-\u06FF\s]+$")
                .WithMessage("TOPICAR_MUST_BE_ARABIC");

            RuleFor(x => x.Request.ContentEn)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("CONTENTEN_MUST_BE_ENGLISH");

            RuleFor(x => x.Request.TopicEn)
                .NotEmpty().WithMessage("NAME_IS_REQUIRED")
                .Matches(@"^[A-Za-z\s]+$")
                .WithMessage("TOPICEN_MUST_BE_ENGLISH");

            RuleFor(s => s)
             .Must(s =>
             {
                 var entity = _unitOfWork.Repository<Domain.Entities.School.Preparation>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Id).FirstOrDefault();

                 return entity != null;

             }).WithMessage("NotFound")
            .Must(s =>
            {
                var entity = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.SchoolBrancheId).FirstOrDefault();

                return entity != null;

            }).WithMessage("SchoolNotFound")
           .Must(s =>
           {
               var entity = _unitOfWork.LKRepository<Domain.Entities.LookUps.LKSchoolStage>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.LKSchoolStageId).FirstOrDefault();

               return entity != null;

           }).WithMessage("StageNotFound")
           .Must(s =>
           {
               if (s.Request.BookId == null)
               {
                   return true;
               }
               var entity = _unitOfWork.Repository<Domain.Entities.Books.Book>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.BookId).FirstOrDefault();

               return entity != null;

           }).WithMessage("BookNotFound")
           .Must(s =>
           {
               var entity = _unitOfWork.Repository<Domain.Entities.Education.Material>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.MaterialId).FirstOrDefault();

               return entity != null;

           }).WithMessage("MaterialNotFound")
           .Must(s =>
           {
               if (s.Request.ClassRoomIds == null || !s.Request.ClassRoomIds.Any())
                   return false;

               var count = _unitOfWork.Repository<Domain.Entities.Education.Classroom>()
                   .GetAllAsNoTracking(x =>
                       !x.IsDeleted &&
                       s.Request.ClassRoomIds.Contains(x.Id))
                   .Count();

               return count == s.Request.ClassRoomIds.Count;
           })
          .WithMessage("OneOrMoreClassRoomsNotFound");
        }
    }
}
