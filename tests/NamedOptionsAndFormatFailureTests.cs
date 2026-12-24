using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ExpressValidator.Extensions.ValidationOnStart.Tests
{
	[TestFixture]
	public class NamedOptionsAndFormatFailureTests
	{
		public class NamedOptions
		{
			public int Value { get; set; }
		}

		public class FmtOptions
		{
			public int Value { get; set; }
		}

		[Test]
		public void Should_ValidateOnlyMatchingName_WhenOptionsNameProvided()
		{
			// Arrange
			var configuration = new ConfigurationBuilder()
				.AddInMemoryCollection(new Dictionary<string, string?>
				{
					["NamedOptions:Value"] = "5"
				})
				.Build();

			var services = new ServiceCollection();
			services.AddSingleton<IConfiguration>(configuration);

			// Act
			services.AddOptionsWithExpressValidation<NamedOptions>(
				eb => eb.AddProperty(o => o.Value).WithValidation(v => v.GreaterThan(10)),
				"NamedOptions",
				optionsName: "A");

			var provider = services.BuildServiceProvider();
			var validator = provider.GetRequiredService<IValidateOptions<NamedOptions>>();
			var options = new NamedOptions { Value = 5 };

			// Assert
			var skipped = validator.Validate(Options.DefaultName, options);
			var failed = validator.Validate("A", options);
			var failures = failed.Failures!.ToList();

			Assert.That(skipped, Is.EqualTo(ValidateOptionsResult.Skip));
			Assert.That(failed.Succeeded, Is.False);
			Assert.That(failures, Has.Count.EqualTo(1));
			Assert.That(failures[0], Does.Contain("Value"));
			Assert.That(failures[0], Does.Contain("('A')"));
		}

		[Test]
		public void Should_UseCustomFormatFailure_WhenProvided()
		{
			// Arrange
			var configuration = new ConfigurationBuilder()
				.AddInMemoryCollection(new Dictionary<string, string?>
				{
					["FmtOptions:Value"] = "5"
				})
				.Build();

			var services = new ServiceCollection();
			services.AddSingleton<IConfiguration>(configuration);

			// Act
			services.AddOptionsWithExpressValidation<FmtOptions>(
				eb => eb.AddProperty(o => o.Value).WithValidation(v => v.GreaterThan(10)),
				"FmtOptions",
				formatFailure: (o, f) => $"custom:{f.PropertyName}:{o.Value}");

			var provider = services.BuildServiceProvider();
			var validator = provider.GetRequiredService<IValidateOptions<FmtOptions>>();
			var result = validator.Validate(Options.DefaultName, new FmtOptions { Value = 5 });

			// Assert
			var failures = result.Failures!.ToList();
			Assert.That(failures, Has.Count.EqualTo(1));
			Assert.That(failures[0], Is.EqualTo("custom:Value:5"));
		}

		[Test]
		public void Should_ValidateSucceed_WhenNamedOptionsValid()
		{
			// Arrange
			var configuration = new ConfigurationBuilder()
				.AddInMemoryCollection(new Dictionary<string, string?>
				{
					["NamedOptions:Value"] = "50"
				})
				.Build();

			var services = new ServiceCollection();
			services.AddSingleton<IConfiguration>(configuration);

			// Act
			services.AddOptionsWithExpressValidation<NamedOptions>(
				eb => eb.AddProperty(o => o.Value).WithValidation(v => v.GreaterThan(10)),
				"NamedOptions",
				optionsName: "A");

			var provider = services.BuildServiceProvider();
			var validator = provider.GetRequiredService<IValidateOptions<NamedOptions>>();
			var options = provider.GetRequiredService<IOptionsMonitor<NamedOptions>>().Get("A");

			// Assert
			Assert.That(
				validator.Validate("A", options),
				Is.EqualTo(ValidateOptionsResult.Success));
		}
	}
}
