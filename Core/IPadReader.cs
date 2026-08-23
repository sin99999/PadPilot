namespace PadPilot.Core;

public interface IPadReader
{
    bool TryRead(out PadSnapshot snapshot);
}
