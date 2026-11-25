using System.Text.Json;

Console.WriteLine(JsonSerializer.Serialize(new WithField { Name = "Ana" }));
Console.WriteLine(JsonSerializer.Serialize(new WithProperty { Name = "Ana" }));

class WithField
{
    public string Name = "";
}

class WithProperty
{
    public string Name { get; set; } = "";
}
