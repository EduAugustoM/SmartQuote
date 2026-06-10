using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation; // Você pode precisar deste pacote NuGet

public static class PasswordHasher
{
    // Define o tamanho do "sal". 16 bytes (128 bits) é o padrão.
    private const int SaltSize = 16; 
    
    // Define o tamanho do hash. 32 bytes (256 bits) é bom.
    private const int HashSize = 32; 
    
    // Define o número de iterações. Quanto maior, mais lento (e seguro).
    // 10.000 é um bom mínimo para 2025.
    private const int Iterations = 10000;

    /// <summary>
    /// Cria um hash com sal de uma senha.
    /// </summary>
    /// <param name="password">A senha em texto puro.</param>
    /// <returns>Uma string de hash formatada para salvar no banco.</returns>
    public static string HashPassword(string password)
    {
        // 1. Gera um "sal" criptográfico aleatório
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

        // 2. Gera o hash usando PBKDF2
        var pbkdf2 = new Rfc2898DeriveBytes(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256
        );

        byte[] hash = pbkdf2.GetBytes(HashSize);

        // 3. Combina o sal e o hash em um único array
        byte[] hashBytes = new byte[SaltSize + HashSize];
        Array.Copy(salt, 0, hashBytes, 0, SaltSize);
        Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

        // 4. Converte para Base64 para ser armazenado como string no banco
        return Convert.ToBase64String(hashBytes);
    }

    /// <summary>
    /// Verifica se uma senha corresponde a um hash salvo.
    /// </summary>
    /// <param name="password">A senha que o usuário digitou (texto puro).</param>
    /// <param name="storedHash">O hash que está salvo no banco de dados.</param>
    /// <returns>True se a senha for válida.</returns>
    public static bool VerifyPassword(string password, string storedHash)
    {
        try
        {
            // 1. Converte o hash salvo (Base64) de volta para bytes
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            // 2. Extrai o "sal" do início do array
            byte[] salt = new byte[SaltSize];
            Array.Copy(hashBytes, 0, salt, 0, SaltSize);

            // 3. Extrai o hash salvo (o resto do array)
            byte[] hash = new byte[HashSize];
            Array.Copy(hashBytes, SaltSize, hash, 0, HashSize);

            // 4. Gera um novo hash usando a senha digitada e o "sal" extraído
            var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256
            );

            byte[] newHash = pbkdf2.GetBytes(HashSize);

            // 5. Compara os dois hashes de forma segura (impede timing attacks)
            return CryptographicOperations.FixedTimeEquals(hash, newHash);
        }
        catch
        {
            // Se o hash salvo for inválido (ex: formato incorreto), falha a verificação
            return false;
        }
    }
}