namespace GradeX.Application.Features.LookUps.Language.Command.Delete
{
    public class DeleteLanguageCommand : IRequest<ResponseResult<Guid>>
    {
        public Guid Id { get; set; }
    }
}
