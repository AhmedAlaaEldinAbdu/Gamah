namespace GradeX.Domain.Enums;

public enum PermissionType
{
    Users = 1,
    Roles = 2,
    Permissions = 3,
}

public enum AcademicSystemType
{
    National = 1, //محلي
    International = 2 //دولي
}

public enum SchoolStatus
{
    Accept = 1, //مقبول
    Reject = 2, //مرفوض
    Pending = 3, //قيد المراجعة
    Deleted = 4 //محذوف
}