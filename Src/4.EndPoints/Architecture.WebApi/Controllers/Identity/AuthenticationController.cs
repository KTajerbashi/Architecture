//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Identity.Data;
//using Microsoft.AspNetCore.Mvc;

namespace Architecture.WebApi.Controllers.Identity;

[Privilege("Identity", "Authentication", "احرازهویت")]
public class AuthenticationController(IMediator mediator) : BaseController(mediator)
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        await Task.CompletedTask;
        return Ok(new
        {
            success = true,
            message = "Success"
        });
    }

    //    private readonly IAuthenticationService _authService;

    //    public AuthenticationController(IAuthenticationService authService)
    //        => _authService = authService;

    //    // ---------- ثبت‌نام و ورود ----------

    //    [HttpPost("register")]
    //    [AllowAnonymous]
    //    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    //    {
    //        var result = await _authService.RegisterAsync(request, ct);
    //        return CreatedAtAction(nameof(Me), result);
    //    }

    //    [HttpPost("login")]
    //    [AllowAnonymous]
    //    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    //    {
    //        var result = await _authService.LoginAsync(request, ct);
    //        return Ok(result); // AccessToken + RefreshToken + ExpiresAt
    //    }

    //    [HttpPost("logout")]
    //    [Authorize]
    //    public async Task<IActionResult> Logout([FromBody] LogoutRequest request, CancellationToken ct)
    //    {
    //        await _authService.LogoutAsync(User.GetUserId(), request.RefreshToken, ct);
    //        return NoContent();
    //    }

    //    // ---------- توکن ----------

    //    [HttpPost("refresh-token")]
    //    [AllowAnonymous]
    //    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken ct)
    //        => Ok(await _authService.RefreshTokenAsync(request, ct));

    //    [HttpPost("revoke-token")]
    //    [Authorize]
    //    public async Task<IActionResult> RevokeToken([FromBody] RevokeTokenRequest request, CancellationToken ct)
    //    {
    //        await _authService.RevokeTokenAsync(User.GetUserId(), request.RefreshToken, ct);
    //        return NoContent();
    //    }

    //    // ---------- پروفایل کاربر جاری ----------

    //    [HttpGet("me")]
    //    [Authorize]
    //    public async Task<IActionResult> Me(CancellationToken ct)
    //        => Ok(await _authService.GetCurrentUserAsync(User.GetUserId(), ct));

    //    // ---------- تأیید ایمیل / موبایل ----------

    //    [HttpPost("confirm-email")]
    //    [AllowAnonymous]
    //    public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request, CancellationToken ct)
    //    {
    //        await _authService.ConfirmEmailAsync(request, ct);
    //        return NoContent();
    //    }

    //    [HttpPost("resend-confirmation")]
    //    [AllowAnonymous]
    //    public async Task<IActionResult> ResendConfirmation([FromBody] ResendConfirmationRequest request, CancellationToken ct)
    //    {
    //        await _authService.ResendConfirmationAsync(request, ct);
    //        return Accepted();
    //    }

    //    // ---------- رمز عبور ----------

    //    [HttpPost("forgot-password")]
    //    [AllowAnonymous]
    //    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken ct)
    //    {
    //        await _authService.ForgotPasswordAsync(request, ct);
    //        return Accepted(); // همیشه یکسان جواب بده تا وجود/عدم وجود کاربر لو نرود
    //    }

    //    [HttpPost("reset-password")]
    //    [AllowAnonymous]
    //    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
    //    {
    //        await _authService.ResetPasswordAsync(request, ct);
    //        return NoContent();
    //    }

    //    [HttpPost("change-password")]
    //    [Authorize]
    //    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
    //    {
    //        await _authService.ChangePasswordAsync(User.GetUserId(), request, ct);
    //        return NoContent();
    //    }

    //    // ---------- احراز هویت دو مرحله‌ای (2FA) ----------

    //    [HttpPost("2fa/enable")]
    //    [Authorize]
    //    public async Task<IActionResult> EnableTwoFactor(CancellationToken ct)
    //        => Ok(await _authService.EnableTwoFactorAsync(User.GetUserId(), ct)); // QR / shared key

    //    [HttpPost("2fa/verify")]
    //    [Authorize]
    //    public async Task<IActionResult> VerifyTwoFactor([FromBody] VerifyTwoFactorRequest request, CancellationToken ct)
    //        => Ok(await _authService.VerifyTwoFactorAsync(User.GetUserId(), request, ct)); // recovery codes

    //    [HttpPost("2fa/login")]
    //    [AllowAnonymous]
    //    public async Task<IActionResult> LoginWithTwoFactor([FromBody] TwoFactorLoginRequest request, CancellationToken ct)
    //        => Ok(await _authService.LoginWithTwoFactorAsync(request, ct));

    //    [HttpPost("2fa/disable")]
    //    [Authorize]
    //    public async Task<IActionResult> DisableTwoFactor([FromBody] DisableTwoFactorRequest request, CancellationToken ct)
    //    {
    //        await _authService.DisableTwoFactorAsync(User.GetUserId(), request, ct);
    //        return NoContent();
    //    }

    //    // ---------- ورود خارجی (Google, ...) ----------

    //    [HttpPost("external-login")]
    //    [AllowAnonymous]
    //    public async Task<IActionResult> ExternalLogin([FromBody] ExternalLoginRequest request, CancellationToken ct)
    //        => Ok(await _authService.ExternalLoginAsync(request, ct));
}
