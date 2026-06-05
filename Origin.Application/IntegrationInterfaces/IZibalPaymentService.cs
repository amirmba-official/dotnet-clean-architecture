using System;
using System.Collections.Generic;
using System.Text;

namespace Origin.Application.IntegrationInterfaces;

public interface IZibalPaymentService
{
    Task<(string, string)> CreatePaymentAsync(
        long amount, string? description, string callbackUrl, string paymentBaseUrl, string merchantId, string orderId, string mobile);
    Task<(bool, string)> VerifyPaymentAsync(
        long trackId, int success, int status, string orderId, string paymentBaseUrl, string merchantId);
}
