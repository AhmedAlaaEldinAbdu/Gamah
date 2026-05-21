using Microsoft.AspNetCore.Identity;
using Rega.Rega.GradeX.Application.Common.Interfaces;

namespace GradeX.Application.Features.School.School.Queries.GetSchoolByStudentId
{
    public class GetSchoolByStudentIdQuery : IRequest<ResponseResult<GetSchoolByStudentIdDto>>
    {
        public Guid StudentId { get; set; }
    }
    public class GetSchoolByStudentIdQueryHandler(IUnitOfWork _unitOfWork,
            ICurrentUser _currentUser,
            UserManager<Domain.Entities.UserManagement.ApplicationUser> _userManager,
            IStringLocalizer<SharedResource> _localizer, ICurrentLanguage _currentLanguage) : IRequestHandler<GetSchoolByStudentIdQuery, ResponseResult<GetSchoolByStudentIdDto>>
    {
     
        public async Task<ResponseResult<GetSchoolByStudentIdDto>> Handle(GetSchoolByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var schoolBranch = await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
                .GetAllAsTracking( x=>x.StudentId == request.StudentId&&x.Status== StudentApplicationStatus.Accept)
                .Select(x=> new GetSchoolByStudentIdDto
                {
                    SchoolBrancheId=x.SchoolBrancheId,
                    SchoolTitle=x.SchoolBranche.School.NameAr,
                    Street=x.SchoolBranche.Street,
                    StudentId=x.StudentId,
                    WebSite=x.SchoolBranche.School.WebSite,
                    BuildingCount=x.SchoolBranche.BuildingCount,
                    buildingNumber=x.SchoolBranche.buildingNumber,
                    City=x.SchoolBranche.City,
                    ClassroomId=x.Student.ClassroomId,
                    GradeId=x.GradeId,
                    GradeName=x.Grade.NameAr,
                    lKPaymentMethodId=x.lKPaymentMethodId,
                    ClassroomName=x.Student.Classroom.Name,
                    Email=x.SchoolBranche.School.Email,
                    CommunicationOfficer=x.SchoolBranche.School.CommunicationOfficer,
                    InstallmentPlanId=x.InstallmentPlanId,
                    Region=x.SchoolBranche.Region,
                    PhoneNumber=x.SchoolBranche.School.PhoneNumber,
                    LandlineNumber=x.SchoolBranche.School.LandlineNumber,
                    Logo=x.SchoolBranche.Logo,
                    Neighborhood=x.SchoolBranche.Neighborhood,
                    PaymentMethodName=x.lKPaymentMethod.ArabicName,
                    StudentName=x.Student.FirstName + " " + x.Student.SecondName,
                    ZipCode=x.SchoolBranche.ZipCode,
                    Total=x.Total,
                    Latitude=x.SchoolBranche.Latitude,
                    Longitude=x.SchoolBranche.Longitude,
                    TuitionAmount =x.TuitionFees.TuitionAmount,
                    Teachers=x.SchoolBranche.Teachers.Select(t=> new GetSchoolTeacherByStudentIdDto
                    {
                        TeacherId=t.Id,
                        TeacherName=t.User.FullName,
                        MaterialName=t.TeacherMaterials.FirstOrDefault().Material.Name
                    }).ToList(),

                    Books=x.SchoolBranche.Books.Where(bg=> bg.BookGrade.GradeId == x.Student.GradeId).Select(b=> new GetSchoolBookByStudentIdDto
                    {
                        BookId=b.Id,
                        BookName=b.Name,
                        MaterialName=b.BookGrade.Material.Name,
                        Price=b.Price,
                        IsSelected = x.StudentApplicationBooks
                             .Any(s => s.BookId == b.Id)
                    }).ToList(),
                    PaidServices = x.TuitionFees.PaidServices
                        .Select(ps => new StudentSchoolPaidServiceDto
                        {
                            Id = ps.Id,
                            Amount = ps.Amount,
                            Name = ps.NameEn,

                            // هل الطالب مختار الخدمة دي
                            IsSelected = x.StudentAspplicationPaidService
                                .Any(s => s.TuitionFeesPaidServiceId == ps.Id)
                        }).ToList(),
                     Installments=x.InstallmentPlan.Installments.Select(i=> new GetSchoolInstallMentByStudentIdDto
                     {
                         InstallmentId=i.Id,
                         Percentage=i.Percentage,
                         DueDate=i.DueDate,
                     }).ToList(),
                     Attachments=x.SchoolBranche.SchoolAttacments.Select(a=> new GetSchoolAttachmetByStudentIdDto
                     {
                         AttachmentId=a.Id,
                         FileName=a.FileName,
                         FileUrl=a.FileUrl
                      }).ToList(),
                     SubSystem=x.SchoolBranche.School.AcademicSubSystemSchools.Select(s=> new GetSchoolSubSystemByStudentIdDto
                     {
                         SubSystemId=s.Id,
                         SubSystemName=s.AcademicSubSystem.NameAr
                      }).ToList(),
                     contract=x.Student.ParentContracts.Select(c=>c.ContractPdfUrl).FirstOrDefault(),
                     

                     
             



                })
                .FirstOrDefaultAsync();
            if(schoolBranch == null)
            {
                return ResponseResult<GetSchoolByStudentIdDto>.Error(_localizer["NOT_FOUND"]);
            }
            var user = await _userManager.Users
              .AsNoTracking()
              .FirstOrDefaultAsync(x => x.Id == _currentUser.Id.ToString(), cancellationToken);

            if (user != null || user.Latitude != null || user.Longitude != null)
            {
                double userLat, userLng;


                userLat = user.Latitude.Value;
                userLng = user.Longitude.Value;
                schoolBranch.SchoolDistance = DistanceHelpers.CalculateDistance(
                             userLat,
                             userLng,
                             schoolBranch.Latitude.Value,
                             schoolBranch.Longitude.Value);

            }
            return ResponseResult<GetSchoolByStudentIdDto>.Success(schoolBranch);
        }
    }
}
