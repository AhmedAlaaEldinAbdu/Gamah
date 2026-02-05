using GradeX.Infrastructure.Interfaces;
using MaxMind.GeoIP2;
using Microsoft.AspNetCore.Hosting;

namespace GradeX.Infrastructure.Services
{
    public class ClientLocationService : IClientLocationService
    {
        private readonly string _dbPath;

        public ClientLocationService(IWebHostEnvironment env)
        {
            _dbPath = Path.Combine(
                env.WebRootPath,
                "GeoIP",
                "GeoLite2-Country.mmdb");
        }

        public string GetCountryCode(string ipAddress)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ipAddress))
                    return "DEFAULT";

                // localhost support
                if (ipAddress == "::1" || ipAddress == "127.0.0.1")
                    return "EG"; // dev default

                using var reader = new DatabaseReader(_dbPath);
                var response = reader.Country(ipAddress);

                return response?.Country?.IsoCode ?? "DEFAULT";
            }
            catch
            {
                return "DEFAULT";
            }
        }
    }
}
