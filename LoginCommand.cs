using VOMS.Application.Interfaces.Identity;
using MediatR;
namespace VOMS.Application.Features.Auth.Commands.Login
{
    public class LoginCommand : IRequest<AuthResponse>
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
    {
        private readonly IAuthService _authService;
        public LoginCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }
        public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var loginRequest = new LoginRequest
            {
                Email = request.Email,
                Password = request.Password,
                RememberMe = request.RememberMe
            };
            return await _authService.LoginAsync(loginRequest);
        }
    }
}
