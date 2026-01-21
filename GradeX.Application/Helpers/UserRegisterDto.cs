using GradeX.Domain.Entities.LookUps;
using GradeX.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Helpers
{
    public class UserRegisterDto
    {
        public string FullName { get; set; }
        public Guid LKCountryId { get; set; }
        public AppLanguage appLanguage { get; set; }
        public UserType UserType { get;  set; }
        public string Email { get; set; }
        public string CountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string ConfiremPassword { get; set; }
        public Guid? RegionId { get; set; }
        public Guid? CityId { get; set; }
        public string? DistrictName { get; set; }
        public string? StreetName { get; set; }
        public string? BuildingNumber { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? LocationUrl { get; set; }
    }
}
