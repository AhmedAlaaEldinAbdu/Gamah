
using GradeX.Domain.Enums;

public class BookGradeDto
{
    public Guid GradeBookId { get; set; }
    public Guid GradeId { get; set; }
    public string GradeNameAr { get; set; }
    public string GradeNameEn { get; set; }
    public Guid MaterialId { get; set; }
    public string MaterialName { get; set; }
    public int Number { get; set; }
    public PackageType PackageType { get; set; }
    public PriceView PriceView { get; set; }
    public DateTime CreatedOn { get; set; }

    public virtual ICollection<BookDto> BookDtos { get; set; } = new List<BookDto>();
}
public class BookDto {
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public double Price { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public int TotalQuantity { get; set; }
    public int SoldQuantity { get; set; }
    public int RemainingQuantity { get; set; }
    public BookStatus Status { get; set; }
    public Guid? SchoolBranchesId { get; set; }

}


