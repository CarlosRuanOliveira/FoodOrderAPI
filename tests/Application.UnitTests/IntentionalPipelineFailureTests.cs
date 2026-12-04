using Xunit;

namespace Application.UnitTests;

public class IntentionalPipelineFailureTests
{
    [Fact]
    public void ControlledFailure_PreventsIndexPublication()
    {
        Assert.True(false, "Falha controlada para validar a proteção da publicação do índice.");
    }
}
