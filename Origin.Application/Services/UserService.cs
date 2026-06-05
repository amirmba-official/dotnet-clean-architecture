using Origin.Application.Generic;
using Origin.Application.Interfaces;
using Origin.Domain.Interfaces;
using Origin.Domain.Models.Postgres;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Origin.Application.Services;

public sealed class UserService(IUnitOfWork unitOfWork) : GenericService<User>(unitOfWork), IUserService
{
    private readonly PasswordHasher _passwordHasher = new();

    public async Task<string> GenerateVerifyCodeAsync(CancellationToken cancellationToken = default)
    {
        var verifyCodes = await Get(user => user.VerificationCode != null)
            .Select(user => user.VerificationCode ?? "")
            .ToArrayAsync(cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        if (!verifyCodes.Any())
            return GenerateNumericCode(6);

        int maxRetryCount = 100;
        StringBuilder randomVerifyCode = new();

        do
        {
            cancellationToken.ThrowIfCancellationRequested();

            randomVerifyCode.Clear();
            randomVerifyCode.Append(GenerateNumericCode(6));

            if (!verifyCodes.Any(verifyCode => verifyCode.Equals(randomVerifyCode)))
                break;

            maxRetryCount--;
        } while (maxRetryCount > 0);

        return randomVerifyCode.ToString();
    }

    public string GenerateRandomPassword(int length = 12)
    {
        StringBuilder password = new StringBuilder();
        const string allowedCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()_";

        for (int i = 0; i < length; i++)
        {
            var index = new Random().Next(
                0, allowedCharacters.Length - 1);

            password.Append(allowedCharacters[index]);
        }

        return password.ToString();
    }

    private string GenerateNumericCode(int length)
    {
        var bytes = RandomNumberGenerator.GetBytes(length);
        var chars = new char[length];

        for (int i = 0; i < length; i++)
            chars[i] = (char)('0' + (bytes[i] % 10));

        return new string(chars);
    }
}
