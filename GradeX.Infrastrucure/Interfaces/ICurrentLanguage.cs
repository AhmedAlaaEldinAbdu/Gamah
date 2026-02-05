using GradeX.Domain.Enums;

namespace GradeX.Infrastructure.Interfaces
{
    public interface ICurrentLanguage
    {
        AppLanguage Language { get; }
    }
}
