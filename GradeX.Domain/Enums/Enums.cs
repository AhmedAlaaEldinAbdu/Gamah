namespace GradeX.Domain.Enums;
public enum LeaveCategory
{
    Static = 1, 
    Official = 2  
}
public enum PermissionType
{
    Users = 1,
    Roles = 2,
    Permissions = 3,
}
public enum AppLanguage
{
    English=1,
    Arabic =2
}
public enum UserType
{
    Admin=1, 
    Teacher=2,
    Parent=3,  

}

//public enum AcademicSystemType
//{
//    National = 1, 
//    International = 2 
//}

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