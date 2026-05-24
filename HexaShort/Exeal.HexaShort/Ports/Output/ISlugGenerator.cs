namespace Exeal.HexaShort.Ports.Output;

public interface ISlugGenerator
{
    Task<string> GenerateAsync();
}
