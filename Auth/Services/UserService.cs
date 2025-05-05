using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Auth.Domain.Repositories;
using wirachain_backend.Auth.Domain.Services;
using wirachain_backend.Auth.Domain.Services.Communication;
using wirachain_backend.Auth.Resources.Payloads;
using wirachain_backend.Clinics.Domain.Models;
using wirachain_backend.Doctors.Domain.Models;
using wirachain_backend.Patients.Domain.Models;
using wirachain_backend.Shared.Domain.Enumerations;
using wirachain_backend.Shared.Domain.Repositories;
using wirachain_backend.Shared.Extensions.Enumerations;
using RegisterRequest = wirachain_backend.Auth.Resources.Requests.RegisterRequest;

namespace wirachain_backend.Auth.Services;

public class UserService(IUnitOfWork unitOfWork, IUserRepository userRepository) : IUserService
{
    public async Task<RegisterResponse> RegisterAsync(RegisterRequest registerRequest)
    {
        try
        {
            var existingUser = await userRepository.FindByEmailAsync(registerRequest.Email);
            if (existingUser != null)
                throw new ApplicationException("Email already exists. You want to register an other type of account?.");
            
            await unitOfWork.BeginTransactionAsync();
            var user = new User
            {
                Name = registerRequest.Name,
                Phone = registerRequest.Phone,
                Email = registerRequest.Email,
                HashedPassword = BCrypt.Net.BCrypt.HashPassword(registerRequest.Password),
                Type = (UserType)registerRequest.Type.ToEnum<UserType>()!
            };

            var dividedString = registerRequest.Name.Split(" ", 2, StringSplitOptions.RemoveEmptyEntries);
            var firstName = dividedString[0];
            var lastName = dividedString[1];
            
            Console.WriteLine($"{registerRequest.Type}");
            
            switch (registerRequest.Type.ToEnum<UserType>())
            {
                case UserType.Patient:
                    user.Patient = new Patient
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        DateOfBirth = registerRequest.DateOfBirth,
                        Gender = (Gender)registerRequest.Gender.ToEnum<Gender>()!,
                    };
                    break;
                case UserType.Doctor:
                    user.Doctor = new Doctor
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        DateOfBirth = registerRequest.DateOfBirth,
                        Gender = (Gender)registerRequest.Gender.ToEnum<Gender>()!
                    };
                    break;
                case UserType.ClinicAdministrator:
                    user.ClinicAdministrator = new AdministratorClinic
                    {
                        FirstName = firstName,
                        LastName = lastName,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        DateOfBirth = registerRequest.DateOfBirth,
                        Gender = (Gender)registerRequest.Gender.ToEnum<Gender>()!
                    };
                    break;
            }
            
            await userRepository.AddAsync(user);
            await unitOfWork.CommitTransactionAsync();
            
            // Payload 
            var registerPayload = new RegisterPayload
            {
                Id = user.Id,
                Email = user.Email,
                Phone = user.Phone,
                Name = user.Name,
            };
            
            return new RegisterResponse(registerPayload);
        }
        catch (Exception e)
        {
            return new RegisterResponse(e.Message);
        }
    }
}