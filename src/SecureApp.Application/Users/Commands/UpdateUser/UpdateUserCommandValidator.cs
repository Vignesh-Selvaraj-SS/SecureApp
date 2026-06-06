using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SecureApp.Application.Common.Interfaces;
using SecureApp.Domain.Enums;

namespace SecureApp.Application.Users.Commands.UpdateUser;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MustAsync(BeUniqueEmail).WithMessage("The specified email already exists for another user.");

        RuleFor(v => v.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name must not exceed 100 characters.");

        RuleFor(v => v.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name must not exceed 100 characters.");

        RuleFor(v => v.Status)
            .Must(status => Enum.TryParse<UserStatus>(status, true, out _))
            .WithMessage("Status must be Active, Inactive, or Suspended.");

        RuleFor(v => v.Roles)
            .NotEmpty().WithMessage("At least one role must be assigned.");
    }

    private async Task<bool> BeUniqueEmail(UpdateUserCommand model, string email, CancellationToken cancellationToken)
    {
        return !await _context.Users
            .AnyAsync(u => u.Email.ToLower() == email.ToLower() && u.Id != model.Id && !u.IsDeleted, cancellationToken);
    }
}
