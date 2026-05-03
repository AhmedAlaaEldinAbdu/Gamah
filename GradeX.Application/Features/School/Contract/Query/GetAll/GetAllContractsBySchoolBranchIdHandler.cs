using GradeX.Application.Features.School.Contract.Dto;

namespace GradeX.Application.Features.School.Contract.Query.GetAll
{
    public class GetAllContractsBySchoolBranchIdHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _localizer)
    : IRequestHandler<GetAllContractsBySchoolBranchIdQuery, ResponseResult<ContractListItemDto>>
    {
        public async Task<ResponseResult<ContractListItemDto>> Handle(GetAllContractsBySchoolBranchIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var pagination = new PaginationResultDto();

                var items = await _unitOfWork.Repository<Domain.Entities.Parents.Parent>()
                    .GetAllAsNoTracking(
                        where: s => s.Students.Any(st => st.SchoolBrancheId == request.SchoolBranchId) && s.IsSigned == true,
                        pageNumber: request.PageNumber,
                        pageSize: request.PageSize,
                        responseDto: ref pagination,
                        order: x => x.SignedAt!,
                        orderDesc: true)
                    .Select(data => new ContractItemDto
                    {
                        StudentName = data.Students
                        .Where(st => st.SchoolBrancheId == request.SchoolBranchId)
                        .Select(st => $"{st.FirstName} {st.SecondName} {st.ThirdName} {st.FourthName}".Trim())
                        .FirstOrDefault() ?? "",
                        ContractNumber = data.ContractNumber ?? "",
                        SignedAt = data.SignedAt!.Value,
                        PdfUrl = data.ContractPdfUrl ?? ""
                    })
                    .ToListAsync(cancellationToken);

                if (!items.Any())
                    return ResponseResult<ContractListItemDto>.Success(null, _localizer["RETRIEVED_SUCCESSFULLY"]);


                var result = new ContractListItemDto
                {
                    ContractListItem = items,
                    TotalItems = pagination.TotalItems,
                    TotalPages = pagination.TotalPages,
                    PageIndex = pagination.PageIndex,
                    PageSize = pagination.PageSize
                };

                return ResponseResult<ContractListItemDto>.Success(result, _localizer["RETRIEVED_SUCCESSFULLY"]);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
