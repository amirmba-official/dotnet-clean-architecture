using System.Linq;
using System.Security.Claims;
using System.Threading;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Origin.Application.Features.UserPermissions.Queries;
using Origin.Application.Features.UserRefreshTokens.Commands;
using Origin.Application.Features.UserRefreshTokens.Queries;
using Origin.Application.Features.UserRoles.Queries;
using Origin.Application.Features.Users.Commands;
using Origin.Application.Features.Users.Queries;
using Origin.Presentation.Attributes;
using Origin.Presentation.Extensions;
using Origin.Presentation.Models.v1.Auth;
using Origin.Presentation.Services;

namespace Origin.Presentation.Controllers.v1;

[Route("api/v1/[controller]")]
[ApiController]
public class AuthController(
    ILogger<AuthController> logger,
    IMediator mediator,
    IJwtService jwtService,
    IConfiguration configuration,
    IWebHostEnvironment webHostEnvironment) : BaseAppController(webHostEnvironment)
{
    [HttpPost("SignIn")]
    [RateLimit(10, 3_600)] // 10 requests per 1 hour
    [AllowAnonymous]
    public async Task<IActionResult> SignInAsync(
        [FromBody] AuthSignInDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(ms => ms.Value!.Errors.Count > 0)
                .ToDictionary(
                    ms => ms.Key,
                    ms => ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            return BadRequest(new AuthSignInApiResponse()
            {
                Message = "خطایی در اعتبارسنجی داده‌ها رخ داده است.",
                Errors = errors,
                StatusCode = VALIDATION_FAILED
            });
        }

        try
        {
            var result = await mediator.Send(
                new SignInUser.SignInUserCommand(
                    dto.PhoneNumber ?? ""), cancellationToken);

            if (result.IsFailure)
            {
                if (result.Error.Code == "Users.InvalidPhoneNumber")
                    return Ok(new AuthSignInApiResponse()
                    {
                        Message = "کاربری با این شماره همراه یافت نشد.",
                        StatusCode = NOT_FOUND_ENTITY
                    });
                else if (result.Error.Code == "Users.NotFound")
                    return Ok(new AuthSignInApiResponse()
                    {
                        Message = "کاربری با این شماره همراه یافت نشد.",
                        StatusCode = NOT_FOUND_ENTITY
                    });
                else if (result.Error.Code == "Users.Banned")
                    return Ok(new AuthSignInApiResponse()
                    {
                        Message = "حساب کاربری شما مسدود می باشد. لطفا با پشتیبانی تماس حاصل فرمائید.",
                        StatusCode = BANNED_USER
                    });
                else
                    return StatusCode(500, new AuthSignInApiResponse()
                    {
                        Message = "خطایی در پردازش درخواست شما رخ داده است. لطفا مجددا تلاش نمایید.",
                        StatusCode = INTERNAL_SERVER_ERROR
                    });
            }

            return Ok(new AuthSignInApiResponse()
            {
                Message = "کد اعتبارسنجی به شماره همراه شما ارسال شد.",
                StatusCode = SUCCESS
            });
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Operation was canceled by user.");

            return StatusCode(499, new AuthSignInApiResponse()
            {
                Message = "درخواست توسط کاربر لغو شد.",
                StatusCode = OPERATION_CANCELED
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);

            return StatusCode(500, new AuthSignInApiResponse()
            {
                Message = "خطایی در پردازش درخواست شما رخ داده است. لطفا مجددا تلاش نمایید.",
                StatusCode = INTERNAL_SERVER_ERROR
            });
        }
    }

    [HttpGet("Verify/{verifyCode}")]
    [RateLimit(10, 3_600)] // 10 requests per 1 hour
    [AllowAnonymous]
    public async Task<IActionResult> VerifyAsync(
        [FromRoute] string verifyCode, CancellationToken cancellationToken)
    {
        try
        {
            // verify user authentication
            var verifyResult = await mediator.Send(
                new VerifyUser.VerifyUserCommand(verifyCode), cancellationToken);
            if (verifyResult.IsFailure)
                return NotFound(new AuthVerifyApiResponse()
                {
                    Message = "کد اعتبارسنجی وارد شده نادرست می باشد.",
                    StatusCode = NOT_FOUND_ENTITY
                });

            var result = verifyResult.Value;

            // fetch user from database
            var userResult = await mediator.Send(
                new GetUserById.GetUserByIdQuery(result.UserId), cancellationToken);
            if (userResult.IsFailure)
                return NotFound(new AuthVerifyApiResponse()
                {
                    Message = "کاربر مورد نظر یافت نشد.",
                    StatusCode = NOT_FOUND_ENTITY
                });

            // create user credential
            bool credentialResult = await SetUserCredentialAsync(
                userResult.Value.Id, cancellationToken);
            if (credentialResult)
                return Ok(new AuthVerifyApiResponse()
                {
                    Message = "success",
                    StatusCode = SUCCESS
                });

            return StatusCode(500, new AuthVerifyApiResponse()
            {
                Message = "خطایی در پردازش درخواست شما رخ داده است. لطفا مجددا تلاش نمایید.",
                StatusCode = INTERNAL_SERVER_ERROR
            });
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Operation was canceled by user.");
            return StatusCode(499, new AuthVerifyApiResponse()
            {
                Message = "درخواست توسط کاربر لغو شد.",
                StatusCode = OPERATION_CANCELED
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return StatusCode(500, new AuthVerifyApiResponse()
            {
                Message = "خطایی در پردازش درخواست شما رخ داده است. لطفا مجددا تلاش نمایید.",
                StatusCode = INTERNAL_SERVER_ERROR
            });
        }
    }

    [HttpGet("ResendVerifyCode")]
    [RateLimit(5, 3_600)]
    [AllowAnonymous]
    public async Task<IActionResult> ResendVerifyCodeAsync(
        [FromQuery] string phoneNumber, CancellationToken cancellationToken)
    {
        try
        {
            var result = await mediator.Send(
                new ResendVerifyCode.ResendVerifyCodeCommand(phoneNumber), cancellationToken);

            if (result.IsFailure)
            {
                if (result.Error.Code == "Users.NotFound")
                    return NotFound(new AuthResendVerifyCodeApiResponse()
                    {
                        Message = "کاربر مورد نظر یافت نشد.",
                        StatusCode = NOT_FOUND_ENTITY
                    });
                else if (result.Error.Code == "Users.Banned")
                    return NotFound(new AuthResendVerifyCodeApiResponse()
                    {
                        Message = "حساب کاربری شما مسدود شده است.",
                        StatusCode = NOT_FOUND_ENTITY
                    });

                return StatusCode(500, new AuthResendVerifyCodeApiResponse()
                {
                    Message = "خطایی در پردازش درخواست شما رخ داده است. لطفا مجددا تلاش نمایید.",
                    StatusCode = INTERNAL_SERVER_ERROR
                });
            }

            return Ok(new AuthResendVerifyCodeApiResponse()
            {
                Message = "کد اعتبارسنجی مجددا برای شماره همراه شما ارسال شد.",
                StatusCode = SUCCESS
            });
        }
        catch (ArgumentNullException ex)
        {
            logger.LogError(ex, ex.Message);
            return BadRequest(new AuthResendVerifyCodeApiResponse()
            {
                Message = "شناسه گفتگو الزامی است.",
                StatusCode = FIELD_VALUE_REQUIRED
            });
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Operation was canceled by user.");
            return StatusCode(499, new AuthResendVerifyCodeApiResponse()
            {
                Message = "درخواست توسط کاربر لغو شد.",
                StatusCode = OPERATION_CANCELED
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return StatusCode(500, new AuthResendVerifyCodeApiResponse()
            {
                Message = "خطایی در پردازش درخواست شما رخ داده است. لطفا مجددا تلاش نمایید.",
                StatusCode = INTERNAL_SERVER_ERROR
            });
        }
    }

    [HttpPost("Refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshAsync(CancellationToken cancellationToken)
    {
        try
        {
            // read expired access token from HttpOnly cookie
            if (!Request.Cookies.TryGetValue("refresh_token", out var refreshToken)
                || string.IsNullOrWhiteSpace(refreshToken))
                return Unauthorized();

            // find active refresh token
            var userRefreshTokenResult = await mediator.Send(
                new GetActiveRefreshToken.GetActiveRefreshTokenQuery(refreshToken), cancellationToken);
            if (userRefreshTokenResult.IsFailure)
                return Unauthorized();

            var userRefreshToken = userRefreshTokenResult.Value;

            // revoke refresh token
            var revokeResult = await mediator.Send(
                new RevokeUserRefreshToken.RevokeUserRefreshTokenCommand(userRefreshToken.Id), cancellationToken);
            if (revokeResult.IsFailure)
                return Unauthorized();

            // load user
            var userResult = await mediator.Send(
                new GetUserById.GetUserByIdQuery(userRefreshToken.UserId), cancellationToken);
            if (userResult.IsFailure)
                return Unauthorized();

            var user = userResult.Value;

            // check user exists with status
            var existsAndActiveResult =
                await mediator.Send(new ExistsAndActiveUser.ExistsAndActiveUserQuery(user.Id), cancellationToken);
            if (existsAndActiveResult.IsFailure)
                return Unauthorized();

            // fetch user roles from database
            var userRoles = await mediator.Send(
                new GetUserRolesById.GetUserRolesByIdQuery(user.Id), cancellationToken);

            // fetch user permissions from database
            var userPermissions = await mediator.Send(
                new GetUserPermissionsById.GetUserPermissionsByIdQuery(user.Id), cancellationToken);

            // generate new access token
            var jwtSign = new JwtService.UserJWTSignRequest(user.Id, user.UserName,
                user.FirstName, user.LastName, user.Email,
                userRoles.Select(userRole => userRole.RoleName),
                userPermissions.Select(userPermission => userPermission.PermissionSystemName));
            var newAccessToken = jwtService.GenerateAccessToken(jwtSign);

            // create new refresh token
            var newUserRefreshToken = jwtService.GenerateRefreshToken();
            var createUserRefreshTokenResult =
                await mediator.Send(new CreateUserRefreshToken.CreateUserRefreshTokenCommand()
                {
                    UserId = user.Id,
                    Token = newUserRefreshToken,
                    ExpireAt = DateTime.UtcNow.AddDays(
                        int.Parse(configuration["Jwt:RefreshTokenDays"] ?? "30"))
                }, cancellationToken);
            if (createUserRefreshTokenResult.IsFailure)
                return StatusCode(500, new AuthRefreshApiResponse
                {
                    Message = "خطای در پردازش درخواست شما رخ داده است. لطفا مجددا تلاش نمایید.",
                    StatusCode = INTERNAL_SERVER_ERROR
                });

            // get auth cookie domain
            string? domain = configuration["AuthCookie:Domain"] ?? null;

            // update access token cookie for user authentication
            int expireAccessTokenMinutes =
                jwtService.GetExpireAccessTokenMinutes();
            Response.Cookies.Append("access_token", newAccessToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTimeOffset.UtcNow.AddMinutes(expireAccessTokenMinutes),
                Path = "/",
                Domain = webHostEnvironment.IsProduction() ? domain : null
            });

            // update refresh token cookie for user
            int refreshTokenExpireDays =
                    jwtService.GetExpireRefreshTokenDays();
            Response.Cookies.Append("refresh_token", newUserRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTimeOffset.UtcNow.AddDays(refreshTokenExpireDays),
                Path = "/",
                Domain = webHostEnvironment.IsProduction() ? domain : null
            });

            return Ok(new AuthRefreshApiResponse
            {
                Message = "success",
                StatusCode = SUCCESS
            });
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Operation canceled.");
            return StatusCode(499, new AuthRefreshApiResponse
            {
                Message = "درخواست لغو شد.",
                StatusCode = OPERATION_CANCELED
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return StatusCode(500, new AuthRefreshApiResponse
            {
                Message = "خطای در پردازش درخواست شما رخ داده است. لطفا مجددا تلاش نمایید.",
                StatusCode = INTERNAL_SERVER_ERROR
            });
        }
    }

    [HttpGet("SignOut")]
    [AppAuthorize]
    public IActionResult SignOutAsync()
    {
        try
        {
            // get auth cookie domain
            string? domain = configuration["AuthCookie:Domain"] ?? null;

            // remove user auth cookies
            var options = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/",
                Domain = webHostEnvironment.IsProduction() ? domain : null
            };

            Response.Cookies.Delete("access_token", options);
            Response.Cookies.Delete("refresh_token", options);

            return Ok(new AuthSignOutApiResponse
            {
                Message = "success",
                StatusCode = SUCCESS
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return StatusCode(500, new AuthSignOutApiResponse()
            {
                Message = "internal server error",
                StatusCode = INTERNAL_SERVER_ERROR
            });
        }
    }

    private async Task<bool> SetUserCredentialAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        // fetch user from database
        var userResult = await mediator.Send(
            new GetUserById.GetUserByIdQuery(userId), cancellationToken);
        if (userResult.IsFailure)
            return false;

        var user = userResult.Value;

        // fetch user roles from database
        var userRoles = await mediator.Send(
            new GetUserRolesById.GetUserRolesByIdQuery(userId), cancellationToken);

        // fetch user permissions from database
        var userPermissions = await mediator.Send(
            new GetUserPermissionsById.GetUserPermissionsByIdQuery(userId), cancellationToken);

        var jwtSign = new JwtService.UserJWTSignRequest(userId, user.UserName,
            user.FirstName, user.LastName, user.Email,
            userRoles.Select(userRole => userRole.RoleName),
            userPermissions.Select(userPermission => userPermission.PermissionSystemName));
        string accessToken =
            jwtService.GenerateAccessToken(jwtSign);

        string refreshToken = jwtService.GenerateRefreshToken();

        // insert user refresh token into database
        var userRefreshTokenResult =
            await mediator.Send(new CreateUserRefreshToken.CreateUserRefreshTokenCommand()
            {
                UserId = userId,
                Token = refreshToken,
                ExpireAt = DateTime.UtcNow.AddDays(
                    int.Parse(configuration["Jwt:RefreshTokenDays"] ?? "30"))
            }, cancellationToken);
        if (userRefreshTokenResult.IsFailure)
            return false;

        // get auth cookie domain
        string? domain = configuration["AuthCookie:Domain"] ?? null;

        // create access token cookie for user authentication
        int expireAccessTokenMinutes =
            jwtService.GetExpireAccessTokenMinutes();
        Response.Cookies.Append("access_token", accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTimeOffset.UtcNow.AddMinutes(expireAccessTokenMinutes),
            Path = "/",
            Domain = webHostEnvironment.IsProduction() ? domain : null
        });

        // create refresh token cookie for user
        int refreshTokenExpireDays = jwtService.GetExpireRefreshTokenDays();

        Response.Cookies.Append("refresh_token", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTimeOffset.UtcNow.AddDays(refreshTokenExpireDays),
            Path = "/",
            Domain = webHostEnvironment.IsProduction() ? domain : null
        });

        return true;
    }
}