using CarterBookDemo.Models;
using FluentValidation;

namespace CarterBookDemo.Validators;

public class CreateBookRequestValidator : AbstractValidator<CreateBookRequest>
{
    public CreateBookRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("书名不能为空")
            .MaximumLength(200).WithMessage("书名不能超过200个字符");

        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("作者不能为空")
            .MaximumLength(100).WithMessage("作者姓名不能超过100个字符");

        RuleFor(x => x.ISBN)
            .NotEmpty().WithMessage("ISBN不能为空")
            .Matches(@"^(?:\d{9}[\dX]|\d{13})$").WithMessage("ISBN格式不正确");

        RuleFor(x => x.PublicationYear)
            .InclusiveBetween(1800, DateTime.Now.Year)
            .WithMessage($"出版年份必须在1800-{DateTime.Now.Year}之间");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("价格必须大于0")
            .LessThan(10000).WithMessage("价格不能超过10000");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("库存数量不能为负数");
    }
}