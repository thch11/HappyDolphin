using System;
using System.Collections.Generic;
using System.Text;

namespace HappyDolphin
{
    public class Bord
    {
        public int bordNummer { get; private set; }
        public string bordStatus { get; private set; }
        //Constructoren
        public Bord(int nummer)
        {
            bordStatus = "Ledig";
            bordNummer = nummer;
        }
        public void ÆndreStatus(string status)
        {
            bordStatus = status;
        }

        public override string ToString()
        {
            return "Bord " + bordNummer + " - " + bordStatus;
        }
    }


}
