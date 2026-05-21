namespace GradeX.Domain.Entities.Books
{
    public class Book : BaseAuditableEntity
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public Guid? SchoolBranchesId { get; set; }
        public virtual SchoolBranches? SchoolBranches { get; set; }
        public double Price { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int TotalQuantity { get; set; }
        public int SoldQuantity { get; set; }
        // عدد النسخ المتبقية (محسوبة)
        public int RemainingQuantity => TotalQuantity - SoldQuantity;
        // الحالة (متوفر / غير متوفر)
        public BookStatus Status
        {
            get
            {
                return RemainingQuantity > 0 ? BookStatus.Available : BookStatus.NotAvailable;
            }
        }
        public Guid BookGradeId { get; set; }
        public virtual BookGrade BookGrade { get; set; }
        public virtual ICollection<TeacherAssignmentBook> Books { get; set; } = new HashSet<TeacherAssignmentBook>();
        public virtual ICollection<Lessons> Lessons { get; set; } = new HashSet<Lessons>();

        public virtual ICollection<Preparation> Preparations { get; set; } = new HashSet<Preparation>(); // التحضير

        public virtual ICollection<StudentApplicationBook> StudentApplicationBooks { get; set; } = new HashSet<StudentApplicationBook>();

    }
}
