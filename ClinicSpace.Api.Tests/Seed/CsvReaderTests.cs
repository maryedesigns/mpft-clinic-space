using ClinicSpace.Api.Data.Seed;

namespace ClinicSpace.Api.Tests.Seed;

public class CsvReaderTests : IDisposable
{
    private readonly string _path = Path.GetTempFileName();

    [Fact]
    public void Reads_quoted_values_containing_commas_and_quotes()
    {
        File.WriteAllLines(_path,
        [
            "Region,Site,Building",
            "\"North, East\",\"The \"\"Hub\"\"\",  Oak House  ",
            ""
        ]);

        var rows = CsvReader.Read(_path);

        var row = Assert.Single(rows);
        Assert.Equal("North, East", row["Region"]);
        Assert.Equal("The \"Hub\"", row["Site"]);
        Assert.Equal("Oak House", row["building"]);   // trimmed; header lookup is case-insensitive
    }

    [Fact]
    public void Rejects_a_row_with_the_wrong_number_of_values()
    {
        File.WriteAllLines(_path, ["Region,Site,Building", "Only,Two"]);

        var ex = Assert.Throws<InvalidDataException>(() => CsvReader.Read(_path));
        Assert.Contains("line 2", ex.Message);
    }

    public void Dispose() => File.Delete(_path);
}
