using GradeX.Application.Features.School.Lessons.Command.Edit;


namespace GradeX.Application.Features.School.Lessons.Command.EditMobile
{
    internal class EditLessonMobileValidation : AbstractValidator<EditLessonMobileCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public EditLessonMobileValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> localizer)
        {
            _unitOfWork = unitOfWork;
            _localizer = localizer;
            RuleFor(s => s)
            .Must(s =>
             {
                 if (s.Request.BookId == null)
                 {
                     return true;
                 }
                 var entity = _unitOfWork.Repository<Domain.Entities.Books.Book>().GetAllAsNoTracking(x => !x.IsDeleted && x.Id == s.Request.BookId).FirstOrDefault();

                 return entity != null;

             }).WithMessage(_localizer["BOOK_NOT_FOUND"]);
        }
    }
}
