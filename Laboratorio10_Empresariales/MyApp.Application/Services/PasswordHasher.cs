// filepath: d:\CSharp\Laboratorio10_empresariales\Laboratorio10_Empresariales\MyApp.Application\Services\PasswordHasher.cs
using BCrypt.Net;

namespace MyApp.Application.Services;

public class PasswordHasher
{
    public string HashPassword(string password)
    {
        return BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string hashedPassword)
    {
        return BCrypt.Verify(password, hashedPassword);
    }
}