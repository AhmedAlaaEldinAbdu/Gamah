


namespace GradeX.Application.Features.School.Invoice.Command.Delete
{
    public class DeleteInvoiceHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer)
        : IRequestHandler<DeleteInvoiceCommand, ResponseResult<DeleteInvoiceResponse>>
    {
        public async Task<ResponseResult<DeleteInvoiceResponse>> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.School.Invoice.Invoice>().GetAllAsTracking(x => x.Id == request.InvoiceId).FirstOrDefault();
            if(entity == null)
            {
                return ResponseResult<DeleteInvoiceResponse>.Error(_localizer["NOT_FOUND"]);
            }
            if(entity.Status != InvoiceStatus.Draft)
            {
                return ResponseResult<DeleteInvoiceResponse>.Error(_localizer["INVOICE_STATUS_NOT_DRAFT"]);

            }
            await _unitOfWork.Repository<Domain.Entities.School.Invoice.Invoice>().DeleteAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return ResponseResult<DeleteInvoiceResponse>.Success( new DeleteInvoiceResponse(),_localizer["DELETED_SUCCESSFULY"]);


        }
    }
}
