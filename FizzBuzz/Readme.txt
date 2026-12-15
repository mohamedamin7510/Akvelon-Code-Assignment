# FizzBuzz

This is my C# solution to the Akvelon FizzBuzz coding assignment. It replaces every third alphanumeric word with `Fizz`, every fifth with `Buzz`, and words at both positions with `FizzBuzz`. It also returns the total number of replacements.

## Requirements

- .NET 10 SDK

## Project structure

- `FizzBuzz/` — console application and FizzBuzz implementation
- `FizzBuzz.Tests/` — NUnit unit tests
- `FizzBuzz/FizzBuzz.slnx` — solution containing both projects

## Build and test

From the repository root, restore dependencies, build the solution, and run the tests:

```powershell
dotnet restore .\FizzBuzz\FizzBuzz.slnx
dotnet build .\FizzBuzz\FizzBuzz.slnx
dotnet test .\FizzBuzz\FizzBuzz.slnx
```
## To run the project
dotnet run --project .\FizzBuzz\FizzBuzz.csproj

## Library used for testing
1. Nunit
2. NUnit3Adapter
3. Microsoft.NET.Test.Sdk
