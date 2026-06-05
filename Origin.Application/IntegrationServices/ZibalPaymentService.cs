using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using Origin.Application.IntegrationInterfaces;

namespace Origin.Application.IntegrationServices;

public class ZibalPaymentService : IZibalPaymentService, IDisposable
{
    private readonly HttpClient _httpClient;
    private bool isDisposed = false;
    public ZibalPaymentService()
    {
        _httpClient = new HttpClient();
        InitHttpClient();
    }

    private void InitHttpClient()
    {
        _httpClient.DefaultRequestHeaders.Add("accept", "application/json");
    }

    public async Task<(string, string)> CreatePaymentAsync(
        long amount, string? description, string callbackUrl, string paymentBaseUrl, string merchantId, string orderId, string mobile)
    {
        try
        {
            StringBuilder paymentUrl = new();
            paymentUrl.Append($"{paymentBaseUrl}/start/");

            var model = new
            {
                merchant = merchantId,
                amount = amount,
                callbackUrl = callbackUrl,
                description = description,
                orderId = orderId,
                mobile = mobile
            };

            string payload = JsonConvert.SerializeObject(model);
            StringContent stringContent = new(payload, Encoding.UTF8, "application/json");

            HttpResponseMessage response =
                await _httpClient.PostAsync($"{paymentBaseUrl}/v1/request", stringContent);
            response.EnsureSuccessStatusCode();

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string responseContent = await response.Content.ReadAsStringAsync();

                // write response to console
                Console.WriteLine($"Zibal payment request response: {responseContent}");

                ZibalCreatePaymentResult? result =
                    JsonConvert.DeserializeObject<ZibalCreatePaymentResult>(responseContent);

                // process payment url and return
                if (result != null)
                {
                    paymentUrl.Append(result.TrackId);
                    return (paymentUrl.ToString(), result.TrackId ?? "");
                }
                else
                    throw new Exception("Failed payment creation. Please try again.");
            }

            throw new Exception("Failed payment creation. Please try again.");
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<(bool, string)> VerifyPaymentAsync(
        long trackId, int success, int status, string orderId, string paymentBaseUrl, string merchantId)
    {
        try
        {
            var model = new
            {
                merchant = merchantId,
                trackId = trackId,
            };

            string payload = JsonConvert.SerializeObject(model);
            StringContent stringContent = new(payload, Encoding.UTF8, "application/json");

            HttpResponseMessage response =
                await _httpClient.PostAsync(
                    $"{paymentBaseUrl}/v1/verify", stringContent);
            response.EnsureSuccessStatusCode();

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string responseContent = await response.Content.ReadAsStringAsync();

                // write response to console
                Console.WriteLine($"Zibal payment request response: {responseContent}");

                ZibalVerifyPaymentResult? result = JsonConvert.DeserializeObject<ZibalVerifyPaymentResult>(responseContent);

                // process payment url and return
                if (result != null)
                {
                    if (result.Result == 100 &&
                        result.Status == 1)
                        return (true, result.RefNumber ?? "");

                    return (false, "");
                }
                else
                    throw new Exception("Failed payment verification. Please try again.");
            }

            throw new Exception("Failed payment verification. Please try again.");
        }
        catch (Exception)
        {
            throw;
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!isDisposed)
        {
            if (disposing)
            {
                _httpClient?.Dispose();
            }

            isDisposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}

public sealed class ZibalCreatePaymentResult
{
    public string? TrackId { get; set; }
    public int Result { get; set; }
    public string? Message { get; set; }
}

public sealed class ZibalVerifyPaymentResult
{
    public string? PaidAt { get; set; }
    public long Amount { get; set; }
    public int Result { get; set; }
    public int Status { get; set; }
    public string? RefNumber { get; set; }
    public string? Description { get; set; }
    public string? CardNumber { get; set; }
    public string? OrderId { get; set; }
    public string? Message { get; set; }
}