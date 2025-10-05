namespace GradeX.Application.Common.Dtos;

public class PDFDto
{
    public string LogoBase64 { get; set; }
    public string UserName { get; set; }
    public string Date { get; set; }
    public List<DonationModel> Donations { get; set; }
}

public class DonationModel
{
    public int Index { get; set; }
    public string Name { get; set; }
    public double Amount { get; set; }
    public DateTime Date { get; set; }
}