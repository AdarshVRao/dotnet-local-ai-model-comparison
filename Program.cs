using System.Diagnostics;
using Microsoft.Extensions.AI;
using OllamaSharp;

// Use the model name typed after "dotnet run --", or Qwen3 if there is none
var model = args.Length > 0 ? args[0] : "qwen3:8b";

// The real work: a normal C# method. The weather is fake, on purpose.
string GetWeather(string city)
{
    Console.WriteLine($"[TOOL CALLED] GetWeather, city = {city}");
    return $"{city}: 17 degrees Celsius, hailstorm";
}

// The menu we show the model
var options = new ChatOptions
{
    Tools = [AIFunctionFactory.Create(GetWeather, "GetWeather", "Gets the current weather for a city")]
};

// UseFunctionInvocation runs our C# method when the model asks for it
IChatClient ollama = new OllamaApiClient(new Uri("http://localhost:11434"), model);
IChatClient client = ollama.AsBuilder().UseFunctionInvocation().Build();

Console.Write("You: ");
var question = Console.ReadLine() ?? "";

Console.WriteLine($"\n{model} is thinking...\n");
var timer = Stopwatch.StartNew();

var response = await client.GetResponseAsync(question, options);

Console.WriteLine(response.Text);
Console.WriteLine($"\nTime: {timer.Elapsed.TotalSeconds:F1} seconds");