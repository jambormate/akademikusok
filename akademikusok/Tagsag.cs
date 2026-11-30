using System;
using System.Collections.Generic;
using System.Text;

namespace akademikusok
{
    internal class Tagsag
    {
        int id;
        Tag tag;
        string tipus;
        int ev;

        public Tagsag(int id, Tag tag, string tipus, int ev)
        {
            this.id = id;
            this.tag = tag;
            this.tipus = tipus;
            this.ev = ev;
        }

        public int Id { get => id; }
        internal Tag Tag { get => tag; set => tag = value; }
        public string Tipus { get => tipus; set => tipus = value; }
        public int Ev { get => ev; set => ev = value; }

        public override string ToString()
        {
            return $"{tag.Nev}, {tipus}, {ev}";
        }
    }
}
