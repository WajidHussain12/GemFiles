using VOMS.Domain.Entities.lcs_voms.SecurityUserManagementEntities;
using VOMS.Application.Interfaces.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;
namespace VOMS.Infrastructure.Services.Identity
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                // Find user by email
                var user = await _userManager.FindByEmailAsync(request.Email);
                if (user == null)
                {
                    return new AuthResponse
                    {
                        Success = false,
                        Message = "Invalid email or password",
                        Errors = new List<string> { "User not found" }
                    };
                }

                // Check if user is active
                if (!user.IsActive)
                {
                    return new AuthResponse
                    {
                        Success = false,
                        Message = "Your account has been deactivated. Please contact administrator.",
                        Errors = new List<string> { "Account deactivated" }
                    };
                }

                // Attempt sign in
                var result = await _signInManager.PasswordSignInAsync(
                    user.UserName,
                    request.Password,
                    request.RememberMe,
                    lockoutOnFailure: true);

                if (!result.Succeeded)
                {
                    var errors = new List<string>();
                    if (result.IsLockedOut)
                        errors.Add("Account is locked out");
                    else if (result.IsNotAllowed)
                        errors.Add("Sign in not allowed");
                    else
                        errors.Add("Invalid email or password");

                    return new AuthResponse
                    {
                        Success = false,
                        Message = "Login failed",
                        Errors = errors
                    };
                }

                // Update last login
                user.LastLogin = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                // Get user roles
                var roles = await _userManager.GetRolesAsync(user);

                // Generate tokens
                var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email, roles.ToList());
                var refreshToken = _tokenService.GenerateRefreshToken();

                // Save refresh token
                var refreshTokenExpiration = DateTime.UtcNow.AddDays(7);
                await _tokenService.SaveRefreshTokenAsync(user.Id, refreshToken, refreshTokenExpiration);

                return new AuthResponse
                {
                    Success = true,
                    Message = "Login successful",
                    Token = accessToken,
                    RefreshToken = refreshToken,
                    TokenExpiration = DateTime.UtcNow.AddHours(1),
                    User = new UserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FullName = user.FullName,
                        EmployeeId = user.EmployeeId,
                        IsActive = user.IsActive,
                        LastLogin = user.LastLogin
                    },
                    Roles = roles.ToList()
                };
            }
            catch (Exception ex)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "An error occurred during login",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                // Check if user already exists
                var existingUser = await _userManager.FindByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return new AuthResponse
                    {
                        Success = false,
                        Message = "User already exists",
                        Errors = new List<string> { "Email is already registered" }
                    };
                }

                // Validate password confirmation
                if (request.Password != request.ConfirmPassword)
                {
                    return new AuthResponse
                    {
                        Success = false,
                        Message = "Passwords do not match",
                        Errors = new List<string> { "Password confirmation failed" }
                    };
                }

                // Create new user
                var user = new ApplicationUser
                {
                    UserName = request.Email,
                    Email = request.Email,
                    FullName = request.FullName,
                    EmployeeId = request.EmployeeId,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    EmailConfirmed = false // Set to true if you don't require email confirmation
                };

                var result = await _userManager.CreateAsync(user, request.Password);

                if (!result.Succeeded)
                {
                    return new AuthResponse
                    {
                        Success = false,
                        Message = "User registration failed",
                        Errors = result.Errors.Select(e => e.Description).ToList()
                    };
                }

                // Assign default role
                await _userManager.AddToRoleAsync(user, "Viewer");

                // Auto sign-in after registration (optional)
                await _signInManager.SignInAsync(user, isPersistent: false);

                // Get user roles
                var roles = await _userManager.GetRolesAsync(user);

                // Generate tokens
                var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Email, roles.ToList());
                var refreshToken = _tokenService.GenerateRefreshToken();

                // Save refresh token
                var refreshTokenExpiration = DateTime.UtcNow.AddDays(7);
                await _tokenService.SaveRefreshTokenAsync(user.Id, refreshToken, refreshTokenExpiration);

                return new AuthResponse
                {
                    Success = true,
                    Message = "Registration successful",
                    Token = accessToken,
                    RefreshToken = refreshToken,
                    TokenExpiration = DateTime.UtcNow.AddHours(1),
                    User = new UserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FullName = user.FullName,
                        EmployeeId = user.EmployeeId,
                        IsActive = user.IsActive
                    },
                    Roles = roles.ToList()
                };
            }
            catch (Exception ex)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "An error occurred during registration",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            try
            {
                await _signInManager.SignOutAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<AuthResponse> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                // Validate refresh token
                var isValid = await _tokenService.ValidateRefreshTokenAsync(refreshToken);
                if (!isValid)
                {
                    return new AuthResponse
                    {
                        Success = false,
                        Message = "Invalid refresh token",
                        Errors = new List<string> { "Token validation failed" }
                    };
                }

                // Get user ID from refresh token
                var userId = await _tokenService.GetUserIdFromRefreshTokenAsync(refreshToken);
                if (userId == null)
                {
                    return new AuthResponse
                    {
                        Success = false,
                        Message = "Invalid refresh token",
                        Errors = new List<string> { "User not found" }
                    };
                }

                // Get user
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user == null || !user.IsActive)
                {
                    return new AuthResponse
                    {
                        Success = false,
                        Message = "User not found or inactive",
                        Errors = new List<string> { "Invalid user" }
                    };
                }

                // Get user roles
                var roles = await _userManager.GetRolesAsync(user);

                // Generate new tokens
                var newAccessToken = _tokenService.GenerateAccessToken(user.Id, user.Email, roles.ToList());
                var newRefreshToken = _tokenService.GenerateRefreshToken();

                // Revoke old refresh token
                await _tokenService.RevokeRefreshTokenAsync(refreshToken);

                // Save new refresh token
                var refreshTokenExpiration = DateTime.UtcNow.AddDays(7);
                await _tokenService.SaveRefreshTokenAsync(user.Id, newRefreshToken, refreshTokenExpiration);

                return new AuthResponse
                {
                    Success = true,
                    Message = "Token refreshed successfully",
                    Token = newAccessToken,
                    RefreshToken = newRefreshToken,
                    TokenExpiration = DateTime.UtcNow.AddHours(1),
                    User = new UserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FullName = user.FullName,
                        EmployeeId = user.EmployeeId,
                        IsActive = user.IsActive,
                        LastLogin = user.LastLogin
                    },
                    Roles = roles.ToList()
                };
            }
            catch (Exception ex)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "An error occurred during token refresh",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordRequest request)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(request.UserId.ToString());
                if (user == null)
                    return false;

                var result = await _userManager.ChangePasswordAsync(
                    user,
                    request.CurrentPassword,
                    request.NewPassword);

                return result.Succeeded;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                    return false;

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                
                // TODO: Send email with reset token
                // await _emailService.SendPasswordResetEmailAsync(user.Email, token);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(request.Email);
                if (user == null)
                    return false;

                var result = await _userManager.ResetPasswordAsync(
                    user,
                    request.Token,
                    request.NewPassword);

                return result.Succeeded;
            }
            catch
            {
                return false;
            }
        }
    }
}