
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

            var validator = new CreateTuitionFeeValidator(_unitOfWork);
            var validation = validator.Validate(request.Request);
            if (!validation.IsValid)
            {
                var errorMessage = string.Join(", ", validation.Errors.Select(e => e.ErrorMessage));
                return ResponseResult<TuitionFeesDto>.Error(errorMessage);
            }

            entity.TuitionAmount = request.Request.TuitionAmount;
            entity.LKSchoolStageId = request.Request.LKSchoolStageId;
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
                    if (plan.InstallmentsCount <= 0)
                        return ResponseResult<TuitionFeesDto>.Error("InstallmentsCountMustGreaterTHan0");
                    var installmentPlan = new Domain.Entities.School.InstallmentPlan()
                    {
                        InstallmentsCount = plan.InstallmentsCount,
                        DistributionType = plan.DistributionType,

                    };

                    if (plan.DistributionType == InstallmentDistributionType.Percentage && plan.InstallmentDto != null)
                    {
                        if (plan.InstallmentsCount != plan.InstallmentDto.Count)
                        {
                            return ResponseResult<TuitionFeesDto>.Error("InstallmentsCountMustMatchtheNumberOfInstallmentItems.");
                        }
                        if (plan.InstallmentDto.Sum(x => x.Percentage) != 100)
                        {
                            return ResponseResult<TuitionFeesDto>.Error("TotalPercentageofInstallmentsMustEqual100%.");
                        }

                        foreach (var installment in plan.InstallmentDto)
                        {
                            var inst = new Domain.Entities.School.Installment()
                            {
                                DueDate = installment.DueDate,
                                Percentage = installment.Percentage,
                            };
                            installmentPlan.Installments.Add(inst);
                        }
                    }
                    if (plan.DistributionType == InstallmentDistributionType.Equal)
                    {
                        var schoolYearStart = new DateTime(DateTime.Now.Year, 1, 1);
                        var count = plan.InstallmentsCount;
                        var percentage = 100m / count;

                        for (int i = 0; i < count; i++)
                        {
                            var dueDate = schoolYearStart.AddMonths((12 / count) * i);

                            installmentPlan.Installments.Add(new Installment
                            {
                                DueDate = dueDate,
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
