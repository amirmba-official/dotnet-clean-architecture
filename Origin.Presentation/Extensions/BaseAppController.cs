using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;

namespace Origin.Presentation.Extensions;

public class BaseAppController : ControllerBase
{
    private readonly IWebHostEnvironment _webHostEnvironment;
    public BaseAppController(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }

    public string GetHostBaseRootPath
    {
        get
        {
            if (_webHostEnvironment.IsDevelopment())
                return _webHostEnvironment.WebRootPath;
            else
                return "/uploads";
        }
    }

    public string GetUserName
    {
        get
        {
            var currentUser = HttpContext.User;
            if (currentUser.HasClaim(c => c.Type == "UserName"))
                return currentUser.Claims.FirstOrDefault(c => c.Type == "UserName")!.Value;
            else
                return "";
        }
    }

    public Guid GetUserId
    {
        get
        {
            var currentUser = HttpContext.User;
            if (currentUser.HasClaim(c => c.Type == "UserId"))
                return Guid.Parse(currentUser.Claims.FirstOrDefault(c => c.Type == "UserId")!.Value);
            else
                return Guid.NewGuid();
        }
    }

    public string[] GetUserRoles
    {
        get
        {
            var currentUser = HttpContext.User;
            if (currentUser.HasClaim(c => c.Type == "Role"))
            {
                return currentUser.Claims.Where(c => c.Type == "Role")
                    .Select(role => role.Value).ToArray();
            }
            else
                return new List<string>().ToArray();
        }
    }

    public bool IsUserInRole(string roleName)
    {
        var currentUser = HttpContext.User;
        return currentUser.IsInRole(roleName);
    }

    public string GetHost
    {
        get
        {
            if (_webHostEnvironment.IsDevelopment())
            {
                var request = HttpContext.Request;
                return request.Host.ToString();
            }
            else
            {
                var request = HttpContext.Request;
                return $"{request.Host}/uploads";
            }
        }
    }

    public string GetHostUrl
    {
        get
        {
            var request = HttpContext.Request;
            return request.Host.ToString();
        }
    }

    /// <summary>
    /// Value is -999
    /// </summary>
    protected const int CATCH_ERROR = -999;
    /// <summary>
    /// Value is -998
    /// </summary>
    protected const int NOT_FOUND_ENTITY = -998;
    /// <summary>
    /// Value is -997
    /// </summary>
    protected const int VALIDATION_FAILED = -997;
    /// <summary>
    /// Value is -996
    /// </summary>
    protected const int AUTHENTICATION_FAILED = -996;
    /// <summary>
    /// Value is -995
    /// </summary>
    protected const int DATABASE_NOT_READY = -995;
    /// <summary>
    /// Value is -994
    /// </summary>
    protected const int DATABASE_ERROR = -994;
    /// <summary>
    /// Value is -993
    /// </summary>
    protected const int OPERATION_CANCELED = -993;
    /// <summary>
    /// Value is -992
    /// </summary>
    protected const int INTERNAL_SERVER_ERROR = -992;
    /// <summary>
    /// Value is -991
    /// </summary>
    protected const int FIELD_VALUE_REQUIRED = -991;
    /// <summary>
    /// Value is -990
    /// </summary>
    protected const int FIELD_VALUE_INVALID = -990;
    /// <summary>
    /// Value is -989
    /// </summary>
    protected const int INACTIVE_USER = -989;
    /// <summary>
    /// Value is -988
    /// </summary>
    protected const int BANNED_USER = -988;
    /// <summary>
    /// Value is -987
    /// </summary>
    protected const int UNAUTHORIZED = -987;
    /// <summary>
    /// Value is -986
    /// </summary>
    protected const int ITEM_EXISTS = -986;
    /// <summary>
    /// Value is -985
    /// </summary>
    protected const int FORBIDDEN_ACCESS = -985;
    /// <summary>
    /// Value is -984
    /// </summary>
    protected const int ARGUMENT_OUT_OF_RANGE = -984;
    /// <summary>
    /// Value is -983
    /// </summary>
    protected const int INVALID_ID = -983;
    /// <summary>
    /// Value is -982
    /// </summary>
    protected const int ID_REQUIRED = -982;
    /// <summary>
    /// Value is -981
    /// </summary>
    protected const int PARAMETER_REQUIRED = -981;
    /// <summary>
    /// Value is -980
    /// </summary>
    protected const int DUPLICATED_FIELD_VALUE = -980;
    /// <summary>
    /// Value is -979
    /// </summary>
    protected const int INVALID_USER_PASSWORD = -979;
    /// <summary>
    /// Value is -978
    /// </summary>
    protected const int INVALID_FILE_TYPE = -978;
    /// <summary>
    /// Value is -977
    /// </summary>
    protected const int INVALID_USER_NAME = -977;
    /// <summary>
    /// Value is -976
    /// </summary>
    protected const int INVALID_FILE_FORMAT = -976;
    /// <summary>
    /// Value is 0
    /// </summary>
    protected const int SUCCESS = 0;
}
