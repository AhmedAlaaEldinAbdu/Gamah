using GradeX.Application.Features.Education.Grade.Dtos;

namespace GradeX.Application.Features.Education.Grade.Command.UpdateGrade
{
    public class UpdateGradeCommand : IRequest<Ardalis.Result.Result<GradeDto>>
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public int? age { get; set; }
        public Guid AcademicSubSystemId { get; set; }
        public Guid? LKSchoolStageId { get; set; }
    }

    public class UpdateGradeCommandHandler : IRequestHandler<UpdateGradeCommand, Ardalis.Result.Result<GradeDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateGradeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Ardalis.Result.Result<GradeDto>> Handle(UpdateGradeCommand request, CancellationToken cancellationToken)
        {
            var gradeRepo = _unitOfWork.Repository<Domain.Entities.Education.Grade>();
            var grade = await gradeRepo.GetByIdAsync(request.Id);

            grade.NameAr = request.NameAr;
            grade.NameEn = request.NameEn;
            grade.age = request.age;
            grade.AcademicSubSystemId = request.AcademicSubSystemId;

            await gradeRepo.UpdateAsync(grade);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();


            var response = new GradeDto
            {
                Id = grade.Id,
                NameAr = grade.NameAr,
                NameEn = grade.NameEn,
                age = grade.age,
                AcademicSubSystemId = grade.AcademicSubSystemId
            };
            return Ardalis.Result.Result.Success(response, "UPDATED_SUCCESSFULY");

        }

    }
}
