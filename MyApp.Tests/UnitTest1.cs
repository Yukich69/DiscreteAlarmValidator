using Xunit;
using FluentValidation.TestHelper;

public class DiscreteAlarmConfigValidatorTests
{
    private readonly DiscreteAlarmConfigValidator _validator = new();

    [Fact]
    public void ValidConfig_ShouldPass()
    {
        var config = new DiscreteAlarmConfig
        {
            Name = "DoorOpenAlarm",
            SourceNode = "ns=2;s=Inputs.DoorContact",
            Message = "Відкрито",
            Severity = 500,
            RequiresAck = true,
            NormalStateValue = false,
            AlarmStateValue = true
        };

        var result = _validator.TestValidate(config);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyName_ShouldFail()
    {
        var config = new DiscreteAlarmConfig
        {
            Name = "",
            SourceNode = "ns=2;s=Inputs.DoorContact",
            Severity = 200,
            NormalStateValue = false,
            AlarmStateValue = true
        };

        var result = _validator.TestValidate(config);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void SeverityOutOfRange_ShouldFail()
    {
        var config = new DiscreteAlarmConfig
        {
            Name = "Test",
            SourceNode = "Node1",
            Severity = 2000, // > 1000
            NormalStateValue = false,
            AlarmStateValue = true
        };

        var result = _validator.TestValidate(config);

        result.ShouldHaveValidationErrorFor(x => x.Severity);
    }

    [Fact]
    public void SameNormalAndAlarmValues_ShouldFail()
    {
        var config = new DiscreteAlarmConfig
        {
            Name = "Test",
            SourceNode = "Node1",
            Severity = 300,
            NormalStateValue = true,
            AlarmStateValue = true //однакові
        };

        var result = _validator.TestValidate(config);

        result.ShouldHaveValidationErrorFor(x => x.NormalStateValue);
    }

    [Fact]
    public void RequiresAckButMessageEmpty_ShouldFail()
    {
        var config = new DiscreteAlarmConfig
        {
            Name = "Test",
            SourceNode = "Node1",
            Severity = 400,
            RequiresAck = true,
            NormalStateValue = false,
            AlarmStateValue = true,
            Message = "" //повинно бути
        };

        var result = _validator.TestValidate(config);

        result.ShouldHaveValidationErrorFor(x => x.Message);
    }
}