
using GradeX.Application.Features.School.TuitionFees.Command.Create.Validation;
using GradeX.Application.Features.School.TuitionFees.Dto;
using GradeX.Application.Features.School.TuitionFees.Queries.GetById;
using GradeX.Domain.Entities.LookUps;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.TuitionFees.Command.Update
{
    public class UpdateTuitionFeesHandler(IUnitOfWork _unitOfWork, IMediator _mediator) :
        IRequestHandler<UpdateTuitionFeesCommand, ResponseResult<TuitionFeesDto>>
    {
        public async Task<ResponseResult<TuitionFeesDto>> Handle(UpdateTuitionFeesCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Entities.School.TuitionFees>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
                return ResponseResult<TuitionFeesDto>.Error("NOT_FOUND");
            var existingEntity = _unitOfWork.Repository<Domain.Entities.School.TuitionFees>().GetAllAsNoTracking(x => x.Id != request.Id && !x.IsDeleted && x.SchoolBrancheId == request.Request.SchoolBrancheId && x.GradeId == request.Request.GradeId).FirstOrDefault();
            if (existingEntity != null)
            {
                return ResponseResult<TuitionFeesDto>.Error("FeesHaveBeenAddedForThisGrade");
            }

            var validator = new CreateTuitionFeeValidator(_unitOfWork);
            var validation = validator.Validate(request.Request);
            if (!validation.IsValid)
            {
                var errorMessage = string.Join(", ", validation.Errors.Select(e => e.ErrorMessage));
                return ResponseResult<TuitionFeesDto>.Error(errorMessage);
            }

            entity.TuitionAmount = request.Request.TuitionAmount;
            entity.GradeId = request.Request.GradeId;
            entity.SchoolBrancheId = request.Request.SchoolBrancheId;

            #region remove lists
            entity.TuitionFeesPaymentMethods.ToList().ForEach(entity => entity.IsDeleted = true);
            entity.PaidServices.ToList().ForEach(entity => entity.IsDeleted = true);
            entity.Services.ToList().ForEach(entity => entity.IsDeleted = true);
            entity.InstallmentPlans.ToList().ForEach(entity => entity.IsDeleted = true);
            #endregion
            #region Add new Lists
            if (request.Request.TuitionFeesServicesDto != null)
            {
                // اضافة الخدمات التابعه للرسوم الدراسيه
                foreach (var service in request.Request.TuitionFeesServicesDto)
                {
                    var ser = new Domain.Entities.School.TuitionFeesService()
                    {
                        NameAr = service.NameAr,
                        NameEn = service.NameEn,

                    };
                    entity.Services.Add(ser);
                }
            }

            if (request.Request.TuitionFeesPaidServicesDto != null)
            {
                // اضافة الخدمات المدفوعه
                foreach (var service in request.Request.TuitionFeesPaidServicesDto)
                {
                    var ser = new Domain.Entities.School.TuitionFeesPaidService()
                    {
                        NameAr = service.NameAr,
                        NameEn = service.NameEn,
                        Amount = service.Amount,
                    };
                    entity.PaidServices.Add(ser);
                }
            }
            if (request.Request.PaymentMethodIds != null)
            {
                // طرق الدفع
                foreach (var payment in request.Request.PaymentMethodIds)
                {
                    var paymentMethodId = new Domain.Entities.School.TuitionFeesPaymentMethod()
                    {
                        PaymentMethodId = payment

                    };
                    entity.TuitionFeesPaymentMethods.Add(paymentMethodId);
                }
            }

            if (request.Request.InstallmentPlansDto != null)
            {

                //خطط التقسيط
                    foreach (var plan in request.Request.InstallmentPlansDto)
                    {
                        // 🔥 Call validation method
                        var installmentPlan = new InstallmentPlan()
                        {
                            InstallmentsCount = plan.InstallmentsCount,
                            DistributionType = plan.DistributionType,
                        };

                        // --------------------------
                        // Percentage distribution
                        // --------------------------
                        if (plan.DistributionType == InstallmentDistributionType.Percentage)
                        {
                            foreach (var installment in plan.InstallmentDto)
                            {
                                installmentPlan.Installments.Add(new Installment
                                {
                                    DueDate = installment.DueDate,
                                    Percentage = installment.Percentage ?? 0
                                });
                            }
                        }

                        // --------------------------
                        // Equal distribution
                        // --------------------------
                        if (plan.DistributionType == InstallmentDistributionType.Equal)
                        {
                            var count = plan.InstallmentsCount;
                            var percentage = 100m / count;

                            // Add installments using user dates + calculated percentage
                            foreach (var installment in plan.InstallmentDto)
                            {
                                installmentPlan.Installments.Add(new Installment
                                {
                                    DueDate = installment.DueDate,
                                    Percentage = percentage
                                });
                            
                            }
                        }

                        entity.InstallmentPlans.Add(installmentPlan);
                    }

            }

            #endregion
            await _unitOfWork.Repository<Domain.Entities.School.TuitionFees>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetTuitionFeesByIdQuery(entity.Id));
            return ResponseResult<TuitionFeesDto>.Success(result.Data, "UPDATED_SUCCESSFULLY");
        }
    }
}
