
namespace GradeX.Application.Common.Interfaces
{
    public interface IQRCodeService
    {
        string GenerateQRCodeUrl(string text,string licenseType,string name);
    }
}
