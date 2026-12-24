using FluentValidation;
using Microsoft.Extensions.Options;

namespace ExpressValidator.Extensions.ValidationOnStart.Tests
{
	[TestFixture]
	public class ExpressOptionsValidatorTests
	{
		private class TestOptions
		{
			public string? Name { get; set; }
			public int Age { get; set; }
		}

		[Test]
		public void Should_CreateValidator_WithNameAndConfiguration()
		{
			// Arrange & Act
			var validator = ExpressOptionsValidator<TestOptions>.Create("test",
				_ => { /* configuration */ },
				OnFirstPropertyValidatorFailed.Continue);

			// Assert
			Assert.That(validator, Is.Not.Null);
		}

		[Test]
		public void Should_CreateValidator_UsingStaticCreateMethod()
		{
			// Arrange & Act
			var validator = ExpressOptionsValidator<TestOptions>.Create("test",
				_ => { /* configuration */ });

			// Assert
			Assert.That(validator, Is.Not.Null);
		}

		[Test]
		public void Should_ReturnSkip_WhenNameIsNullAndDoesNotMatchProvidedName()
		{
			// Arrange
			var validator = ExpressOptionsValidator<TestOptions>.Create(null!, (_) => { });
			var options = new TestOptions { Name = "test", Age = 25 };

			// Act
			var result = validator.Validate("different-name", options);

			// Assert
			Assert.That(result, Is.EqualTo(ValidateOptionsResult.Skip));
		}

		[Test]
		public void Should_ReturnSkip_WhenValidatorNameDoesNotMatchProvidedName()
		{
			// Arrange
			var validator = ExpressOptionsValidator<TestOptions>.Create("A", (_) => { });
			var options = new TestOptions { Name = "test", Age = 25 };

			// Act
			var result = validator.Validate("B", options);

			// Assert
			Assert.That(result, Is.EqualTo(ValidateOptionsResult.Skip));
		}

		[Test]
		public void Should_Validate_WhenValidatorNameMatchesProvidedName()
		{
			// Arrange
			var validator = ExpressOptionsValidator<TestOptions>.Create("A",
				(eb) => eb.AddProperty(o => o.Age).WithValidation(v => v.GreaterThan(18)));
			var options = new TestOptions { Name = "test", Age = 25 };

			// Act
			var result = validator.Validate("A", options);

			// Assert
			Assert.That(result, Is.EqualTo(ValidateOptionsResult.Success));
		}

		[Test]
		public void Should_Validate_WhenValidatorUsesDefaultNameAndProvidedNameIsDefault()
		{
			// Arrange
			var validator = ExpressOptionsValidator<TestOptions>.Create(Options.DefaultName,
				(eb) => eb.AddProperty(o => o.Age).WithValidation(v => v.GreaterThan(18)));
			var options = new TestOptions { Name = "test", Age = 25 };

			// Act
			var result = validator.Validate(Options.DefaultName, options);

			// Assert
			Assert.That(result, Is.EqualTo(ValidateOptionsResult.Success));
		}

		[Test]
		public void Should_ThrowArgumentNullException_WhenOptionsIsNull()
		{
			// Arrange
			var validator = ExpressOptionsValidator<TestOptions>.Create("test", (_) => { });

			// Act & Assert
			Assert.That(() => validator.Validate("test", null!),
				Throws.ArgumentNullException.With.Property("ParamName").EqualTo("options"));
		}

		[Test]
		public void Should_ReturnGuidanceFailure_When_WithAsyncValidation_Used()
		{
			// Arrange
			var validator = ExpressOptionsValidator<TestOptions>.Create(
				"test",
				(eb) => eb.AddProperty(o => o.Age)
				.WithAsyncValidation((o) => o.MustAsync(async (_, __) => { await Task.Delay(1); return true; })));

			// Act
			var result = validator.Validate("test", new TestOptions());

			// Assert
			var failures = result.Failures!.ToList();
			Assert.That(failures, Has.Count.EqualTo(1));
			Assert.That(failures[0], Does.Contain("uses asynchronous validation rules"));
			Assert.That(failures[0], Does.Contain("IValidateOptions/ValidateOnStart is synchronous"));
		}

		[Test]
		public void Should_ReturnGuidanceFailure_When_AsyncRule_PlacedInWithValidation()
		{
			// Arrange
			var validator = ExpressOptionsValidator<TestOptions>.Create(
				"test",
				(eb) => eb.AddProperty(o => o.Age)
				.WithValidation((o) => o.MustAsync(async (_, __) => { await Task.Delay(1); return true; })));

			// Act
			var result = validator.Validate("test", new TestOptions());

			// Assert
			var failures = result.Failures!.ToList();
			Assert.That(failures, Has.Count.EqualTo(1));
			Assert.That(failures[0], Does.Contain("uses asynchronous validation rules"));
		}

		[Test]
		public void Should_PropagateException_When_RuleThrowsNonAsyncException()
		{
			// Arrange
			var validator = ExpressOptionsValidator<TestOptions>.Create(
				"test",
				(eb) => eb.AddProperty(o => o.Age)
				.WithValidation(v => v.Custom((_, __) => throw new NotFiniteNumberException("boom"))));

			// Act & Assert
			Assert.Throws<NotFiniteNumberException>(
				() => validator.Validate("test", new TestOptions()));
		}
	}
}
