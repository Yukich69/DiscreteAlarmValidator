using System;
using FluentValidation;
using FluentValidation.Results;

public class DiscreteAlarmConfig
{
    public string Name { get; set; } = "";
    public string SourceNode { get; set; } = "";
    public string Message { get; set; } = "";
    public int Severity { get; set; }
    public bool RequiresAck { get; set; }
    public bool NormalStateValue { get; set; }
    public bool AlarmStateValue { get; set; }

    public override string ToString()
    {
        return $"{Name} [{SourceNode}] -> Normal={NormalStateValue}, Alarm={AlarmStateValue}, Severity={Severity}, Ack={RequiresAck}";
    }
}

public class DiscreteAlarmConfigValidator : AbstractValidator<DiscreteAlarmConfig>
{
    public DiscreteAlarmConfigValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Поле 'Name' не може бути порожнім");

        RuleFor(x => x.SourceNode)
            .NotEmpty().WithMessage("SourceNode обов’язкове");

        RuleFor(x => x.Severity)
            .InclusiveBetween(1, 1000)
            .WithMessage("Severity має бути від 1 до 1000");

        RuleFor(x => x)
            .Must(x => x.NormalStateValue != x.AlarmStateValue)
            .WithMessage("NormalStateValue та AlarmStateValue повинні відрізнятися");

        RuleFor(x => x.Message)
            .NotEmpty()
            .When(x => x.RequiresAck)
            .WithMessage("Для тривог з підтвердженням потрібно вказати повідомлення");
    }
}

class Program
{
    static void Main()
    {
        var config = new DiscreteAlarmConfig
        {
            Name = "DoorOpenAlarm",
            SourceNode = "ns=2;s=Inputs.DoorContact",
            Message = "Відкрито",
            Severity = 700,
            RequiresAck = true,
            NormalStateValue = false,
            AlarmStateValue = true
        };

        var validator = new DiscreteAlarmConfigValidator();
        ValidationResult result = validator.Validate(config);

        if (result.IsValid)
        {
            Console.WriteLine("Конфігурація валідна");
            Console.WriteLine(config);
        }
        else
        {
            Console.WriteLine("Помилки:");
            foreach (var error in result.Errors)
            {
                Console.WriteLine($" - {error.ErrorMessage}");
            }
        }
    }
}