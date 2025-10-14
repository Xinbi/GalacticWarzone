namespace GalacticWarzone.Server.Commands;

public sealed record CommandResult(bool Success, int ExitCode = 0, string? Message = null)
{
    public static CommandResult Ok(string? msg = null) => new(true, 0, msg);
    public static CommandResult Fail(string? msg = null, int code = 1) => new(false, code, msg);
}
