using SherpaOnnx;
using System;
using System.Collections.Generic;
using SherpaOnnx;
using System.Media;

namespace ScriptureGenerator.Services
{
    internal class SpeechService : IDisposable
    {
        private readonly OfflineTts _tts;
        private readonly object _speechLock = new();
        private bool _disposed;

        internal SpeechService()
        {
            string modelPath = Path.Combine(
                AppContext.BaseDirectory,
                "Assets",
                "TTS",
                "kitten-nano-en-v0_8-int8"
            );

            var config = new OfflineTtsConfig();

            config.Model.Kitten.Model =
                Path.Combine(modelPath, "model.int8.onnx");

            config.Model.Kitten.Voices =
                Path.Combine(modelPath, "voices.bin");

            config.Model.Kitten.Tokens =
                Path.Combine(modelPath, "tokens.txt");

            config.Model.Kitten.DataDir =
                Path.Combine(modelPath, "espeak-ng-data");

            config.Model.Provider = "cpu";
            config.Model.NumThreads = 2;

            _tts = new OfflineTts(config);
        }

        private void SpeakText(
            string text,
            float speed = 1.0f,
            int voiceId = 0)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;

            var audio = _tts.Generate(text, speed, voiceId);

            string outputPath = Path.Combine(
                Path.GetTempPath(), "scripture-tts.wav");

            try
            {
                if (audio.SaveToWaveFile(outputPath))
                {
                    using var player = new SoundPlayer(outputPath);
                    player.PlaySync();
                }
            }
            finally
            {
                audio.Dispose();
                File.Delete(outputPath);
            }
        }

        internal Task SpeakTextAsync(
            string text,
            float speed = 1.0f,
            int voiceId = 0)
        {
            return Task.Run(() =>
            {
                if (!Monitor.TryEnter(_speechLock))
                    return;

                try
                {
                    if (!_disposed)
                    {
                        SpeakText(text, speed, voiceId);
                    }
                }
                finally
                {
                    Monitor.Exit(_speechLock);
                }
            });
        }

        public void Dispose()
        {
            lock (_speechLock)
            {
                if (_disposed)
                    return;

                _tts.Dispose();
                _disposed = true;
            }
        }
    }
}