using System;
using System.Collections.Generic;
using System.Text;

namespace HappyDolphin
{
    public class Menu
    {
        public bool fisk;
        public bool vegetarisk;
        public bool drikkevarer;
        public string navn;
        public string beskrivelse;
        public double pris;

        public Menu()
        {

        }

        public override string ToString()
        {
            return beskrivelse;
        }
    }
}
