using FluentValidation;
using Microsoft.Extensions.Configuration;
using ValidateBirthDateApp1.Models;
using static ConsoleConfigurationLibrary.Classes.Configuration;

namespace ValidateBirthDateApp1.LanguageExtensions;
/// <summary>
/// Provides extension methods for configuring validation rules using the FluentValidation library.
/// </summary>
/// <remarks>
/// This class contains methods that extend the functionality of the <see cref="IRuleBuilder{T, TProperty}"/>
/// interface, enabling the addition of custom validation rules for specific scenarios.
/// </remarks>
public static class RuleBuilderExtensions
{
    /// <param name="ruleBuilder">
    /// The <see cref="IRuleBuilder{T, TProperty}"/> to which the validation rule is applied.
    /// </param>
    /// <typeparam name="T">The type of the object being validated.</typeparam>
    extension<T>(IRuleBuilder<T, DateOnly> ruleBuilder)
    {
        /// <summary>
        /// Adds a validation rule to ensure that a <see cref="DateOnly"/> value representing a birthdate
        /// falls within a valid range of years.
        /// </summary>
        /// <returns>
        /// An <see cref="IRuleBuilderOptions{T, TProperty}"/> that allows further configuration of the validation rule.
        /// </returns>
        /// <remarks>
        /// The valid range for the birthdate is determined dynamically based on the current year and
        /// a minimum year offset specified in the application's configuration.
        /// </remarks>
        /// <exception cref="ArgumentNullException">
        /// Thrown if the configuration section for <see cref="DateOnlyConfiguration"/> is not found or is null.
        /// </exception>
        public IRuleBuilderOptions<T, DateOnly> BirthDateRule()
        {
            var section = JsonRoot().GetSection(nameof(DateOnlyConfiguration));
            var minYear = DateTime.Now.AddYears(section.Get<DateOnlyConfiguration>()!.MinYear).Year;

            return ruleBuilder
                .Must(x => x.Year > minYear && x.Year <= DateTime.Now.Year)
                .WithMessage($"Birth date must be greater than {minYear} " +
                             $"year and less than or equal to {DateTime.Now.Year} ");
        }
    }


    
}

