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
public enum MaterialLevel
{
    Easy = 1,
    Medium = 2,
    Hard = 3
}
public enum BookStatus
{
    Available = 1,     // متوفر
    NotAvailable = 2   // غير متوفر
}
public enum PackageType
{
    Single = 1,   // فردي
    Group = 2     // مجموعة
}
public enum PriceView
{
    Single = 1,   // فردي
    Group = 2     // مجموعة
}
public enum RelationshipType
{
    Father = 1,            // الأب
    Mother = 2,            // الأم
    Brother = 3,           // الأخ
    Sister = 4,            // الأخت
    GrandFather = 5,       // الجد
    GrandMother = 6,      // الجدة
    UncleFromFather = 7,  // العم
    UncleFromMother = 8,  // الخال
    AuntFromFather = 9,   // العمة
    AuntFromMother = 10,   // الخالة

}
public enum Days
{
    Sunday = 1,
    Monday = 2,
    Tuesday = 3,
    Wednesday = 4,
    Thursday = 5,
    Friday = 6,
    Saturday = 7
}

