using KnowledgeSharingPortal.Data;
using KnowledgeSharingPortal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace KnowledgeSharingPortal.Services
{
    public class OtpService : IOtpService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<OtpService> _logger;

        public OtpService(ApplicationDbContext context, IEmailService emailService, ILogger<OtpService> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<string> GenerateOtpAsync(string email)
        {
            try
            {
                // Clean up expired OTPs
                await CleanupExpiredOtpsAsync();

                // Generate 6-digit OTP
                var random = new Random();
                var otp = random.Next(100000, 999999).ToString();

                // Create OTP record
                var otpRecord = new OtpVerification
                {
                    Email = email,
                    Otp = otp,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(10), // OTP valid for 10 minutes
                    IsUsed = false
                };

                _context.OtpVerifications.Add(otpRecord);
                await _context.SaveChangesAsync();

                // Send OTP via email
                await SendOtpEmailAsync(email, otp);

                return otp;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating OTP for email: {Email}", email);
                throw;
            }
        }

        public async Task<bool> VerifyOtpAsync(string email, string otp)
        {
            try
            {
                var otpRecord = await _context.OtpVerifications
                    .Where(o => o.Email == email && o.Otp == otp && !o.IsUsed && o.ExpiresAt > DateTime.UtcNow)
                    .FirstOrDefaultAsync();

                if (otpRecord != null)
                {
                    otpRecord.IsUsed = true;
                    otpRecord.UsedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying OTP for email: {Email}", email);
                return false;
            }
        }

        //public async Task<bool> IsOtpValidAsync(string email, string otp)
        //{
        //    try
        //    {
        //        var isValid = await _context.OtpVerifications
        //            .AnyAsync(o => o.Email == email && o.Otp == otp && !o.IsUsed && o.ExpiresAt > DateTime.UtcNow);

        //        return isValid;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error checking OTP validity for email: {Email}", email);
        //        return false;
        //    }
        //}
        public async Task<bool> IsOtpValidAsync(string email, string otp)
        {
            try
            {
                _logger.LogInformation("=== OTP VALIDITY CHECK ===");
                _logger.LogInformation("Server UTC Time: {UtcNow}", DateTime.UtcNow);
                _logger.LogInformation("Checking OTP validity for email: {Email}, OTP: {Otp}", email, otp);

                var isValid = await _context.OtpVerifications
                    .AnyAsync(o => o.Email == email &&
                                  o.Otp == otp &&
                                  !o.IsUsed &&
                                  o.ExpiresAt > DateTime.UtcNow);

                _logger.LogInformation("OTP validity result for {Email}: {IsValid}", email, isValid);

                if (!isValid)
                {
                    // Log why it's invalid
                    var otpRecord = await _context.OtpVerifications
                        .Where(o => o.Email == email && o.Otp == otp)
                        .FirstOrDefaultAsync();

                    if (otpRecord != null)
                    {
                        _logger.LogInformation("OTP record found but invalid:");
                        _logger.LogInformation("  - IsUsed: {IsUsed}", otpRecord.IsUsed);
                        _logger.LogInformation("  - CreatedAt: {CreatedAt}", otpRecord.CreatedAt);
                        _logger.LogInformation("  - ExpiresAt: {ExpiresAt}", otpRecord.ExpiresAt);
                        _logger.LogInformation("  - Current UTC: {CurrentUtc}", DateTime.UtcNow);
                        _logger.LogInformation("  - Time until expiry: {TimeUntilExpiry}",
                            otpRecord.ExpiresAt - DateTime.UtcNow);
                    }
                }

                _logger.LogInformation("=== END OTP CHECK ===");
                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking OTP validity for email: {Email}", email);
                return false;
            }
        }

        private async Task CleanupExpiredOtpsAsync()
        {
            try
            {
                var expiredOtps = _context.OtpVerifications
                    .Where(o => o.ExpiresAt <= DateTime.UtcNow || o.IsUsed);

                _context.OtpVerifications.RemoveRange(expiredOtps);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired OTPs");
            }
        }

        private async Task SendOtpEmailAsync(string email, string otp)
        {
            var subject = "Password Reset OTP - Knowledge Sharing Portal";
            var message = $@"
                <h3>Password Reset Request</h3>
                <p>You have requested to reset your password. Use the OTP below to proceed:</p>
                <h2 style='color: #007bff; font-size: 24px;'>{otp}</h2>
                <p>This OTP is valid for 10 minutes.</p>
                <p>If you didn't request this, please ignore this email.</p>
                <br>
                <p>Best regards,<br>Knowledge Sharing Portal Team</p>";

            await _emailService.SendEmailAsync(email, subject, message);
        }
    }
}