namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void MessageMapping()
        {
            CreateMap<CreateMessageDto, Message>()
             .ForMember(d => d.MessageAtachments, o => o.Ignore())
                .ReverseMap();

        }
    }
}
