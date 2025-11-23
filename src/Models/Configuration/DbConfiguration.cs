namespace SharpAdmin.Models.Configuration;

public class DbConfiguration
{
    public int SchemaVersion { get; init; } = 0;
    public string Host { get; init; } = "";
    public int Port { get; init; } = 3306;
    public string Name { get; init; } = "";
    public string Username { get; init; } = "";
    public string Password { get; init; } = "";
}
