using Microsoft.AspNetCore.Identity;

namespace TMDT_NC.Service
{
    public class PublicService
    {

        // mã hóa password
        private readonly PasswordHasher<string> passwordHasher = new PasswordHasher<string>();
        public string HashPassword(string password)
        {
            return passwordHasher.HashPassword(null, password);
        }
        public PasswordVerificationResult PasswordVerification(string hashpassword, string providedpassword)
        {
            return passwordHasher.VerifyHashedPassword(null, hashpassword, providedpassword);
        }
    }
}
