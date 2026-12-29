using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

namespace ProductManagement.Web.Localization;

public sealed class LocalizedIdentityErrorDescriber : IdentityErrorDescriber
{
    private readonly IStringLocalizer<SharedResources> _localizer;

    public LocalizedIdentityErrorDescriber(IStringLocalizer<SharedResources> localizer)
    {
        _localizer = localizer;
    }

    public override IdentityError DefaultError() => Error(nameof(DefaultError), "An unknown error occurred.");

    public override IdentityError ConcurrencyFailure() => Error(nameof(ConcurrencyFailure), "The record was modified by another user.");

    public override IdentityError PasswordMismatch() => Error(nameof(PasswordMismatch), "Incorrect password.");

    public override IdentityError InvalidToken() => Error(nameof(InvalidToken), "Invalid token.");

    public override IdentityError LoginAlreadyAssociated() => Error(nameof(LoginAlreadyAssociated), "A user with this login already exists.");

    public override IdentityError InvalidUserName(string? userName) => Error(nameof(InvalidUserName), $"User name '{userName}' is invalid.", userName ?? string.Empty);

    public override IdentityError InvalidEmail(string? email) => Error(nameof(InvalidEmail), $"Email '{email}' is invalid.", email ?? string.Empty);

    public override IdentityError DuplicateUserName(string userName) => Error(nameof(DuplicateUserName), $"User name '{userName}' is already taken.", userName);

    public override IdentityError DuplicateEmail(string email) => Error(nameof(DuplicateEmail), $"Email '{email}' is already taken.", email);

    public override IdentityError InvalidRoleName(string? role) => Error(nameof(InvalidRoleName), $"Role name '{role}' is invalid.", role ?? string.Empty);

    public override IdentityError DuplicateRoleName(string role) => Error(nameof(DuplicateRoleName), $"Role name '{role}' is already taken.", role);

    public override IdentityError UserAlreadyHasPassword() => Error(nameof(UserAlreadyHasPassword), "User already has a password set.");

    public override IdentityError UserLockoutNotEnabled() => Error(nameof(UserLockoutNotEnabled), "Lockout is not enabled for this user.");

    public override IdentityError UserAlreadyInRole(string role) => Error(nameof(UserAlreadyInRole), $"User already in role '{role}'.", role);

    public override IdentityError UserNotInRole(string role) => Error(nameof(UserNotInRole), $"User is not in role '{role}'.", role);

    public override IdentityError PasswordTooShort(int length) => Error(nameof(PasswordTooShort), $"Passwords must be at least {length} characters.", length);

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => Error(nameof(PasswordRequiresUniqueChars), $"Passwords must use at least {uniqueChars} different characters.", uniqueChars);

    public override IdentityError PasswordRequiresNonAlphanumeric() => Error(nameof(PasswordRequiresNonAlphanumeric), "Passwords must have at least one non alphanumeric character.");

    public override IdentityError PasswordRequiresDigit() => Error(nameof(PasswordRequiresDigit), "Passwords must have at least one digit ('0'-'9').");

    public override IdentityError PasswordRequiresLower() => Error(nameof(PasswordRequiresLower), "Passwords must have at least one lowercase ('a'-'z').");

    public override IdentityError PasswordRequiresUpper() => Error(nameof(PasswordRequiresUpper), "Passwords must have at least one uppercase ('A'-'Z').");

    public override IdentityError RecoveryCodeRedemptionFailed() => Error(nameof(RecoveryCodeRedemptionFailed), "Recovery code redemption failed.");

    private IdentityError Error(string code, string fallback, params object[] arguments)
    {
        var localized = arguments.Length == 0 ? _localizer[code] : _localizer[code, arguments];
        return new IdentityError
        {
            Code = code,
            Description = localized.ResourceNotFound ? fallback : localized.Value
        };
    }
}
