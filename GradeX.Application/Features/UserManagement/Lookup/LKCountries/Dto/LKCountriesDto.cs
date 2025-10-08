using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.UserManagement.Lookup.LKCountries.Dto
{
    public class LKCountriesDto
    {
        public Guid Id { get; set; }
        public string ArabicName { get; set; }
        public string EnglishName { get; set; }
        public string CountryCode { get; set; }
        public string AreaCode { get; set; }
        public string flag { get; set; }
    }
}
