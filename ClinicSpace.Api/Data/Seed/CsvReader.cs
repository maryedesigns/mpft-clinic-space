using System.Text;

namespace ClinicSpace.Api.Data.Seed;

/// <summary>
/// Minimal CSV reader for the seed files: handles a header row, quoted fields,
/// escaped quotes ("") and blank lines. Rows are returned as header → value dictionaries.
/// </summary>
public static class CsvReader
{
    public static IReadOnlyList<IReadOnlyDictionary<string, string>> Read(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Seed file not found: {path}", path);

        var lines = File.ReadAllLines(path, Encoding.UTF8)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();

        if (lines.Count == 0)
            return [];

        var headers = ParseLine(lines[0]);
        var rows = new List<IReadOnlyDictionary<string, string>>();

        for (var i = 1; i < lines.Count; i++)
        {
            var values = ParseLine(lines[i]);
            if (values.Count != headers.Count)
                throw new InvalidDataException(
                    $"{Path.GetFileName(path)} line {i + 1}: expected {headers.Count} values but found {values.Count}.");

            var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (var c = 0; c < headers.Count; c++)
                row[headers[c]] = values[c].Trim();

            rows.Add(row);
        }

        return rows;
    }

    private static List<string> ParseLine(string line)
    {
        var values = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < line.Length; i++)
        {
            var ch = line[i];

            if (inQuotes)
            {
                if (ch == '"' && i + 1 < line.Length && line[i + 1] == '"') { current.Append('"'); i++; }
                else if (ch == '"') inQuotes = false;
                else current.Append(ch);
            }
            else if (ch == '"') inQuotes = true;
            else if (ch == ',') { values.Add(current.ToString()); current.Clear(); }
            else current.Append(ch);
        }

        values.Add(current.ToString());
        return values;
    }
}
