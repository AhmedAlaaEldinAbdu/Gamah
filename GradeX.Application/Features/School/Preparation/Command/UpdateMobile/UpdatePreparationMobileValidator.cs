namespace GradeX.Application.Features.School.Preparation.Command.UpdateMobile
{
    public class UpdatePreparationMobileValidator : AbstractValidator<UpdatePreparationMobileCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePreparationMobileValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _localizer)

        {
            _unitOfWork = unitOfWork;

            RuleFor(s => s)
             .Must(s =>
             {
                 var entity = _unitOfWork.Repository<Domain.Entities.School.Preparation>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Id).FirstOrDefault();

                 return entity != null;

             }).WithMessage(_localizer["NOT_FOUND"])
            .Must(s =>
            {
                var entity = _unitOfWork.Repository<Domain.Entities.School.SchoolBranches>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.SchoolBrancheId).FirstOrDefault();

                return entity != null;

            }).WithMessage(_localizer["SCHOOL_NOT_FOUND"])
           .Must(s =>
           {
               var entity = _unitOfWork.Repository<Domain.Entities.Education.Grade>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.GradeId).FirstOrDefault();

               return entity != null;

           }).WithMessage(_localizer["GRADE_NOT_FOUND"])
           .Must(s =>
           {
               if (s.Request.BookId == null)
               {
                   return true;
               }
               var entity = _unitOfWork.Repository<Domain.Entities.Books.Book>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.BookId).FirstOrDefault();

               return entity != null;

           }).WithMessage(_localizer["BOOK_NOT_FOUND"])
           .Must(s =>
           {
               var entity = _unitOfWork.Repository<Domain.Entities.Education.Material>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.MaterialId).FirstOrDefault();

               return entity != null;

           }).WithMessage(_localizer["MATERIAL_NOT_FOUND"])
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
          .WithMessage(_localizer["CLASSROOM_NOT_FOUND"]);
        }
    }
}
