using KnowledgeSharingPortal.Models.Entities;

namespace KnowledgeSharingPortal.Services
{
    public interface IOtpService
    {
        Task<string> GenerateOtpAsync(string email);
        Task<bool> VerifyOtpAsync(string email, string otp);
        Task<bool> IsOtpValidAsync(string email, string otp);
    }
}