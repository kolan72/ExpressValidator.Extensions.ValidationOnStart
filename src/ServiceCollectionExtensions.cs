using FluentValidation.Results;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ExpressValidator.Extensions.ValidationOnStart
{
	public static class ServiceCollectionExtensions
	{
		/// <summary>
		/// Adds options with express validation and binds configuration using the specified section name.
		/// </summary>
		public static IServiceCollection AddOptionsWithExpressValidation<TOptions>(
			this IServiceCollection services,
			Action<ExpressValidatorBuilder<TOptions>> action,
			string configurationSection,
			OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue,
			string? optionsName = null,
			Func<TOptions, ValidationFailure, string>? formatFailure = null)
		where TOptions : class
		{
			return AddValidatedOptions(
				services,
				action,
				validationMode,
				eb => eb.BindConfiguration(configurationSection),
				optionsName: optionsName,
				formatFailure: formatFailure);
		}

		/// <summary>
		/// Adds options with express validation and binds configuration using IConfiguration section.
		/// </summary>
		public static IServiceCollection AddOptionsWithExpressValidation<TOptions>(
			this IServiceCollection services,
			Action<ExpressValidatorBuilder<TOptions>> action,
			IConfiguration configuration,
			OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue,
			string? optionsName = null,
			Func<TOptions, ValidationFailure, string>? formatFailure = null)
		where TOptions : class
		{
			return AddValidatedOptions(
				services,
				action,
				validationMode,
				eb => eb.Bind(configuration),
				optionsName: optionsName,
				formatFailure: formatFailure);
		}

		/// <summary>
		/// Adds options with express validation and binds configuration using IConfiguration section with custom binder options.
		/// </summary>
		public static IServiceCollection AddOptionsWithExpressValidation<TOptions>(
			this IServiceCollection services,
			Action<ExpressValidatorBuilder<TOptions>> action,
			IConfiguration configuration,
			Action<BinderOptions>? configureBinder,
			OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue,
			string? optionsName = null,
			Func<TOptions, ValidationFailure, string>? formatFailure = null)
		where TOptions : class
		{
			return AddValidatedOptions(
				services,
				action,
				validationMode,
				eb => eb.Bind(configuration, configureBinder),
				optionsName: optionsName,
				formatFailure: formatFailure);
		}

		/// <summary>
		/// Adds options with express validation and binds configuration section by name with custom binder options.
		/// </summary>
		public static IServiceCollection AddOptionsWithExpressValidation<TOptions>(
			this IServiceCollection services,
			Action<ExpressValidatorBuilder<TOptions>> action,
			string configurationSection,
			Action<BinderOptions>? configureBinder,
			OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue,
			string? optionsName = null,
			Func<TOptions, ValidationFailure, string>? formatFailure = null)
		where TOptions : class
		{
			return AddValidatedOptions(
				services,
				action,
				validationMode,
				eb => eb.BindConfiguration(configurationSection, configureBinder),
				optionsName: optionsName,
				formatFailure: formatFailure);
		}

		/// <summary>
		/// Adds options with express validation using manual configuration (no config binding).
		/// </summary>
		public static IServiceCollection AddOptionsWithExpressValidation<TOptions>(
			this IServiceCollection services,
			Action<ExpressValidatorBuilder<TOptions>> validationAction,
			Action<TOptions> configureOptions,
			OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue,
			string? optionsName = null,
			Func<TOptions, ValidationFailure, string>? formatFailure = null)
		where TOptions : class
		{
			return AddValidatedOptions(
				services,
				validationAction,
				validationMode,
				eb => eb.Configure(configureOptions),
				optionsName: optionsName,
				formatFailure: formatFailure);
		}

		/// <summary>
		/// Adds options with express validation, binds configuration, and applies post-configuration.
		/// </summary>
		public static IServiceCollection AddOptionsWithExpressValidation<TOptions>(
			this IServiceCollection services,
			Action<ExpressValidatorBuilder<TOptions>> validationAction,
			string configurationSection,
			Action<TOptions> postConfigureOptions,
			OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue,
			string? optionsName = null,
			Func<TOptions, ValidationFailure, string>? formatFailure = null)
		where TOptions : class
		{
			return AddValidatedOptions(
				services,
				validationAction,
				validationMode,
				eb => eb.BindConfiguration(configurationSection),
				postConfigure: postConfigureOptions,
				optionsName: optionsName,
				formatFailure: formatFailure);
		}

		/// <summary>
		/// Adds options with express validation, binds IConfiguration, and applies post-configuration.
		/// </summary>
		public static IServiceCollection AddOptionsWithExpressValidation<TOptions>(
			this IServiceCollection services,
			Action<ExpressValidatorBuilder<TOptions>> validationAction,
			IConfiguration configuration,
			Action<TOptions> postConfigureOptions,
			OnFirstPropertyValidatorFailed validationMode = OnFirstPropertyValidatorFailed.Continue,
			string? optionsName = null,
			Func<TOptions, ValidationFailure, string>? formatFailure = null)
		where TOptions : class
		{
			return AddValidatedOptions(
				services,
				validationAction,
				validationMode,
				eb => eb.Bind(configuration),
				postConfigure: postConfigureOptions,
				optionsName: optionsName,
				formatFailure: formatFailure);
		}
		
		private static IServiceCollection AddValidatedOptions<TOptions>(
			IServiceCollection services,
			Action<ExpressValidatorBuilder<TOptions>> configure,
			OnFirstPropertyValidatorFailed mode,
			Action<OptionsBuilder<TOptions>> bind,
			Action<TOptions>? postConfigure = null,
			string? optionsName = null,
			Func<TOptions, ValidationFailure, string>? formatFailure = null) where TOptions : class
		{
			var optionsBuilder = string.IsNullOrEmpty(optionsName)
				? services.AddOptions<TOptions>()
				: services.AddOptions<TOptions>(optionsName);

			bind(optionsBuilder);
			optionsBuilder.ExpressValidate(configure, mode, formatFailure);

			if (postConfigure is not null)
			{
				optionsBuilder.PostConfigure(postConfigure);
			}

			optionsBuilder.ValidateOnStart();
			return services;
		}
	}
}
