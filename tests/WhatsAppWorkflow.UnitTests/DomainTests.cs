using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.UnitTests;

public sealed class DomainTests
{
    [Fact]
    public void PhoneNumber_Should_Normalize_Input()
    {
        var phoneNumber = new PhoneNumber("+55 (11) 99888-7777");

        Assert.Equal("5511998887777", phoneNumber.Value);
    }

    [Fact]
    public void FlowExecution_Should_Complete_On_Last_Step()
    {
        var execution = new FlowExecution(
            Guid.NewGuid(),
            TenantId.New(),
            FlowId.New(),
            Guid.NewGuid(),
            SubmissionId.New(),
            new PhoneNumber("5511999999999"));

        execution.Advance("registration", "Rebecca", 1);

        Assert.Equal(FlowExecutionStatus.Completed, execution.Status);
    }
}
