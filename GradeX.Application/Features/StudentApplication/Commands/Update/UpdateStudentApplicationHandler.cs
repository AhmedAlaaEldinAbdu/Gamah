using GradeX.Application.Features.StudentApplications.Queries.GetById;

namespace GradeX.Application.Features.StudentApplications.Commands.Update
{
    public class UpdateStudentApplicationHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _localizer, IMediator _mediator) : IRequestHandler<UpdateStudentApplicationCommand, ResponseResult<StudentApplicationDto>>
    {


        public async Task<ResponseResult<StudentApplicationDto>> Handle(UpdateStudentApplicationCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().GetByIdAsync(request.Id);

            if (entity == null)
                return ResponseResult<StudentApplicationDto>.Error(_localizer["NOT_FOUND"]);

            entity.SchoolBrancheId = request.Dto.SchoolBrancheId;
            entity.StudentId = request.Dto.StudentId;
            entity.GradeId = request.Dto.GradeId;
            entity.TuitionFeesId = request.Dto.TuitionFeesId;
            entity.lKPaymentMethodId = request.Dto.lKPaymentMethodId;
            entity.Total = request.Dto.Total;
            entity.Status = request.Status;

           await _unitOfWork.Repository<StudentApplicationPaidService>()
                              .DeleteRangeAsync(entity.StudentAspplicationPaidService);

          await  _unitOfWork.Repository<StudentApplicationOffer>()
                .DeleteRangeAsync(entity.StudentApplicationOffers);

            entity.StudentAspplicationPaidService =
                request.Dto.PaidServiceIds
                    .Select(id => new StudentApplicationPaidService
                    {
                        TuitionFeesPaidServiceId = id
                    })
                    .ToList();

            //entity.StudentApplicationOffers =
            //    request.Dto.OfferIds
            //        .Select(id => new StudentApplicationOffer
            //        {
            //            OfferId = id
            //        })
            //        .ToList();

            if(entity.Status== StudentApplicationStatus.EditRequest)
            {
                entity.Status = StudentApplicationStatus.Edited;
            }


            await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var dto = await _mediator.Send(new GetStudentApplicationByIdQuery { Id = entity.Id });

            return ResponseResult<StudentApplicationDto>.Success(dto.Data, _localizer["UPDATED_SUCCESSFULLY"]);

        }
    }

}