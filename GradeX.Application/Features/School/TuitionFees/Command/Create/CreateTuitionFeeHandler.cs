

using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Dto;
using GradeX.Application.Features.School.ApplicationsJobAdvertisement.Queries.GetById;
using GradeX.Application.Features.School.TuitionFees.Dto;
using GradeX.Application.Features.School.TuitionFees.Queries.GetById;
using GradeX.Domain.Entities.School;
using NPOI.SS.Formula.Functions;

namespace GradeX.Application.Features.School.TuitionFees.Command.Create
{
    public class CreateTuitionFeeHandler(IUnitOfWork _unitOfWork , IMediator _mediator) : IRequestHandler<CreateTuitionFeeCommand, ResponseResult<TuitionFeesDto>>
    {
        public async Task<ResponseResult<TuitionFeesDto>> Handle(CreateTuitionFeeCommand request, CancellationToken cancellationToken)
        {
            var entity = new Domain.Entities.School.TuitionFees()
            {
                TuitionAmount = request.Request.TuitionAmount , 
                LKSchoolStageId = request.Request.LKSchoolStageId ,
                SchoolBrancheId = request.Request.SchoolBrancheId ,
            };
            if(request.Request.TuitionFeesServicesDto.Any())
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

            if (request.Request.TuitionFeesPaidServicesDto.Any())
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
            if (request.Request.PaymentMethodIds.Any())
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

            if (request.Request.InstallmentPlansDto.Any())
            {
                //خطط التقسيط
                foreach (var plan in request.Request.InstallmentPlansDto)
                {
                    var installmentPlan = new Domain.Entities.School.InstallmentPlan()
                    {
                         InstallmentsCount = plan.InstallmentsCount,
                         DistributionType= plan.DistributionType,
                         
                    };

                    if(plan.DistributionType == InstallmentDistributionType.Percentage && plan.InstallmentDto.Any())
                    {
                        if (plan.InstallmentsCount <= 0)
                            return ResponseResult<TuitionFeesDto>.Error("InstallmentsCountMustGreaterTHan0");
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
                    if(plan.DistributionType == InstallmentDistributionType.Equal)
                    {
                        var schoolYearStart = new DateTime(DateTime.Now.Year, 1, 1);
                        var count = plan.InstallmentsCount;
                        var percentage = 100m / count ??0;

                        for (int i = 0; i < count; i++)
                        {
                            var dueDate = schoolYearStart.AddMonths((12 / count) * i ??0);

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


            await _unitOfWork.Repository<Domain.Entities.School.TuitionFees>().AddAsync(entity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = await _mediator.Send(new GetTuitionFeesByIdQuery(entity.Id));
            return ResponseResult<TuitionFeesDto>.Success(result.Data, "ADDED_SUCCESSFULY");
        }
    }
}
