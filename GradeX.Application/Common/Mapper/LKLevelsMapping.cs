namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void LKLevelsMapping()
        {
            CreateMap<CreateLeaveDto, LKLevel>().ReverseMap();
        }
    }
}
