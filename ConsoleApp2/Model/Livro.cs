using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Model
{
    public class Livro
    {
        public int id { get; set; }
        public string capa { get; set; }
        public string desc { get; set; }
        public string name { get; set; }
        public string autor { get; set; }
        public int paginas { get; set; }

        public List<Capitulo> capitulos { get; set; }

    }
}
