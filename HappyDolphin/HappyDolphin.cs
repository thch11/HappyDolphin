using System;
using System.Collections.Generic;
using System.Text;

namespace HappyDolphin
{
    public class Restaurant
    {
        public List<Bord> bordListe{ get; private set;}

        public Restaurant()
        {
            bordListe = new List<Bord>();
            OpretBorde();
        }
        
        void OpretBorde()
        {
            Bord nytbord = null;
            int i = 0;
            while (i < 15)
            {
                nytbord = SkabBord();
                TilføjTilListe(nytbord);
                i++;
            }
        }
        Bord SkabBord()
        {
            Bord bord = new Bord();
            return bord;
        }
        void TilføjTilListe(Bord bord)
        {
            bordListe.Add(bord);
        }
    }

}
