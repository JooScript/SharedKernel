
namespace SharedKernel.Domains.Types;

public record ValidationResult<T>(bool IsValid, IReadOnlyList<T> Errors)
{
    public static ValidationResult<T> Success => new(true, []);

    public static ValidationResult<T> Fail(params T[] errors) => new(false, errors);
}

public record ValidationResult(bool IsValid, IReadOnlyList<string> Errors)
    : ValidationResult<string>(IsValid, Errors)
{
    public new static ValidationResult Success => new(true, []);

    public new static ValidationResult Fail(params string[] errors) => new(false, errors);
}
