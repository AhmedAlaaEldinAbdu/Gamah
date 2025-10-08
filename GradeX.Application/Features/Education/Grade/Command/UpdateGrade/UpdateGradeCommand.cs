using GradeX.Application.Features.Education.Grade.Dtos;
using GradeX.Infrastructure.UnitOfWorks;
using MediatR;

namespace GradeX.Application.Features.Education.Grade.Command.UpdateGrade
{
    public class UpdateGradeCommand : IRequest<GradeDto>
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public int? age { get; set; }
        public Guid AcademicSubSystemId { get; set; }
    }

    public class UpdateGradeCommandHandler : IRequestHandler<UpdateGradeCommand, GradeDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateGradeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GradeDto> Handle(UpdateGradeCommand request, CancellationToken cancellationToken)
        {
            var gradeRepo = _unitOfWork.Repository<Domain.Entities.Education.Grade>();
            var grade = await gradeRepo.GetByIdAsync(request.Id);

            if (grade == null)
                throw new KeyNotFoundException("Grade not found");

            grade.NameAr = request.NameAr;
            grade.NameEn = request.NameEn;
            grade.age = request.age;
            grade.AcademicSubSystemId = request.AcademicSubSystemId;

            await gradeRepo.UpdateAsync(grade);
            await _unitOfWork.SaveChangesAsync();

            return new GradeDto
            {
                Id = grade.Id,
                NameAr = grade.NameAr,
                NameEn = grade.NameEn,
                age = grade.age,
                AcademicSubSystemId = grade.AcademicSubSystemId
            };
        }
    }
}
