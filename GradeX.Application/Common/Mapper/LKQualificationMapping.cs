namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void LKQualificationMapping()
        {
            CreateMap<CreateLKQualificationDto, LKQualification>().ReverseMap();

        }
    }
}
