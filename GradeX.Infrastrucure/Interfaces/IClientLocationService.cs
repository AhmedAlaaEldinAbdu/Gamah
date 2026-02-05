namespace GradeX.Infrastructure.Interfaces
{
    public interface IClientLocationService
    {
        string GetCountryCode(string ipAddress);
    }
}
