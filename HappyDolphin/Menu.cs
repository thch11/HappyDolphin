using System;
using System.Collections.Generic;
using System.Text;

namespace HappyDolphin
{
    public class Menu
    {
        public static List<Menu> menuListe { get; private set; } = new List<Menu>();
        public bool fisk;
        public bool vegetarisk;
        public bool drikkevarer;
        public string navn;
        public string beskrivelse;
        public double pris;

        public Menu()
        {

        }
    }
}
