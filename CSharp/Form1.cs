using ScriptureGenerator.Models;
using ScriptureGenerator.Repositories;
using ScriptureGenerator.Services;
using System.Runtime.InteropServices;

namespace ScriptureGenerator
{
    public partial class Form1 : Form
    {
        internal ScriptureService _service;
        internal SpeechService _speechService;

        internal Scripture? _currentScripture;

        internal Form1(ScriptureRepository repository, ScriptureService scservice, SpeechService spservice)
        {
            _service = scservice;
            _speechService = spservice;
            InitializeComponent();

            foreach (string type in repository.GetTypes())
            {
                string name = type.Replace("_scriptures", "");
                name = char.ToUpper(name[0]) + name.Substring(1);
                TypeCombo.Items.Add(name);
            }
            TypeCombo.SelectedIndex = 0;
        }

        private void SelectButton_Click(object sender, EventArgs e)
        {
            if (TypeCombo.SelectedItem is string selected)
            {
                string type = selected.ToLowerInvariant() + "_scriptures";

                Scripture? scripture = _service.GetRandomScripture(type);

                if (scripture != null)
                {
                    _currentScripture = scripture;
                    VerseLabel.Text = "Verse: " + scripture.Verse;
                    ScriptureLabel.Text = "Scripture: " + scripture.Scrip;
                    MeaningLabel.Text = "Meaning: " + scripture.Meaning;
                }
            }
            UpdateLabelPositions();
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd,
            int attribute,
            ref int value,
            int size
            );

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
                return;

            SetWindowColor(35, Color.FromArgb(30, 21, 17));
            SetWindowColor(36, Color.FromArgb(235, 224, 130));
            SetWindowColor(34, Color.FromArgb(192, 155, 35));
        }

        private void SetWindowColor(int attribute, Color color)
        {
            int value = ColorTranslator.ToWin32(color);

            int result = DwmSetWindowAttribute(
                Handle, attribute, ref value, sizeof(int));

            if (result < 0)
            {
                System.Diagnostics.Debug.WriteLine(
                $"Failed to set window attribute {attribute}: {result:X8}");
            }
        }

        private void UpdateLabelPositions()
        {
            VerseLabel.Left = (ClientSize.Width - VerseLabel.Width) / 2;

            VerseLabel.Top = (Math.Max(ScriptureLabel.Bottom, MeaningLabel.Bottom) + 20);

            ScriptureLabel.Left = ((ClientSize.Width / 2) - 40) - ScriptureLabel.Width;

            MeaningLabel.Left = (ClientSize.Width / 2) + 40;

            VerseButton.Top = VerseLabel.Top;

            VerseButton.Left = (VerseLabel.Left + VerseLabel.Width) + 20;

            ScriptureButton.Top = ScriptureLabel.Top;

            ScriptureButton.Left = (ScriptureLabel.Left + ScriptureLabel.Width) + 20;

            MeaningButton.Top = MeaningLabel.Top;

            MeaningButton.Left = (MeaningLabel.Left + MeaningLabel.Width) + 20;
        }

        async private void ScriptureButton_Click(object sender, EventArgs e)
        {
            if (_currentScripture != null)
            {
                string text = _currentScripture.Scrip;

                if (!string.IsNullOrWhiteSpace(text))
                {
                    await _speechService.SpeakTextAsync(text, voiceId: 6);
                }
            }
        }

        async private void MeaningButton_Click(object sender, EventArgs e)
        {
            if (_currentScripture != null)
            {
                string text = _currentScripture.Meaning;

                if (!string.IsNullOrWhiteSpace(text))
                {
                    await _speechService.SpeakTextAsync(text, voiceId: 7);
                }
            }
        }

        async private void VerseButton_Click(object sender, EventArgs e)
        {
            if (_currentScripture != null)
            {
                string text = _currentScripture.Verse;

                if (!string.IsNullOrWhiteSpace(text))
                {
                    await _speechService.SpeakTextAsync(text, 0.75f, 5);
                }
            }
        }
    }
}
