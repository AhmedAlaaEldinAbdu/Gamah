
using GradeX.Domain.Enums;
using Microsoft.AspNetCore.Http;

public class CreateBookDto
{
    public string Name { get; set; }
    public string Code { get; set; }
    public double Price { get; set; }
    public string FileName { get; set; }
    public Guid? SchoolBranchesId { get; set; }
    public IFormFile FilePath { get; set; }
    public int TotalQuantity { get; set; }

    // بيانات BookGrade 
    public Guid GradeId { get; set; }
    public Guid MaterialId { get; set; }
    public int Number { get; set; }
    public PackageType PackageType { get; set; }
    public PriceView PriceView { get; set; }

}


