using System;
using System.Collections.Generic;

namespace SesuEdge
{
    // Ces objets traversent la frontière de l'AppDomain. Aucune référence aux
    // bibliothèques Schneider n'est transmise à l'interface WinForms.
    [Serializable]
    public sealed class Entry
    {
        public string Id;
        public string Title;
        public string Product;
        public string Version;
        public string Url;
        public string Kind;
        public string Reason;
        public long Size;
    }

    [Serializable]
    public sealed class Scan
    {
        public List<Entry> Entries = new List<Entry>();
        public List<string> Notes = new List<string>();
        public int Active;
        public int Products;
        public int Errors;
        public int Found;
        public string Stamp;
    }
}
