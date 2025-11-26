namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void InterviewMapping()
        {
            CreateMap<CreateInterviewDto, Interview>().ReverseMap();

        }
    }
}
