## 0.1.0

- Initial commit: add the library wrapping `IValidateOptions<TOptions>` and `ValidateOnStart` around ExpressValidator.
- Create LICENSE.
- Add `PackageProjectUrl` and `RepositoryUrl` to the package metadata.
- Fix `Samples`.
- Edit README.
- Edit NuGet.md.


## 0.2.0

- Package 0.2.0-preview.
- Edit `Key Features` README Chapter.
- Extract failure factory into `static` `Func` field.
- Use `ArgumentNullException.ThrowIfNull` in `ExpressOptionsValidator<TOptions>.Validate` method.
- Edit `Quick Start` README Chapter.
- Edit 'NuGet.md'.
- Fix incorrect version number in `ExpressValidator.Extensions.ValidationOnStart.csproj`.


## 0.3.0

- BREAKING CHANGE: Make `ExpressOptionsValidator<TOptions>` internal and sealed.
- Pre-allocate error list capacity with `result.Errors.Count` to avoid resizing in `ExpressOptionsValidator<TOptions>`.
- Simplify `ValidateOptionsResult.Fail` failure factory by removing one parameter from the factory function.
- Update to ExpressValidator 0.15.0.
- Update Microsoft nuget packages.
- Update libraries used in tests.
- Package 0.3.0.
- Add CHANGELOG.md.


## 0.4.0

- Add overloads for `AddOptionsWithExpressValidation` method. Support 6 additional binding scenarios:
  - Bind with `IConfiguration`
  - Bind with custom `BinderOptions`
  - Manual configuration (no binding)
  - Post-configuration support
- Add exception handling in `ExpressOptionsValidator.Validate` and test for `WithAsyncValidation` in `ExpressOptionsValidator.Create`.  
- Remove unnecessary usage in ExpressOptionsValidator.cs.
- Update to ExpressValidator 0.20.0.
- Add AdvancedSamples sample project.
- Update Microsoft NuGet packages used.
- Update Microsoft NuGet packages used by tests.
- Target net9.0 in ExpressValidator.Extensions.ValidationOnStart.Tests and update NUnit packages.
- Update coverlet.collector package for ExpressValidator.Extensions.ValidationOnStart.Tests.
