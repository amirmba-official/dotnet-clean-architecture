using System;
using System.Text;
using System.Text.Json;
using Origin.Application.IntegrationInterfaces;

namespace Origin.Application.IntegrationServices;

public class SmsService : ISmsService, IDisposable
{
    private const string _apiKey = "0gevsmUHzn2xZ8nYAwgX69eqbtk9DEwVcfoUBSj8Tm1yOS2L";
    private readonly HttpClient _httpClient;
    private bool isDisposed = false;
    public SmsService()
    {
        _httpClient = new HttpClient();
        InitHttpClient();
    }

    private void InitHttpClient()
    {
        _httpClient.BaseAddress = new Uri("https://api.sms.ir");
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    }

    public async Task SendVerificationCode(string phoneNumber, string code)
    {
        try
        {
            _httpClient.DefaultRequestHeaders.Add("x-api-key", _apiKey);

            VerifySendModel model = new VerifySendModel()
            {
                Mobile = phoneNumber,
                TemplateId = 886406,
                Parameters = [
                    new VerifySendParameterModel {
                        Name = "CODE", Value = code
                    }
                ]
            };

            string payload = JsonSerializer.Serialize(model);
            StringContent stringContent = new(payload, Encoding.UTF8, "application/json");

            HttpResponseMessage response =
                await _httpClient.PostAsync("v1/send/verify", stringContent);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task SendNotEnoughCredit(string phoneNumber)
    {
        try
        {
            _httpClient.DefaultRequestHeaders.Add("x-api-key", _apiKey);

            VerifySendModel model = new VerifySendModel()
            {
                Mobile = phoneNumber,
                TemplateId = 710203,
                Parameters = [
                    new VerifySendParameterModel {
                        Name = "PHONE", Value = phoneNumber
                    }
                ]
            };

            string payload = JsonSerializer.Serialize(model);
            StringContent stringContent = new(payload, Encoding.UTF8, "application/json");

            HttpResponseMessage response =
                await _httpClient.PostAsync("v1/send/verify", stringContent);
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

public class VerifySendParameterModel
{
    public string? Name { get; set; }
    public string? Value { get; set; }
}

public class VerifySendModel
{
    public string? Mobile { get; set; }

    public int TemplateId { get; set; }

    public VerifySendParameterModel[]? Parameters { get; set; }
}
