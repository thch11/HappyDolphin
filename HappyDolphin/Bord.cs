using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace HappyDolphin
{
    public class Bord
    {
        //Variabler for vores bord.
        public int bordNummer { get; private set; }
        public string bordStatus { get; private set; }
        public double regning { get; private set; }
        public int xkord {  get; private set; }
        public int ykord {  get; private set; }
        public List<Menu> menukort;
        public List<Menu> bestilling;
        //Constructoren
        public Bord(int nummer, int xk, int yk, List<Menu> menuListe)
        {
            bestilling = new List<Menu>();
            menukort = menuListe;
            bordStatus = "Ledig";
            bordNummer = nummer;
            xkord = xk;
            ykord = yk;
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

        //Tæller vores regning op og afrunder til 2 decimaler.
        public void OptælRegning()
        {
            regning = Math.Round(regning + RegningSum(),2);
        }

        //Thomas
        //Kalder vores funktion OpretStackPanel som returnerer en liste med stackpanels.
        //Det sender så en liste af stackpanels videre til vores GUI, som sætter det ind i vores MenuListBox. 
        public List<StackPanel> FyldMenuGUI()
        {
            List<StackPanel> stackPanelliste = new List<StackPanel>();
            for (int i = 0; i < menukort.Count; i++)
            {
                stackPanelliste.Add(OpretStackPanel(menukort[i]));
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

        //Simon
        //returnerer en liste med stackpanels, men kun de ting der ikke har fisk
        public List<StackPanel> MenuUdenFisk()
        {
            List<StackPanel> menuudenfisk = new List<StackPanel>();
            int i = 0;
            while (i < menukort.Count)
            {
                if (menukort[i].fisk == false)
                {
                    menuudenfisk.Add(OpretStackPanel(menukort[i]));
                }
                i++;
            }
            return menuudenfisk;
        }
        //Simon
        //returnerer en liste med stackpanels, men kun de ting der er vegetariske
        public List<StackPanel> MenuVegetarisk()
        {
            List<StackPanel> menuvegetarisk = new List<StackPanel>();
            int i = 0;
            while (i < menukort.Count)
            {
                if (menukort[i].vegetarisk == true)
                {
                    menuvegetarisk.Add(OpretStackPanel(menukort[i]));
                }
                i++;
            }
            return menuvegetarisk;
        }

        //Simon
        //returnerer en liste med stackpanels, men kun de ting der er drikkevarer
        public List<StackPanel> MenuDrikkevarer()
        {
            List<StackPanel> menudrikke = new List<StackPanel>();
            int i = 0;
            while (i < menukort.Count)
            {
                if (menukort[i].drikkevarer == true)
                {
                    menudrikke.Add(OpretStackPanel(menukort[i]));
                }
                i++;
            }
            return menudrikke;
        }

        //Thomas
        //Opretter et stackpanel med tekst og billeder og returnerer det, så det kan blive tilføjet til listen :)
        public StackPanel OpretStackPanel(Menu menu)
        {
            //Moderstackpanelet oprettes her. Det sættes til at være horisontalt
            StackPanel panel = new StackPanel();
            panel.Orientation = Orientation.Horizontal;
            panel.Margin = new Thickness(5);
            //Vores menu objekt kobles på stackpanelet med .Tag
            panel.Tag = menu;

            //Vi opretter endnu et stackpanel til at være inde i det ovenstående stackpanel. 
            //Dette stackpanel er vertikalt, så vi kan have vores navn på retten øverst, og derefter beskrivelsen lige nedenunder.

            StackPanel textPanel = new StackPanel();
            textPanel.Orientation = Orientation.Vertical;
            textPanel.VerticalAlignment = VerticalAlignment.Center;


            TextBlock tekst = new TextBlock();
            //Hvis prisen på en ret ikke er 0, så er det en faktisk ret, vi har oprettet vores menukategorier som menu objekter
            //Hvor at vi blot har sat prisen til at være 0. 
            if (menu.pris != 0)
            {
                tekst.Text = menu.navn + " - " + menu.pris + ",-";
            }
            else
            {
                //Hvis prisen er 0 så bliver teksten skrevet ud med fed.
                tekst.Text = menu.navn;
                tekst.FontWeight = FontWeights.Bold;
            }
            tekst.VerticalAlignment = VerticalAlignment.Center;
            tekst.FontSize = 14;

            //Beskrivelsen af retten tilføjes her
            TextBlock beskrivelse = new TextBlock();
            beskrivelse.Text = menu.beskrivelse;
            beskrivelse.VerticalAlignment = VerticalAlignment.Center;
            beskrivelse.FontSize = 10;

            //Alle elementer tilføjes til vores originale stackpanel, så det nu både har en tekst med navn og beskrivelse. 
            textPanel.Children.Add(tekst);
            textPanel.Children.Add(beskrivelse);
            panel.Children.Add(textPanel);

            //Vi opretter to billeder som vi tilføjer til vores moderstackpanel, hvis retten er vegetarisk eller uden fisk.
            if (menu.vegetarisk == true && menu.pris != 0 && menu.drikkevarer == false)
            {
                Image billede = new Image();
                billede.Width = 20;
                billede.Height = 20;
                billede.Margin = new Thickness(5, 0, 0, 0);
                billede.VerticalAlignment = VerticalAlignment.Center;
                billede.Source = new BitmapImage(new System.Uri("Images/Vegetarisk.png", System.UriKind.Relative));
                panel.Children.Add(billede);
            }

            if (menu.fisk == false && menu.pris != 0 && menu.drikkevarer == false)
            {
                Image billede = new Image();
                billede.Width = 20;
                billede.Height = 20;
                billede.Margin = new Thickness(5, 0, 0, 0);
                billede.VerticalAlignment = VerticalAlignment.Center;
                billede.Source = new BitmapImage(new System.Uri("Images/NoFish.png", System.UriKind.Relative));
                panel.Children.Add(billede);
            }

            //Moderpanelet returneres så det kan tilføjes til en liste.
            return panel;
        }
    }
}
