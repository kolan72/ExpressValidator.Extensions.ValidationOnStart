using System.Diagnostics;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ExpressValidator.Extensions.ValidationOnStart.Tests
{
	[TestFixture]
	public class ConfigurationReloadTests
	{
		public class ReloadOptions
		{
			public int Value { get; set; }
		}

		private sealed class CountingValidator : IValidateOptions<ReloadOptions>
		{
			private int _count;

			public int Count => Volatile.Read(ref _count);

			public ValidateOptionsResult Validate(string? name, ReloadOptions options)
			{
				Interlocked.Increment(ref _count);
				return ValidateOptionsResult.Success;
			}
		}

		[Test]
		public void Should_RevalidateOnReload_WhenConfigurationFileChanges()
		{
			var dir = Path.Combine(Path.GetTempPath(), "kilo_f4a_" + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(dir);
			var file = Path.Combine(dir, "config.json");
			File.WriteAllText(file, "{ \"Value\": 50 }");

			try
			{
				var configuration = new ConfigurationBuilder()
					.SetBasePath(dir)
					.AddJsonFile("config.json", optional: false, reloadOnChange: true)
					.Build();

				var services = new ServiceCollection();
				services.AddSingleton<IConfiguration>(configuration);
				services.AddOptionsWithExpressValidation<ReloadOptions>(
					eb => eb.AddProperty(o => o.Value).WithValidation(v => v.GreaterThan(10)),
					configuration);

				var counter = new CountingValidator();
				services.AddSingleton<IValidateOptions<ReloadOptions>>(counter);

				using var provider = services.BuildServiceProvider();
				var monitor = provider.GetRequiredService<IOptionsMonitor<ReloadOptions>>();

				Assert.That(monitor.CurrentValue.Value, Is.EqualTo(50));
				var afterInitialRead = counter.Count;

				File.WriteAllText(file, "{ \"Value\": 60 }");

				var updated = PollUntil(
					() => monitor.CurrentValue.Value == 60,
					TimeSpan.FromSeconds(8));

				var afterValidReload = counter.Count;
				TestContext.Out.WriteLine(
					$"[F4a] valid-reload: updated={updated}, count {afterInitialRead}->{afterValidReload}");

				Assert.That(updated, Is.True, "reload to a valid value must be observed");
				Assert.That(
					afterValidReload,
					Is.GreaterThan(afterInitialRead),
					"IValidateOptions must re-run on a valid reload");

				File.WriteAllText(file, "{ \"Value\": 5 }");

				OptionsValidationException? failure = null;
				var stopwatch = Stopwatch.StartNew();
				while (stopwatch.Elapsed < TimeSpan.FromSeconds(8))
				{
					try
					{
						_ = monitor.CurrentValue.Value;
					}
					catch (OptionsValidationException ex)
					{
						failure = ex;
						break;
					}

					Thread.Sleep(100);
				}

				var afterInvalidReload = counter.Count;
				TestContext.Out.WriteLine(
					$"[F4a] invalid-reload: failure={(failure is null ? "none" : failure.GetType().Name)}, " +
					$"count {afterValidReload}->{afterInvalidReload}");

				Assert.That(failure, Is.Not.Null, "an invalid reload must surface OptionsValidationException");
				Assert.That(failure!.Failures, Has.Some.Contains("Value"));
				Assert.That(
					afterInvalidReload,
					Is.GreaterThan(afterValidReload),
					"IValidateOptions must re-run on an invalid reload");
			}
			finally
			{
				try
				{
					Directory.Delete(dir, recursive: true);
				}
				catch (IOException)
				{
					//
				}
				catch (UnauthorizedAccessException)
				{
					//
				}
			}
		}

		private static bool PollUntil(Func<bool> condition, TimeSpan timeout)
		{
			var stopwatch = Stopwatch.StartNew();
			while (stopwatch.Elapsed < timeout)
			{
				if (condition())
				{
					return true;
				}

				Thread.Sleep(100);
			}

			return condition();
		}
	}
}
