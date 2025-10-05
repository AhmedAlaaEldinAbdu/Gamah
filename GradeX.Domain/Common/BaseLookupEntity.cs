
namespace GradeX.Domain.Common;

public abstract class BaseLookupEntity<T> : BaseEntity<T>
{
    public string ArabicName { get; set; }
    public string EnglishName { get; set; }
    public bool IsDeleted { get; set; } = false;
}

public abstract class BaseLookupEntity : BaseLookupEntity<Guid>
{ }
