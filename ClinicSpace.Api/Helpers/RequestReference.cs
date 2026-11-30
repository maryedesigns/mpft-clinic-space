namespace ClinicSpace.Api.Helpers;

public static class RequestReference
{
    /// <summary>Human-friendly reference shown to users, e.g. request 42 → "CSR-000042".</summary>
    public static string For(int id) => $"CSR-{id:D6}";
}
