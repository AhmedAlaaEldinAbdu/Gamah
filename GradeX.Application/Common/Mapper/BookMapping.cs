namespace GradeX.Application.Common.Mapper
{
    public partial class MappingProfile
    {
        public void BookMapping()
        {
            CreateMap<CreateBookDto, Book>()
               .ForMember(dest => dest.SoldQuantity, opt => opt.MapFrom(src => 0))
               .ForMember(dest => dest.BookGradeId, opt => opt.Ignore())
               .ForMember(dest => dest.BookGrade, opt => opt.Ignore());

            // Book -> BookDto
            CreateMap<Book, BookDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.FileName, opt => opt.MapFrom(src => src.FileName))
                .ForMember(dest => dest.FilePath, opt => opt.MapFrom(src => src.FilePath))
                .ForMember(dest => dest.TotalQuantity, opt => opt.MapFrom(src => src.TotalQuantity))
                .ForMember(dest => dest.SoldQuantity, opt => opt.MapFrom(src => src.SoldQuantity))
                .ForMember(dest => dest.RemainingQuantity, opt => opt.MapFrom(src => src.RemainingQuantity))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

            // Book -> BookGradeDto
            CreateMap<Book, BookGradeDto>()
                .ForMember(dest => dest.GradeId, opt => opt.MapFrom(src => src.BookGrade.GradeId))
                .ForMember(dest => dest.GradeNameAr, opt => opt.MapFrom(src => src.BookGrade.Grade.NameAr))
                .ForMember(dest => dest.GradeNameEn, opt => opt.MapFrom(src => src.BookGrade.Grade.NameEn))
                .ForMember(dest => dest.MaterialId, opt => opt.MapFrom(src => src.BookGrade.MaterialId))
                .ForMember(dest => dest.MaterialName, opt => opt.MapFrom(src => src.BookGrade.Material.Name))
                .ForMember(dest => dest.Number, opt => opt.MapFrom(src => src.BookGrade.Number))
                .ForMember(dest => dest.PackageType, opt => opt.MapFrom(src => src.BookGrade.PackageType))
                .ForMember(dest => dest.PriceView, opt => opt.MapFrom(src => src.BookGrade.priceView))
                .ForMember(dest => dest.CreatedOn, opt => opt.MapFrom(src => src.Created));

            CreateMap<BookGrade, BookGradeDto>()
                .ForMember(dest => dest.BookDtos, opt => opt.MapFrom(src => src.Books));

        }
    }
}
