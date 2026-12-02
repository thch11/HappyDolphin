using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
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
        public List<Menu> bestilling;
        public Bord(int nummer, List<Menu> menuListe)
        {
            bestilling = new List<Menu>();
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


        //Thomas
        //Vi opretter stackpanel objekter som vi fylder ud med to tekster, det er vertikalt
        //Så de lægger lige over hinanden som et navn og en beskrivelse
        //Det sender så en liste af stackpanels tilbage til vores GUI, som sætter det ind i vores MenuListBox. 
        public List<StackPanel> FyldMenuGUI()
        {
            List<StackPanel> stackPanelliste = new List<StackPanel>();
            for (int i = 0; i < menukort.Count; i++)
            {
                StackPanel panel = new StackPanel();
                panel.Orientation = Orientation.Vertical;
                panel.Margin = new Thickness(5);
                panel.Tag = menukort[i];

                TextBlock tekst = new TextBlock();
                tekst.Text = menukort[i].navn + " - " + menukort[i].pris + ",-";
                tekst.VerticalAlignment = VerticalAlignment.Center;
                tekst.FontSize = 14;

                TextBlock beskrivelse = new TextBlock();
                beskrivelse.Text = menukort[i].beskrivelse;
                beskrivelse.VerticalAlignment = VerticalAlignment.Center;
                beskrivelse.FontSize = 10;

                panel.Children.Add(tekst);
                panel.Children.Add(beskrivelse);

                stackPanelliste.Add(panel);
            }
            return stackPanelliste;
        }

        //Thomas
        //Udregner pris og sender den tilbage
        public double RegningSum()
        {
            int i = 0;
            double pris = 0;
            while(i < bestilling.Count)
            {
                pris = pris + bestilling[i].pris;
                i++;
            }
            return Math.Round(pris,2);
        }
    }


}
