using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace AvaloniaApplication1.Models;

public static class ScoreService
{
    private static readonly string ScoreFilePath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "scores.json");

    public static List<ScoreEntry> LoadScores()
    {
        try
        {
            if (!File.Exists(ScoreFilePath))
                return new List<ScoreEntry>();

            var json = File.ReadAllText(ScoreFilePath);
            var scores = JsonSerializer.Deserialize<List<ScoreEntry>>(json);
            return scores ?? new List<ScoreEntry>();
        }
        catch
        {
            return new List<ScoreEntry>();
        }
    }

    public static void SaveScore(int score)
    {
        var scores = LoadScores();
        scores.Add(new ScoreEntry
        {
            Score = score,
            Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
        });

        // Mantener solo los top 10
        scores = scores.OrderByDescending(s => s.Score).Take(10).ToList();

        try
        {
            var json = JsonSerializer.Serialize(scores, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(ScoreFilePath, json);
        }
        catch
        {
            // Ignorar errores de escritura
        }
    }
}

