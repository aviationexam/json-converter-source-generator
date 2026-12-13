using Xunit;

namespace Aviationexam.GeneratedJsonConverters.SourceGenerator.Tests;

public class GeneratorAssemblyTests
{
    // The test host loads the generator with the System.Text.Json of its own framework line
    [Fact]
    public void GeneratorTypesLoadWorks()
    {
        var types = typeof(EnumJsonConverterIncrementalGenerator).Assembly.GetTypes();

        Assert.NotEmpty(types);
    }
}
