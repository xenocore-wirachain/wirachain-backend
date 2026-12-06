using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.Extensions.Options;
using wirachain_backend.Auth.Application.Commands.Create;
using wirachain_backend.Auth.Application.Requests.Create;
using wirachain_backend.Auth.Domain.Facades;
using wirachain_backend.Auth.Domain.Services.Communication;
using wirachain_backend.Auth.Resources.Payloads;
using wirachain_backend.Security.Application.Requests.Auth;
using wirachain_backend.Security.Application.Services;
using wirachain_backend.Security.Domain.Repositories;
using wirachain_backend.Security.Domain.Services;
using wirachain_backend.Security.Domain.Services.Communication;
using wirachain_backend.Shared.Domain.Repositories;
using wirachain_backend.Shared.Domain.Services;
using wirachain_backend.Shared.Settings;

namespace wirachain_backend.Security.Services;

public class UserService(
    IUnitOfWork unitOfWork,
    IUserRepository userRepository,
    IJwtService jwtService,
    IMapper mapper,
    IAccountFacade accountFacade,
    IEmailService emailService,
    IOptions<EmailSettings> emailOptions) : IUserService
{
    private const int ResetTokenMinutes = 30;

    public async Task<RegisterResponse> RegisterAsync(RegisterUserRequest request)
    {
        try
        {
            var existingUser = await userRepository.FindByEmailAsync(request.Email);
            if (existingUser != null)
                throw new ApplicationException("Email already exists. You want to register an other type of account?.");

            await unitOfWork.BeginTransactionAsync();

            var command = mapper.Map<RegisterUserCommand>(request);
            var user = await accountFacade.RegisterUser(command);
            await unitOfWork.CommitTransactionAsync();

            // Payload 
            var registerPayload = new RegisterPayload
            {
                Id = user.Id,
                Email = user.Email,
                Phone = user.Phone,
                FullName = user.FullName,
            };

            return new RegisterResponse(registerPayload);
        }
        catch (Exception e)
        {
            return new RegisterResponse(e.Message);
        }
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest loginRequest)
    {
        var existingUser = await userRepository.FindByEmailAsync(loginRequest.Email);
        if(existingUser == null)
            throw new ApplicationException("Email does not exist. Please try again.");
        if (!BCrypt.Net.BCrypt.Verify(loginRequest.Password, existingUser.HashedPassword))
            throw new UnauthorizedAccessException("Incorrect password or email.");

        if (!existingUser.IsActive)
            throw new UnauthorizedAccessException("The account is inactive. Please contact your administrator.");

        var loginData = new LoginResponse.LoginResponseData
        {
            Email = existingUser.Email,
            FirstName = existingUser.FirstName,
            LastName = existingUser.LastName,
            UserId = existingUser.Id,
            AccessToken = jwtService.GenerateToken(existingUser),
            RefreshToken = "not_available", // TO-DO
        };
        
        return new LoginResponse(loginData);
    }

    public async Task ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        // The answer is the same whether the email exists or not, so accounts cannot be enumerated.
        var user = await userRepository.FindByEmailAsync(request.Email);
        if (user == null || !user.IsActive)
            return;

        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace('+', '-').Replace('/', '_').TrimEnd('=');

        await unitOfWork.BeginTransactionAsync();
        user.PasswordResetTokenHash = HashToken(token);
        user.PasswordResetExpiresAt = DateTime.UtcNow.AddMinutes(ResetTokenMinutes);
        userRepository.Update(user);
        await unitOfWork.CommitTransactionAsync();

        var link =
            $"{emailOptions.Value.FrontendUrl.TrimEnd('/')}/reset-pass?email={Uri.EscapeDataString(user.Email)}&token={token}";
        await emailService.SendAsync(user.Email, "WiraChain: restablecer contraseña",
            $"Hola {user.FirstName},\n\nPara restablecer tu contraseña ingresa al siguiente enlace (vence en {ResetTokenMinutes} minutos):\n{link}\n\nSi no solicitaste este cambio, ignora este mensaje.");
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await userRepository.FindByEmailAsync(request.Email);
        if (user == null || user.PasswordResetTokenHash == null || user.PasswordResetExpiresAt == null ||
            user.PasswordResetExpiresAt < DateTime.UtcNow ||
            user.PasswordResetTokenHash != HashToken(request.Token))
            throw new ApplicationException("The reset link is invalid or has expired.");

        if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 4)
            throw new ApplicationException("The new password is too short.");

        await unitOfWork.BeginTransactionAsync();
        user.HashedPassword = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        // The token can be used only once.
        user.PasswordResetTokenHash = null;
        user.PasswordResetExpiresAt = null;
        user.UpdatedAt = DateTime.Now;
        userRepository.Update(user);
        await unitOfWork.CommitTransactionAsync();
    }

    private static string HashToken(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}