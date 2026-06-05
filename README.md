# Create new database migration
dotnet ef migrations add Init_Database --startup-project Origin.Presentation --project Origin.Infrastructure.Data

# Update database for latest migration
dotnet ef database update --startup-project Origin.Presentation --project Origin.Infrastructure.Data