using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ExpressValidator.Extensions.ValidationOnStart.Tests
{
	[TestFixture]
	public class StartupValidatorTests
	{
		public class StartupOptionsA
		{
			public int Value { get; set; }
		}

		public class StartupOptionsB
		{
			public int Count { get; set; }
		}

		private static IConfiguration BuildConfiguration(string aValue, string bCount)
		{
			return new ConfigurationBuilder()
				.AddInMemoryCollection(new Dictionary<string, string?>
				{
					["A:Value"] = aValue,
					["B:Count"] = bCount
				})
				.Build();
		}

		[Test]
		public void Should_NotThrow_WhenAllOptionsValid()
		{
			// Arrange
			var services = new ServiceCollection();
			services.AddSingleton(BuildConfiguration("50", "10"));

			services.AddOptionsWithExpressValidation<StartupOptionsA>(
				eb => eb.AddProperty(o => o.Value).WithValidation(v => v.GreaterThan(10)),
				"A");
			services.AddOptionsWithExpressValidation<StartupOptionsB>(
				eb => eb.AddProperty(o => o.Count).WithValidation(v => v.GreaterThan(5)),
				"B");

			var provider = services.BuildServiceProvider();
			var startupValidator = provider.GetRequiredService<IStartupValidator>();

			// Act & Assert
			Assert.DoesNotThrow(() => startupValidator.Validate());
		}

		[Test]
		public void Should_ThrowOptionsValidationException_WhenSingleOptionsTypeInvalid()
		{
			// Arrange
			var services = new ServiceCollection();
			_ = services.AddSingleton(BuildConfiguration("5", "10"));

			services.AddOptionsWithExpressValidation<StartupOptionsA>(
				eb => eb.AddProperty(o => o.Value).WithValidation(v => v.GreaterThan(10)),
				"A");
			services.AddOptionsWithExpressValidation<StartupOptionsB>(
				eb => eb.AddProperty(o => o.Count).WithValidation(v => v.GreaterThan(5)),
				"B");

			var provider = services.BuildServiceProvider();
			var startupValidator = provider.GetRequiredService<IStartupValidator>();

			// Act & Assert
			var thrown = Assert.Throws<OptionsValidationException>(() => startupValidator.Validate());
			Assert.That(thrown!.Failures, Has.Some.Contains("Value"));
		}
	}
}
