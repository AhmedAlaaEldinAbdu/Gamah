using GradeX.Domain.Entities.School.RegistrationAnouncements;

namespace GradeX.Application.Helpers.Services
{
    public class HangfireJobService(IUnitOfWork _unitOfWork) : IHangfireJobService
    {
        /// <summary>
        /// Deletes all OTP entries that have expired based on their expiry time.
        /// </summary>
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

        /// <summary>
        /// Updates registration announcements status from Valid to Finished when their end date has passed.
        /// </summary>
        public async Task UpdateExpiredAnnouncementsAsync()
        {
            var now = DateTime.UtcNow;

            var expiredAnnouncements = _unitOfWork.Repository<RegistrationAnouncement>()
                .GetAllAsTracking(x => x.EndDate < now &&
                                       x.RegistrationAnouncementStatus == RegistrationAnouncementStatus.Valid)
                .ToList();

            if (expiredAnnouncements.Any())
            {
                foreach (var item in expiredAnnouncements)
                {
                    item.RegistrationAnouncementStatus = RegistrationAnouncementStatus.Finished;
                }

                await _unitOfWork.Repository<RegistrationAnouncement>().UpdateRangeAsync(expiredAnnouncements);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();
            }
        }
    }
}
