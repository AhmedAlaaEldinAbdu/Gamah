using GradeX.Application.Features.School.JobAdvertisment.Dto;

public class GetAllJobAdvertismentDto : PaginationResultDto
{
    public List<JobAdvertismentDto> JobAdvertismentDto {  get; set; } = new List<JobAdvertismentDto>();
}


