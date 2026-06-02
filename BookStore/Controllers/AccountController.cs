using BookStore.Models.Entities;
using BookStore.Models.Enum;
using BookStore.Models.ViewModels;
using BookStore.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly IOtpService _otpService;
        private readonly IResetPasswordTokenService _resetPasswordTokenService;
        private readonly ISecurityTrackingService _securityTrackingService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IUserService userService,
            IEmailService emailService,
            IEmailTemplateService emailTemplateService,
            IOtpService otpService,
            IResetPasswordTokenService resetPasswordTokenService,
            ISecurityTrackingService securityTrackingService,
            ILogger<AccountController> logger)
        {
            _userService = userService;
            _emailService = emailService;
            _emailTemplateService = emailTemplateService;
            _otpService = otpService;
            _resetPasswordTokenService = resetPasswordTokenService;
            _securityTrackingService = securityTrackingService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Register(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);
            User user = new User
            {
                Username = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                PasswordHash = model.Password
            };
            var result = await _userService.Register(user);
            if (result.Successed)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Login", "Account");
            }
            ModelState.AddModelError(string.Empty, result.Message);
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);
            // Ghi nhận nỗ lực đăng nhập (dù thành công hay thất bại) để theo dõi và phòng chống tấn công
            await _securityTrackingService.RecordFailedAttemptAsync(model.Email, AuthAction.Login);
            // Kiểm tra xem người dùng có bị khóa do quá nhiều lần đăng nhập thất bại hay không
            bool isAllowed = await _securityTrackingService.IsActionAllowedAsync(model.Email, AuthAction.Login);

            if(!isAllowed)
            {
                ModelState.AddModelError(string.Empty, "Bạn đã nhập sai thông tin đăng nhập quá nhiều lần. Vui lòng thử lại sau.");
                return View(model);
            }
            var result = await _userService.Login(model.Email, model.Password);
            if (!result.Successed)
            {
                ModelState.AddModelError(string.Empty, "Email hoặc Password không đúng");
                return View(model);
            }

            if (result.Data == null)
            {
                ModelState.AddModelError(string.Empty, "Đã có lỗi xảy ra, vui lòng thử lại sau");
                return View(model);
            }

            Response.Cookies.Append("JWTtoken", result.Data, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            string userAgent = Request.Headers["User-Agent"].ToString();
            string ipAddress = string.Empty;

            if (Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                var forwardedIps = Request.Headers["X-Forwarded-For"].ToString();
                if (!string.IsNullOrWhiteSpace(forwardedIps))
                {
                    ipAddress = forwardedIps.Split(',')[0].Trim();
                }
            }
            else
                ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown IP";

            string emailBody = await _emailTemplateService.GetLoginAlertTemplateAsync(model.Email, ipAddress, userAgent);

            _ = Task.Run(async () =>
            {
                try
                {
                    await _emailService.SendEmailAsync(model.Email, "Phát Hiện Đăng Nhập", emailBody);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending login alert email: {ex.Message}");
                }
            });
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [HttpGet]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("JWTtoken");
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult ForgotPassword() => View();
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            string otp = _otpService.CreateOtp(model.Email);
            string emailBody = await _emailTemplateService.GetForgotPasswordTemplateAsync(model.Email, otp);

            //Return View First Email Come After
            _ = Task.Run(async () =>
            {
                try
                {
                    await _emailService.SendEmailAsync(model.Email, "Mã OTP Xác Nhận", emailBody);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error sending OTP email to {model.Email}");
                }
            });
            
            return RedirectToAction("ValidateOtp", new { email = model.Email });
        }

        [HttpGet]
        public IActionResult ValidateOtp(string email)
        {
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("ForgotPassword");
            return View(new ValidateOtpViewModel { Email = email });
        }
        [HttpPost]
        public async Task<IActionResult> ValidateOtp(ValidateOtpViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Ghi nhận nỗ lực nhập OTP (dù thành công hay thất bại) để theo dõi và phòng chống tấn công
            await _securityTrackingService.RecordFailedAttemptAsync(model.Email, AuthAction.OtpInput);
            // Kiểm tra xem người dùng có bị khóa do quá nhiều lần nhập sai OTP hay không
            bool isAllowed = await _securityTrackingService.IsActionAllowedAsync(model.Email, AuthAction.OtpInput);

            if(!isAllowed)
            {
                ModelState.AddModelError(string.Empty, "Bạn đã nhập sai OTP quá nhiều lần. Vui lòng thử lại sau.");
                model.IsLocked = true;
                return View(model);
            }
            bool isValid = await _otpService.ValidateOtp(model.Email, model.OtpCode);
            if (!isValid)
            {
                ModelState.AddModelError(string.Empty, "Mã OTP không hợp lệ hoặc đã hết hạn");
                return View(model);
            }

            string resetPasswordToken = _resetPasswordTokenService.CreateResetPasswordToken(model.Email);

            return RedirectToAction("ResetPassword", new { email = model.Email, resetToken = resetPasswordToken});
        } 

        [HttpGet]
        public IActionResult ResetPassword(string email, string resetToken)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(resetToken))
            {
                return RedirectToAction("ForgotPassword");
            }

            var model = new ResetPasswordViewModel
            {
                Email = email,
                ResetToken = resetToken
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool isTokenValid = await _resetPasswordTokenService.ValidateResetPasswordTokenAsync(model.Email, model.ResetToken);
            if (!isTokenValid)
            {
                ModelState.AddModelError(string.Empty, "Đường dẫn khôi phục mật khẩu không hợp lệ hoặc đã hết hạn.");
                return View(model);
            }

            var result = await _userService.ResetPasswordAsync(model.Email, model.NewPassword);
            if (!result.Successed)
            {
                ModelState.AddModelError(string.Empty, result.Message ?? "Đã xảy ra lỗi khi đặt lại mật khẩu.");
                return View(model);
            }

            // Consume the token so it cannot be used again
            await _resetPasswordTokenService.RemoveResetPasswordTokenAsync(model.Email);

            TempData["SuccessMessage"] = "Mật khẩu của bạn đã được thay đổi thành công. Vui lòng đăng nhập lại.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ChangePasswordRequest()
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login");
            }

            string otp = _otpService.CreateOtp(email);
            string emailBody = await _emailTemplateService.GetForgotPasswordTemplateAsync(email, otp);

            // Gửi email ngầm dưới background
            _ = Task.Run(async () =>
            {
                try
                {
                    await _emailService.SendEmailAsync(email, "Mã OTP Xác Nhận", emailBody);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error sending OTP email for change password to {email}");
                }
            });

            return RedirectToAction("ValidateOtp", new { email = email });
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated || string.IsNullOrEmpty(User.Identity.Name))
                return RedirectToAction("Login");

            var user = await _userService.GetUserProfileAsync(User.Identity.Name);
            if (user == null)
                return NotFound();

            var viewModel = new UserProfileViewModel
            {
                FullName = user.UserDetail?.FullName,
                Gender = user.UserDetail?.Gender,
                DefaultAddress = user.UserDetail?.DefaultAddress,
                AvatarUrl = user.UserDetail?.AvatarUrl,
                Username = user.Username,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                Roles = user.UserRoles.Select(ur => ur.Role.DisplayName).ToList()
            };

            return View(viewModel);
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> UpdateProfile()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated || string.IsNullOrEmpty(User.Identity.Name))
                return RedirectToAction("Login");

            var user = await _userService.GetUserProfileAsync(User.Identity.Name);
            if (user == null)
                return NotFound();

            var viewModel = new ProfileViewModel();
            var detail = await _userService.GetOrCreateUserDetailAsync(user.Id);

            viewModel.FullName = detail.FullName;
            viewModel.Gender = detail.Gender;
            viewModel.DefaultAddress = detail.DefaultAddress;
            viewModel.AvatarUrl = detail.AvatarUrl;

            return View(viewModel);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(ProfileViewModel model)
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated || string.IsNullOrEmpty(User.Identity.Name))
                return RedirectToAction("Login");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userService.GetUserProfileAsync(User.Identity.Name);
            if (user == null)
                return NotFound();

            var result = await _userService.UpdateUserDetailAsync(user.Id, model);
            
            if (result.Successed)
            {
                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("Profile"); // Hoặc redirect về trang nào đó tuỳ ý
            }
            else
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
