

using GradeX.Application.Features.School.TuitionFees.Command.Create.Validation;
using GradeX.Application.Features.School.TuitionFees.Dto;
using GradeX.Application.Features.School.TuitionFees.Queries.GetById;
using GradeX.Domain.Entities.School;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create
{
    public class CreateTuitionFeeHandler(IUnitOfWork _unitOfWork , IMediator _mediator) : IRequestHandler<CreateTuitionFeeCommand, ResponseResult<TuitionFeesDto>>
    {
        public async Task<ResponseResult<TuitionFeesDto>> Handle(CreateTuitionFeeCommand request, CancellationToken cancellationToken)
        {

            var validator = new CreateTuitionFeeValidator(_unitOfWork);
            var validation = validator.Validate(request.Request);
            if (!validation.IsValid)
            {
                var errorMessage = string.Join(", ", validation.Errors.Select(e => e.ErrorMessage));
                return ResponseResult<TuitionFeesDto>.Error(errorMessage);
            }
            var existingEntity = _unitOfWork.Repository<Domain.Entities.School.TuitionFees>().GetAllAsNoTracking(x => !x.IsDeleted && x.SchoolBrancheId == request.Request.SchoolBrancheId && x.GradeId == request.Request.GradeId).FirstOrDefault();
            if(existingEntity != null)
            {
                return ResponseResult<TuitionFeesDto>.Error("FeesHaveBeenAddedForThisGrade");
            }
            
            var entity = new Domain.Entities.School.TuitionFees()
            {
                TuitionAmount = request.Request.TuitionAmount , 
                GradeId = request.Request.GradeId ,
                SchoolBrancheId = request.Request.SchoolBrancheId ,
            };
            if(request.Request.TuitionFeesServicesDto != null)
            {
                // اضافة الخدمات التابعه للرسوم الدراسيه
                foreach (var service in request.Request.TuitionFeesServicesDto)
                {
                    var ser = new Domain.Entities.School.TuitionFeesService()
                    {
                        NameAr = service.NameAr ,
                        NameEn = service.NameEn ,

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
                        Amount = service.Amount ,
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


            await _unitOfWork.Repository<Domain.Entities.School.TuitionFees>().AddAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetTuitionFeesByIdQuery(entity.Id));
            return ResponseResult<TuitionFeesDto>.Success(result.Data, "ADDED_SUCCESSFULY");
        }


    }
}
