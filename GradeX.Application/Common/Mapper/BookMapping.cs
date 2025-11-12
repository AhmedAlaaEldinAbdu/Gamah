namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void BookMapping()
        {
            CreateMap<CreateBookDto, Book>().ReverseMap();

        }
    }
}
