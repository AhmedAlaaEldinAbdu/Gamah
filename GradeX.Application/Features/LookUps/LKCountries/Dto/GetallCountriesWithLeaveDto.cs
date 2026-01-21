using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.LookUps.LKCountries.Dto
{
    public class GetallCountriesWithLeaveDto : PaginationResultDto
    {
        public List<CountriesWithLeaveDto> countriesWithLeaves { get; set; } = new List<CountriesWithLeaveDto>();
    }
}
