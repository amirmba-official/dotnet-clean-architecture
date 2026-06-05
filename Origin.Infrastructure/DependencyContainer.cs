using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Origin.Application.Generic;
using Origin.Application.IntegrationInterfaces;
using Origin.Application.IntegrationServices;
using Origin.Application.Interfaces;
using Origin.Application.Services;
using Origin.Domain.Interfaces;
using Origin.Domain.Models;
using Origin.Infrastructure.Repository;

namespace Origin.Infrastructure;

public class DependencyContainer
{
    public static void RegisterServices(IServiceCollection services)
    {
        // unit of work
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        //services.AddScoped<IMongoUnitOfWork, MongoUnitOfWork>();

        // infrastructure
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped(typeof(IMongoGenericRepository<>), typeof(MongoGenericRepository<>));

        // generic application services
        services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));
        services.AddScoped(typeof(IMongoGenericService<>), typeof(MongoGenericService<>));

        // helper services
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        // database services
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IUserRoleService, UserRoleService>();
        services.AddScoped<IUserPermissionService, UserPermissionService>();
        services.AddScoped<IUserRefreshTokenService, UserRefreshTokenService>();

        // integration services
        services.AddScoped<ISmsService, SmsService>();
        services.AddScoped<IZibalPaymentService, ZibalPaymentService>();
    }
}
