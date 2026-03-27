using Microsoft.AspNetCore.Identity;
using Shared.Application;
using Shared.Events;
using Shared.Infrastructure;
using UserService.Application.Dto;
using UserService.Domain;

namespace UserService.Application.Services;

public class UserService(
    IPasswordHasher<User> passwordHasher,
    IUserRepository userRepository,
    IUserTokenGenerator tokenGenerator,
    IEventPublisher eventPublisher
) : IUserService
{
    public async Task CreateUserAsync(CreateUserDto createUserDto)
    {
        DtoValidator.Validate(createUserDto);

        if (await userRepository.GetUserByEmailAsync(createUserDto.Email) != null)
        {
            throw new DomainException($"User with email {createUserDto.Email} already exists");
        }

        //map to domain model via automapper?
        var user = new User(
            createUserDto.FirstName,
            createUserDto.LastName,
            createUserDto.Email,
            passwordHasher.HashPassword(null, createUserDto.Password));

        await userRepository.CreateUserAsync(user);
        await eventPublisher.PublishAsync(new UserCreated(user.Id, user.Email, user.FirstName, user.LastName, DateTime.UtcNow ));
        await userRepository.SaveChangesAsync();
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
    {
        DtoValidator.Validate(loginDto);

        var user = await userRepository.GetUserByEmailAsync(loginDto.Email);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid username or password");
        }

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid username or password");
        }

        return new LoginResponseDto
        {
            Bearer = tokenGenerator.GenerateToken(user)
        };
    }
}