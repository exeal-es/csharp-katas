namespace Exeal.HexaShort.Ports.Output;

public interface IClickTracker
{
    Task RegisterAsync(string slug, string fingerprint);
}
