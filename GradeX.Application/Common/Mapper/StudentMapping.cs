namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void StudentMapping()
        {
            CreateMap<CreateStudentDto, Student>().ReverseMap();

        }
    }
}
