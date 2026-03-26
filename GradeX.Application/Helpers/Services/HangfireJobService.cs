namespace GradeX.Application.Helpers.Services
{
    public class HangfireJobService(IUnitOfWork _unitOfWork) : IHangfireJobService
    {
        public async Task DeleteExpiredOtpsAsync()
        {
            var now = DateTime.UtcNow.AddSeconds(-1);

            var expiredOtps = _unitOfWork.Repository<OtpEntry>()
                .GetAllAsTracking(e => e.ExpiryTime <= now)
                .ToList();

            if (expiredOtps.Any())
            {
                await _unitOfWork.Repository<OtpEntry>().DeleteRangeAsync(expiredOtps);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();
            }
        }
    }
}
