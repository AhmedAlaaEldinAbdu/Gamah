

public class GetAllNoteDto : PaginationResultDto
{
    public List<NoteDto> NoteDto { get; set; } = new List<NoteDto>();

}

