using System;

namespace Origin.Infrastructure.Context;

public class AppMongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
}
