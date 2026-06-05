using System;

namespace Origin.Presentation.Services;

public class LanguageService : ILanguageService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private string _currentLanguage;
    public LanguageService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
        _currentLanguage = DetectLanguage(); // initialize the default current language
    }

    private string DetectLanguage()
    {
        var culture = _httpContextAccessor.HttpContext?.Request?
            .Headers["Accept-Language"].ToString();
        return !string.IsNullOrEmpty(culture)
            ? culture.Split(',').FirstOrDefault() ?? "fa"
            : "fa";
    }

    public void SetLanguage(string languageCode) => _currentLanguage = languageCode;

    public string GetCurrentLanguage() => _currentLanguage;
}
