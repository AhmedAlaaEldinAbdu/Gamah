using GradeX.Application.Features.Education.AcademicSubSystem.Dtos;
using GradeX.Application.Features.UserManagement.Lookup.LKCountries.Dto;
using GradeX.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Education.AcademicSystem.Dtos
{
    public class AcademicSubSystemResponse
    {
        public String Name { get; set; }
        public Guid Id { get; set; }
        public DateTime Created { get; set; }
        public int GradeCount { get; set; }
        public List<AcademicSubSystemDto> AcademicSubSystemDto { get; set; } = new List<AcademicSubSystemDto>();
        public List<LKCountriesDto> LKCountriesDto { get; set; } = new List<LKCountriesDto>();



    }
}
