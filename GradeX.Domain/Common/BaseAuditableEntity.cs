using System;

namespace GradeX.Domain.Common;

public abstract class BaseAuditableEntity<T> : BaseEntity<T>
{
    public DateTime Created { get; set; }
    public T CreatedById { get; set; }
    public DateTime? LastModified { get; set; }
    public T? LastModifiedById { get; set; }
    public bool IsDeleted { get; set; } = false;
}

public abstract class BaseAuditableEntity : BaseAuditableEntity<Guid>
{
}
