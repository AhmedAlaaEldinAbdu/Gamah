using GradeX.Application.Features.Teachers.JobAdvertisement.Query.GetAllJobAdvertismentByDistance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GradeX.Application.Features.Teachers.JobAdvertisement.ApplyForJobAdvertisment.Query.GetMyApplicationJob.GetAll
{
    public class GetMyApplicationJobResponse :  PaginationResultDto
    {
        public List<GetMyApplicationJobDto> ApplicationJob { get; set; } = new List<GetMyApplicationJobDto>();

    }
}
