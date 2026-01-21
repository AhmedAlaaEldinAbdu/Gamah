namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void LeaveMapping()
        {
            CreateMap<CreateLeaveDto, Leave>().ReverseMap();

        }
    }
}
