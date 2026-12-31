using System;
using System.Collections.Generic;
using System.Text;

namespace ScriptureGenerator.Models
{
    internal class Scripture
    {
        internal string Verse { get; }
        internal string Scrip { get; }
        internal string Meaning { get; }

        public Scripture(string verse, string scrip, string meaning)
        {
            Verse = verse;
            Scrip = scrip;
            Meaning = meaning;
        }

    }
}
