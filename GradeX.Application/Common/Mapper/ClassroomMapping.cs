namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void ClassroomMapping()
        {
            CreateMap<CreateClassroomDto, Classroom>().ReverseMap();

        }
    }
}
