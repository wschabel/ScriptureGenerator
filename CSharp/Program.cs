using ScriptureGenerator.Repositories;
using ScriptureGenerator.Services;
using SherpaOnnx;
using System.Diagnostics;
using System.IO;

namespace ScriptureGenerator
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>


        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            ScriptureRepository repository = new();
            ScriptureService scservice = new(repository);
            SpeechService spservice = new();
            Application.Run(new Form1(repository, scservice, spservice));
        }
    }
}