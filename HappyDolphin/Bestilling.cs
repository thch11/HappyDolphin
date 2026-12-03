using System;
using System.Collections.Generic;
using System.Text;

namespace HappyDolphin
{
    public class Bestilling
    {
        public Bord bord { get; private set; }

        public List<Menu> bestilling { get; private set; }

        public Bestilling(List<Menu> b, Bord bordet)
        {
            bord = bordet;
            bestilling = new List<Menu>(b);
        }
    }
}
