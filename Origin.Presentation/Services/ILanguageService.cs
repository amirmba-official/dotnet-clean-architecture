using System;

namespace Origin.Presentation.Services;

public interface ILanguageService
{
    void SetLanguage(string languageCode);
    string GetCurrentLanguage();
}
