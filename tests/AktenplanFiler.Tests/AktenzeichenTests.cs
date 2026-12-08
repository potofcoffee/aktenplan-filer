using AktenplanFiler.Core;
using Xunit;

namespace AktenplanFiler.Tests;

public sealed class AktenzeichenTests
{
    [Fact]
    public void Wert_wird_unveraendert_gespeichert()
    {
        var aktenzeichen = new Aktenzeichen("42.4-987");
        Assert.Equal("42.4-987", aktenzeichen.Wert);
    }
}
