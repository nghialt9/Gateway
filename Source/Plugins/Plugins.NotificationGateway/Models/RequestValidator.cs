using System;
using System.Collections.Generic;
using System.Linq;

public class ValidationResult
{
    public bool IsValid { get; }
    public string ErrorMessage { get; }

    public ValidationResult(bool isValid, string errorMessage = null)
    {
        IsValid = isValid;
        ErrorMessage = errorMessage;
    }

    public static ValidationResult Success => new ValidationResult(true);

    public static ValidationResult Failure(string errorMessage) => new ValidationResult(false, errorMessage);
}

public class Validator<T> where T : class
{
    private readonly T _entity;
    private readonly IReadOnlyDictionary<Func<T, string>, string> _validationRules;

    public Validator(T entity, IReadOnlyDictionary<Func<T, string>, string> validationRules)
    {
        _entity = entity ?? throw new ArgumentNullException(nameof(entity));
        _validationRules = validationRules ?? throw new ArgumentNullException(nameof(validationRules));
    }

    public ValidationResult Validate()
    {
        var invalidRule = _validationRules
            .FirstOrDefault(rule => string.IsNullOrWhiteSpace(rule.Key(_entity)));

        return invalidRule.Key != null
            ? ValidationResult.Failure(invalidRule.Value)
            : ValidationResult.Success;
    }
}