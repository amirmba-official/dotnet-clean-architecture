using System;

namespace Origin.Application.IntegrationInterfaces;

public interface ISmsService
{
    Task SendVerificationCode(string phoneNumber, string code);
    Task SendNotEnoughCredit(string phoneNumber);
}
