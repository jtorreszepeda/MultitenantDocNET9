namespace OCR.Domain.Interfaces
{
    public interface IPasswordHasher
    {
        (string passwordHash, string passwordSalt) HashPassword(string password);
        bool VerifyPassword(string providedPassword, string storedHash, string storedSalt);
    }
} 