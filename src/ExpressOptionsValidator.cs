using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Options;

namespace ExpressValidator.Extensions.ValidationOnStart
{
	internal sealed class ExpressOptionsValidator<TOptions> : IValidateOptions<TOptions> where TOptions : class
	{
		private readonly IExpressValidator<TOptions> _expressValidator;
		private readonly string _name;
		private readonly Func<TOptions, ValidationFailure, string>? _formatFailure;

		private ExpressOptionsValidator(string name, Action<ExpressValidatorBuilder<TOptions>> configure, OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue, Func<TOptions, ValidationFailure, string>? formatFailure = null)
		{
			var eb = new ExpressValidatorBuilder<TOptions>(validationMode);
			configure(eb);
			_name = name;
			_formatFailure = formatFailure;
			_expressValidator = eb.Build();
		}

		internal string Name => _name;

		internal IExpressValidator<TOptions> Validator => _expressValidator;

		public static ExpressOptionsValidator<TOptions> Create(string name, Action<ExpressValidatorBuilder<TOptions>> configure, OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue, Func<TOptions, ValidationFailure, string>? formatFailure = null)
		{
			return new ExpressOptionsValidator<TOptions>(name, configure, validationMode, formatFailure);
		}

		public ValidateOptionsResult Validate(string? name, TOptions options)
		{
			if (!string.Equals(_name, name, StringComparison.Ordinal))
			{
				return ValidateOptionsResult.Skip;
			}

			ArgumentNullException.ThrowIfNull(options);

			try
			{
				var result = _expressValidator.Validate(options);
				if (result.IsValid)
				{
					return ValidateOptionsResult.Success;
				}

				var errors = new List<string>(result.Errors.Count);

				foreach (var failure in result.Errors)
				{
					errors.Add(FormatFailure(options, failure));
				}

				return ValidateOptionsResult.Fail(errors);
			}
			catch (Exception ex) when (IsAsyncValidationMisuse(ex))
			{
				return ValidateOptionsResult.Fail(
					$"Validation for {typeof(TOptions).Name} uses asynchronous validation rules, which cannot run during startup " +
					$"options validation (IValidateOptions/ValidateOnStart is synchronous). Use synchronous rules in WithValidation, " +
					$"or run async validation outside the options pipeline.");
			}
		}

		private string FormatFailure(TOptions options, ValidationFailure failure)
		{
			if (_formatFailure is not null)
			{
				return _formatFailure(options, failure);
			}

			return $"Validation failed for {typeof(TOptions).Name} ('{_name}').{failure.PropertyName} with the error: {failure.ErrorMessage}";
		}

		private static bool IsAsyncValidationMisuse(Exception ex)
		{
			return ex is AsyncValidatorInvokedSynchronouslyException
				|| (ex is InvalidOperationException ioe
					&& ioe.Message.StartsWith(
						"Object validator has a property or field with asynchronous validation rules",
						StringComparison.Ordinal));
		}
	}
}
