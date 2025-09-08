using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    internal class bco
    {
        public string c0 {get;set;}
        public string f1 { get; set; }
        public string p2 { get; set; }
        public string  e3 { get; set; }
        public bco(string l)
        {
            string[] ll = l.Split(';');
            this.c0 = ll[0]; this.f1 = ll[1]; this.p2 = ll[2];  this.e3 = ll[3]; 
        }
        public override string ToString()
        {
            return $"{c0}, {f1}, {p2}, {e3}";
        }
    }
}
