namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void LKTeacherLevelMapping()
        {
            CreateMap<CreateLKTeacherLevelDto, LKTeacherLevel>().ReverseMap();

        }
    }
}
