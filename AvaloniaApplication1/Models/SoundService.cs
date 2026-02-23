using System;
using System.IO;
using System.Threading.Tasks;
using NetCoreAudio;

namespace AvaloniaApplication1.Models;

public static class SoundService
{
    private static Player? _player;
    private static string? _dotSoundPath;
    private static string? _powerPelletSoundPath;
    private static bool _initialized;

    public static void Initialize()
    {
        if (_initialized) return;
        
        try
        {
            _player = new Player();
            
            var soundDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sounds");
            Directory.CreateDirectory(soundDir);

            _dotSoundPath = Path.Combine(soundDir, "dot.wav");
            _powerPelletSoundPath = Path.Combine(soundDir, "power.wav");

            // Generar sonidos si no existen
            if (!File.Exists(_dotSoundPath))
                GenerateWav(_dotSoundPath, 600, 50);  // Tono agudo corto

            if (!File.Exists(_powerPelletSoundPath))
                GenerateWav(_powerPelletSoundPath, 300, 150); // Tono grave más largo

            _initialized = true;
        }
        catch
        {
            // Si falla la inicialización, el juego sigue sin sonido
        }
    }

    public static async void PlayDotSound()
    {
        await PlaySound(_dotSoundPath);
    }

    public static async void PlayPowerPelletSound()
    {
        await PlaySound(_powerPelletSoundPath);
    }

    private static async Task PlaySound(string? path)
    {
        if (_player == null || path == null || !File.Exists(path))
            return;

        try
        {
            await _player.Play(path);
        }
        catch
        {
            // Ignorar errores de reproducción
        }
    }

    /// <summary>
    /// Genera un archivo WAV con un tono sinusoidal simple.
    /// </summary>
    private static void GenerateWav(string filePath, int frequencyHz, int durationMs)
    {
        const int sampleRate = 44100;
        const short bitsPerSample = 16;
        const short channels = 1;

        int numSamples = sampleRate * durationMs / 1000;
        int dataSize = numSamples * channels * (bitsPerSample / 8);

        using var stream = new FileStream(filePath, FileMode.Create);
        using var writer = new BinaryWriter(stream);

        // RIFF header
        writer.Write(new[] { 'R', 'I', 'F', 'F' });
        writer.Write(36 + dataSize);
        writer.Write(new[] { 'W', 'A', 'V', 'E' });

        // fmt chunk
        writer.Write(new[] { 'f', 'm', 't', ' ' });
        writer.Write(16);                          // Chunk size
        writer.Write((short)1);                    // PCM
        writer.Write(channels);
        writer.Write(sampleRate);
        writer.Write(sampleRate * channels * (bitsPerSample / 8)); // Byte rate
        writer.Write((short)(channels * (bitsPerSample / 8)));     // Block align
        writer.Write(bitsPerSample);

        // data chunk
        writer.Write(new[] { 'd', 'a', 't', 'a' });
        writer.Write(dataSize);

        // Generar muestras con fade-out para evitar clics
        for (int i = 0; i < numSamples; i++)
        {
            double t = (double)i / sampleRate;
            double fade = 1.0 - ((double)i / numSamples); // Fade out
            double sample = Math.Sin(2.0 * Math.PI * frequencyHz * t) * 0.4 * fade;
            short value = (short)(sample * short.MaxValue);
            writer.Write(value);
        }
    }
}

