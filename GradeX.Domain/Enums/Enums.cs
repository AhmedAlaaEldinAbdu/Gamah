namespace GradeX.Domain.Enums;
public enum LeaveCategory
{
    Static = 1, // إجازة خاصة بالموظف (سنوية، مرضية، إلخ)
    Official = 2  // إجازة رسمية عامة
}
public enum PermissionType
{
    Users = 1,
    Roles = 2,
    Permissions = 3,
}
public enum AppLanguage
{
    English,//0
    Arabic //1
}
public enum UserType
{
    Admin, 
    Teacher,
    Parent,  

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
public enum SchoolGender
{
    Boys = 1,
    Girls = 2,
    Mixed = 3
}