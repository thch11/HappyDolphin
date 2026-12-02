using System;
using System.Collections.Generic;
using System.Text;

namespace HappyDolphin
{
    //Simon
    public class Restaurant
    {
        //Variabler for vores restaurant.
        public List<Bord> bordListe{ get; private set;}

        //Constructoren som vi bruger til at oprette vores 15 borde.
        public Restaurant()
        {
            bordListe = new List<Bord>();
            OpretBorde();
        }
        
        //Her oprettes de 15 borde i et loop.
        void OpretBorde()
        {
            Bord nytbord = null;
            int i = 0;
            while (i < 15)
            {
                nytbord = SkabBord(i+1);
                TilføjTilListe(nytbord);
                i++;
            }
        }
        //Bruges til at oprette et bord objekt og returnere det. 
        Bord SkabBord(int nummer)
        {
            Bord bord = new Bord(nummer);
            return bord;
        }

        //Tilføjer et modtaget bord til bordlisten.
        void TilføjTilListe(Bord bord)
        {
            bordListe.Add(bord);
        }
    }

}
