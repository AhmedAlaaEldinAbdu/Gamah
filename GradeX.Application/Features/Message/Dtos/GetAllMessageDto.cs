

public class GetAllMessageDto : PaginationResultDto
{
    public List<MessageDto> MessageDto { get; set; } = new List<MessageDto>();

}

