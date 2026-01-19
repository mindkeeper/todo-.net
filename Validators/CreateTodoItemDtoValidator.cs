using FluentValidation;
using TodoApi.DTOs;

namespace TodoApi.Validators
{
    public class CreateTodoItemDtoValidator : AbstractValidator<CreateTodoItemDto>
    {
        public CreateTodoItemDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters")
                .Must(title => !string.IsNullOrWhiteSpace(title)).WithMessage("Title cannot be only whitespace");
        }
    }
}
