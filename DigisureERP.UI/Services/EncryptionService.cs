using Microsoft.AspNetCore.DataProtection;

namespace DigisureERP.UI.Services
{
    public class EncryptionService
    {
        private readonly IDataProtector _protector;

        public EncryptionService(IDataProtectionProvider provider)
        {
            _protector = provider.CreateProtector(
                "DigisureERP.PasswordResetRequest");
        }

        public string Encrypt(string value)
        {
            return _protector.Protect(value);
        }

        public string Decrypt(string value)
        {
            return _protector.Unprotect(value);
        }
    }
}
