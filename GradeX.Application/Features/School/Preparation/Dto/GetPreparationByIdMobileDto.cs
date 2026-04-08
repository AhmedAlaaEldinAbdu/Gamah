

namespace GradeX.Application.Features.School.Preparation.Dto
{
    public class GetPreparationByIdMobileDto
    {
            public Guid Id { get; set; }
            public int? PreparationNumber { get; set; }
            public Guid SchoolBrancheId { get; set; }
            public DateTime PreparationDate { get; set; }

            public Guid? GradeId { get; set; }
            public string? GradeName { get; set; }
            public List<PreparationClassRoomMobileDto>? ClassRooms { get; set; } = new List<PreparationClassRoomMobileDto>();

            public Guid? MaterialId { get; set; }
            public string? MaterialName { get; set; }

            public string Topic { get; set; }


            public Guid? BookId { get; set; }
            public string? BookName { get; set; }

            public int? FromPage { get; set; }
            public int? ToPage { get; set; }

            public string Content { get; set; }

            public List<PreparationAttachmentDto>? Attachments { get; set; } = new List<PreparationAttachmentDto>();
            public Guid Createdby { get; set; }
            public string? CreatedName { get; set; }
        
    }
    public class PreparationClassRoomMobileDto
    {
        public Guid Id { get; set; }
        public Guid ClassRoomId { get; set; }
        public string? Name { get; set; }
    }
}
