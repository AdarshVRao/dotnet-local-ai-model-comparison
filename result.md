# Qwen3 vs Gemma 4: tool-calling results

## Setup

- **Machine:** Mac with an M6 chip and 32 GB RAM
- **Models:** `qwen3:8b` and `gemma4`, running in Ollama 0.40.26
- **Tool:** `GetWeather(city)`, which always returns "17 degrees Celsius, hailstorm"
- **Runs:** 2 per question for each model

The weather is fake on purpose. If a model says "17 degrees and hailstorm", it used the tool and did not guess.

## Summary

- Both models used the tool correctly in every run.
- Gemma 4 was about 3 to 4 times faster on the weather questions (run 2).
- On the general question, the times were closer, but Gemma 4 gave a much longer answer.

**My view:** Qwen3 gives short answers. Gemma 4 explains like a teacher.

## Times

Run 1 can include the time to load the model, so run 2 is the fairer number.

| Question | Tool calls expected | Tool calls made | Qwen3 run 1 | Qwen3 run 2 | Gemma 4 run 1 | Gemma 4 run 2 |
|---|---|---|---|---|---|---|
| What is the weather in Bangalore? | 1 | 1 | 12.6 s | 8.3 s | 5.9 s | 2.6 s |
| Compare the weather in Bangalore and Mumbai. | 2 | 2 | 16.4 s | 15.3 s | 6.5 s | 3.7 s |
| What is dependency injection? | 0 | 0 | 25.2 s | 20.6 s | 20.8 s | 18.9 s |

## Answers

### 1. What is the weather in Bangalore?

**Qwen3, run 1**
> The current weather in Bangalore is 17 degrees Celsius with hailstorm. It's a chilly day with icy conditions—make sure to stay safe! 🌨️

The tool did not mention "icy conditions". Qwen3 added that itself.

**Qwen3, run 2**
> The current weather in Bangalore is 17 degrees Celsius with hailstorm conditions.

**Gemma 4, runs 1 and 2 (same answer)**
> The weather in Bangalore is 17 degrees Celsius with a hailstorm.

### 2. Compare the weather in Bangalore and Mumbai.

Both models called the tool twice in each run, once for each city.

**Qwen3, run 1**
> The current weather in both Bangalore and Mumbai is 17 degrees Celsius with hailstorm conditions. The temperature and weather status are identical for both cities.

**Qwen3, run 2**
> The current weather in Bangalore and Mumbai is as follows:
> **Bangalore**: 17°C, hailstorm  
> **Mumbai**: 17°C, hailstorm  

Both cities have the same temperature and weather conditions.

**Gemma 4, run 1**
> The weather in both Bangalore and Mumbai is the same: 17 degrees Celsius with a hailstorm.

**Gemma 4, run 2**
> The weather in Bangalore is 17 degrees Celsius with a hailstorm, and the weather in Mumbai is also 17 degrees Celsius with a hailstorm. They are currently experiencing the same weather conditions.

### 3. What is dependency injection?

Neither model called the tool, which is correct.

- **Qwen3:** a shorter answer with the definition and key concepts.
- **Gemma 4:** a long answer with the problem it solves, a C# car example, benefits, and a summary table.

## Limits

This is a small test: one tool, three questions, and two runs each. It shows how the models behaved on my Mac, not which one is better overall.