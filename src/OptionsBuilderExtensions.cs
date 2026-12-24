using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace ExpressValidator.Extensions.ValidationOnStart
{
	/// <summary>
	/// Extension methods for registering ExpressValidator-based validation on an <see cref="OptionsBuilder{TOptions}"/>.
	/// </summary>
	public static class OptionsBuilderExtensions
	{
		/// <summary>
		/// Registers synchronous startup validation of <typeparamref name="TOptions"/> using the given rule configuration.
		/// </summary>
		/// <remarks>
		/// The validation runs through <see cref="IValidateOptions{TOptions}"/> and is triggered by
		/// <c>ValidateOnStart()</c> or whenever options are resolved. Only the options instance whose name matches
		/// the builder name is validated; other named instances are skipped.
		/// A singleton <see cref="IExpressValidator{TOptions}"/> sharing the same built validator is also registered
		/// for runtime use (unless one is already registered).
		/// </remarks>
		/// <typeparam name="TOptions">The options type.</typeparam>
		/// <param name="builder">The options builder.</param>
		/// <param name="action">Action that configures the validation rules.</param>
		/// <param name="validationMode">Whether to stop or continue after the first failing property.</param>
		/// <param name="formatFailure">
		/// Optional factory that formats a single validation failure into the final message;
		/// when omitted a default message including the options type and name is used.
		/// </param>
		/// <returns>The same <see cref="OptionsBuilder{TOptions}"/> instance for chaining.</returns>
		public static OptionsBuilder<TOptions> ExpressValidate<TOptions>(
			this OptionsBuilder<TOptions> builder, Action<ExpressValidatorBuilder<TOptions>> action,
			OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue,
			Func<TOptions, ValidationFailure, string>? formatFailure = null)
			where TOptions : class
		{
			builder.Services.AddSingleton<IValidateOptions<TOptions>>(
				 (_) => ExpressOptionsValidator<TOptions>.Create(
					builder.Name
					, action,
					validationMode,
					formatFailure));

			RegisterRuntimeValidator<TOptions>(builder);

			return builder;
		}

		private static void RegisterRuntimeValidator<TOptions>(OptionsBuilder<TOptions> builder)
			where TOptions : class
		{
			builder.Services.TryAddSingleton<IExpressValidator<TOptions>>(sp =>
			{
				var optionsValidator = sp.GetServices<IValidateOptions<TOptions>>()
					.OfType<ExpressOptionsValidator<TOptions>>()
					.First(v => v.Name == builder.Name);

				return optionsValidator.Validator;
			});
		}
	}
}
