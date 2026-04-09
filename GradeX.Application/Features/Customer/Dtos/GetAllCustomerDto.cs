

public class GetAllCustomerDto : PaginationResultDto
{
    public List<CustomerDto> CustomerDto { get; set; } = new List<CustomerDto>();

}

