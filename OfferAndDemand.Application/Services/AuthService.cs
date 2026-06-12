using OfferAndDemand.Application.DTOs.Auth;
using OfferAndDemand.Application.Enums;
using OfferAndDemand.Application.Interfaces;
using OfferAndDemand.Domain.Constants;
using OfferAndDemand.Domain.Entities;

namespace OfferAndDemand.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ICurrentUserService _currentUserService;

    public AuthService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IJwtTokenGenerator jwtTokenGenerator,
        IPasswordHasher passwordHasher,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _passwordHasher = passwordHasher;
        _currentUserService = currentUserService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.ExistsByUserNameAsync(request.UserName, cancellationToken))
            throw new Exception("Username already exists.");

        if (await _userRepository.ExistsByMobileAsync(request.Mobile, cancellationToken))
            throw new Exception("Mobile already exists.");

        var selectedRole = request.UserType switch
        {
            UserType.Supplier => RoleNames.SUPPLIER,
            UserType.Demander => RoleNames.DEMANDER,
            _ => throw new ArgumentException("Invalid user type.")
        };

        var roles = await _roleRepository.GetByNamesAsync(new List<string> { selectedRole }, cancellationToken);

        if (roles.Count != 1)
            throw new Exception("Selected role is invalid."); 
        
        var user = new User
        {
            FullName = request.FullName,
            UserName = request.UserName,
            Mobile = request.Mobile,
            Email = request.Email,
            Address = request.Address,
            CompanyName = request.CompanyName,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            UserRoles = new List<UserRole>()
        };

        foreach (var role in roles)
        {
            user.UserRoles.Add(new UserRole
            {
                RoleId = role.RoleId,
                User = user
            });
        }

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        var userRoles = roles.Select(r => r.RoleName).ToList();
        var token = _jwtTokenGenerator.GenerateToken(user, userRoles);

        return new AuthResponseDto
        {
            UserId = user.UserId,
            FullName = user.FullName,
            UserName = user.UserName,
            Mobile = user.Mobile,
            Roles = userRoles,
            Token = token
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByUserNameAsync(request.UserName, cancellationToken);

        if (user is null)
            throw new Exception("Invalid username or password.");

        var passwordValid = _passwordHasher.VerifyPassword(user.PasswordHash, request.Password);

        if (!passwordValid)
            throw new Exception("Invalid username or password.");

        var roles = user.UserRoles.Select(x => x.Role.RoleName).ToList();

        var token = _jwtTokenGenerator.GenerateToken(user, roles);

        return new AuthResponseDto
        {
            UserId = user.UserId,
            FullName = user.FullName,
            UserName = user.UserName,
            Mobile = user.Mobile,
            Roles = roles,
            Token = token
        };
    }

    public async Task<CurrentUserDto> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || !_currentUserService.UserId.HasValue)
            throw new UnauthorizedAccessException("User is not authenticated.");

        var user = await _userRepository.GetByIdAsync(_currentUserService.UserId.Value, cancellationToken);

        if (user is null)
            throw new Exception("User not found.");

        return new CurrentUserDto
        {
            UserId = user.UserId,
            UserName = user.UserName,
            FullName = user.FullName,
            Mobile = user.Mobile,
            Roles = user.UserRoles.Select(x => x.Role.RoleName).ToList()
        };
    }
}