namespace GradeX.Application.Features.School.School.Queries.GetSchoolByStudentId
{
    public class GetSchoolByStudentIdQuery : IRequest<ResponseResult<GetSchoolByStudentIdDto>>
    {
        public Guid StudentId { get; set; }
    }
    public class GetSchoolByStudentIdQueryHandler : IRequestHandler<GetSchoolByStudentIdQuery, ResponseResult<GetSchoolByStudentIdDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetSchoolByStudentIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<ResponseResult<GetSchoolByStudentIdDto>> Handle(GetSchoolByStudentIdQuery request, CancellationToken cancellationToken)
        {
            var schoolBranch = await _unitOfWork.Repository<Domain.Entities.Students.StudentApplication>()
                .GetAllAsTracking( x=>x.StudentId == request.StudentId  )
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
                    TuitionAmount=x.TuitionFees.TuitionAmount,
                    Teachers=x.SchoolBranche.Teachers.Select(t=> new GetSchoolTeacherByStudentIdDto
                    {
                        TeacherId=t.Id,
                        TeacherName=t.User.FullName,
                        MaterialName=t.TeacherMaterials.FirstOrDefault().Material.Name
                    }).ToList(),
                    Books=x.SchoolBranche.Books.Select(b=> new GetSchoolBookByStudentIdDto
                    {
                        BookId=b.Id,
                        BookName=b.Name,
                        MaterialName=b.BookGrade.Material.Name,
                        Price=b.Price
                    }).ToList(),
                    PaidServices=x.StudentAspplicationPaidService.Select(ps=> new StudentPaidService
                    {
                        Id=ps.Id,
                        Amount=ps.TuitionFeesPaidService.Amount,
                        Name=ps.TuitionFeesPaidService.NameEn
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
                     
             



                })
                .FirstOrDefaultAsync();
          
            return ResponseResult<GetSchoolByStudentIdDto>.Success(schoolBranch);
        }
    }
}
