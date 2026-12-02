using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace HappyDolphin
{
    public class Bord
    {
        //Variabler for vores bord.
        public int bordNummer { get; private set; }
        public string bordStatus { get; private set; }
        public double regning { get; private set; }
        //Constructoren
        public List<Menu> menukort;
        public Bord(int nummer, List<Menu> menuListe)
        {
            menukort = menuListe;
            bordStatus = "Ledig";
            bordNummer = nummer;
        }
        //Metode til at ændre status for et bord
        public void ÆndreStatus(string status)
        {
            bordStatus = status;
        }
        //Metode til at nulstille vores bord
        public void NulstilBord()
        {
            bordStatus = "Ledig";
            regning = 0;
        }

        //Metode til at udskrive andet end blot "HappyDolphin.Bord"
        public override string ToString()
        {
            return "Bord " + bordNummer + " - " + bordStatus;
        }
    }


}
