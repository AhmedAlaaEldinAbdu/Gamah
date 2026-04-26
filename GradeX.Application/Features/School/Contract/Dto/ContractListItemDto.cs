namespace GradeX.Application.Features.School.Contract.Dto
{
    public class ContractListItemDto : PaginationResultDto
    {
        public IList<ContractItemDto> ContractListItem { get; set; } = new List<ContractItemDto>();
    }

}
