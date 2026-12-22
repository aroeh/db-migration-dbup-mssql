namespace DbUp.Migration.MSSQL.Options;

public record SqlOptions
{
    public const string ConfigKey = "SqlOptions";

    public string? ConnectionString { get; set; }
}
