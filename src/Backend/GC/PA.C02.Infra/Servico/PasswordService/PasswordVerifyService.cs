using System.Security.Cryptography;
using GC.PA.C03.Aplicacao.CasosUso.Servico.IPasswordService;

namespace GC.PA.C02.Infra.Servico.PasswordService;

public class PasswordVerifyService : IPasswordVerify
{
    public Task<bool> VerifyAsync(string senha, string hashArmazenado, string saltArmazenado)
    {
        byte[] salt = Convert.FromBase64String(saltArmazenado);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(senha, salt, 100000, HashAlgorithmName.SHA512, 64);

        return Task.FromResult(Convert.ToBase64String(hash) == hashArmazenado);
    }
}
