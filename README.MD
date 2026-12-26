# Qwen3 vs Gemma 4: tool calling from C#

A small .NET console app that tests whether a local AI model can use a C# method as a tool. Everything runs on your own machine with Ollama, so there is no cloud service and no API key.

## What is tool calling?

An AI model can't check the weather by itself. With tool calling, you tell it which C# methods it can ask for. The model asks, your code runs the method, and the model uses the result in its answer.

In this app, the method is `GetWeather(city)`. It always returns "17 degrees Celsius, hailstorm". The weather is fake on purpose: if the model says something else, it guessed.

## Results

Times are from the second run on a Mac with an M6 chip and 32 GB RAM.

| Question | Tool calls (both models) | Qwen3 8B | Gemma 4 |
|---|---|---|---|
| What is the weather in Bangalore? | 1 | 8.3 s | 2.6 s |
| Compare the weather in Bangalore and Mumbai. | 2 | 15.3 s | 3.7 s |
| What is dependency injection? | 0 | 20.6 s | 18.9 s |

Both models used the tool correctly every time. Gemma 4 was faster on the weather questions. This is a small test with two runs per question, so try it on your own machine too.

See [result.md](result.md) for all the runs and answers.

## What you need

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- [Ollama](https://ollama.com/download)
- About 15 GB of free disk space for both models

## Run it

```bash
ollama pull qwen3:8b
ollama pull gemma4
git clone https://github.com/AdarshVRao/dotnet-local-ai-model-comparison.git
cd dotnet-local-ai-model-comparison
```

Test Qwen3:

```bash
dotnet run -- qwen3:8b
```

Test Gemma 4:

```bash
dotnet run -- gemma4
```

Type a question when you see `You:`. A `[TOOL CALLED]` line appears each time the model asks for the tool.

## Related

New to local models? Start with [dotnet-local-ai-ollama](https://github.com/AdarshVRao/dotnet-local-ai-ollama), the basic version without tools.