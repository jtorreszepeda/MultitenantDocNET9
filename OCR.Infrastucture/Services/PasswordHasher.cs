using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using OCR.Domain.Interfaces;

namespace OCR.Infrastucture.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        private readonly ILogger<PasswordHasher> _logger;
        private const int KeySize = 64;
        private const int Iterations = 350000;
        private readonly HashAlgorithmName _hashAlgorithm = HashAlgorithmName.SHA512;

        public PasswordHasher(ILogger<PasswordHasher> logger)
        {
            _logger = logger;
        }

        public (string passwordHash, string passwordSalt) HashPassword(string password)
        {
            try
            {
                // Generar un salt aleatorio
                byte[] salt = RandomNumberGenerator.GetBytes(KeySize);

                // Generar el hash usando PBKDF2
                byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iterations,
                    _hashAlgorithm,
                    KeySize);

                // Convertir a string para almacenamiento
                string passwordHash = Convert.ToBase64String(hash);
                string passwordSalt = Convert.ToBase64String(salt);

                return (passwordHash, passwordSalt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar hash de contraseña");
                throw new ApplicationException("Error al generar hash de contraseña", ex);
            }
        }

        public bool VerifyPassword(string providedPassword, string storedHash, string storedSalt)
        {
            try
            {
                _logger.LogDebug("Iniciando verificación de contraseña");
                _logger.LogDebug("Contraseña proporcionada: {Password}", providedPassword);
                _logger.LogDebug("Hash almacenado: {StoredHash}", storedHash);
                _logger.LogDebug("Salt almacenado: {StoredSalt}", storedSalt);

                // Decodificar el hash y salt almacenados
                byte[] salt = Convert.FromBase64String(storedSalt);
                byte[] originalHash = Convert.FromBase64String(storedHash);

                _logger.LogDebug("Salt decodificado correctamente, longitud: {SaltLength}", salt.Length);
                _logger.LogDebug("Hash decodificado correctamente, longitud: {HashLength}", originalHash.Length);

                // Generar un hash con la contraseña proporcionada utilizando el mismo salt
                byte[] hashToCompare = Rfc2898DeriveBytes.Pbkdf2(
                    providedPassword,
                    salt,
                    Iterations,
                    _hashAlgorithm,
                    KeySize);

                _logger.LogDebug("Hash generado para comparación, longitud: {NewHashLength}", hashToCompare.Length);

                // Comparar los hashes para verificar si la contraseña es correcta
                bool result = CryptographicOperations.FixedTimeEquals(originalHash, hashToCompare);
                
                _logger.LogInformation("Resultado de comparación de hashes: {Result}", result);
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar contraseña");
                return false;
            }
        }
    }
}