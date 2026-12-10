using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;

namespace HappyDolphin
{
    //Simon
    public class Restaurant
    {
        //Variabler for vores restaurant.
        public List<Bord> bordListe { get; private set; }
        public List<Menu> menuListe { get; private set; }

        public List<Bestilling> bestillinger { get; private set; }

        [JsonInclude]
        public List<Medarbejder> medarbejderLogpå { get; set; }

        //Constructoren som vi bruger til at oprette vores 15 borde.
        public Restaurant()
        {
            bestillinger = new List<Bestilling>();
            menuListe = new List<Menu>();
            bordListe = new List<Bord>();
            FyldMenu();
            OpretBorde(menuListe);
        }

        //Her oprettes de 15 borde i et loop.
        void OpretBorde(List<Menu> menuListe)
        {
            Bord nytbord = null;
            int i = 0;
            int x = 0;
            int y = 25;
            //Vi har tilføjet at borde skal have koordinater. De er i et 400x350 canvas, så når vi har en x værdi på 400 skal den nulstilles
            //Og vi rykker en tak ned ved at tælle y op med 100.
            while (i < 15)
            {
                if (x + i * 80 >= 400)
                {
                    y = y + 100;
                    x = x - 400;
                }
                nytbord = SkabBord(i + 1, x+i*80, y, menuListe);
                TilføjTilListe(nytbord);
                i++;
            }
        }
        //Bruges til at oprette et bord objekt og returnere det. 
        Bord SkabBord(int nummer, int x, int y, List<Menu> menuListe)
        {
            Bord bord = new Bord(nummer, x, y, menuListe);
            return bord;
        }

        //Tilføjer et modtaget bord til bordlisten.
        void TilføjTilListe(Bord bord)
        {
            bordListe.Add(bord);
        }

        //Thomas & Simon
        //Vi gemmer ned på vores json fil i appdata.
        public void OpdaterJSON()
        {
            //Sætter stien til at være i appdata
            string appFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HappyDolphin", "JSON");
            //Hvis folderen ikke eksisterer så bliver den oprettet
            Directory.CreateDirectory(appFolder);
            //Stien til vores fil sættes her
            string loginFilePath = Path.Combine(appFolder, "Login.json");
            //Vi bruger jsonserializer til at serialisere vores medarbejderlogpå liste her
            string json = JsonSerializer.Serialize(medarbejderLogpå, new JsonSerializerOptions { WriteIndented = true });
            //Det udskrives til filstien loginFilePath som vi lavede to linjer over. 
            System.IO.File.WriteAllText(loginFilePath, json);
        }
        //Simon
        //Vi har udfyldt menuen
        void FyldMenu()
        {
            // Nigiri menu
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Nigiri Menu", beskrivelse = "2x stykker pr. bestillinger", pris = 0 });
            menuListe.Add(new Menu { fisk = true, vegetarisk = false, drikkevarer = false, navn = "Forloren Smørrebrød", beskrivelse = "2x Nigiri med Laks", pris = 29.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Forloren Smørrebrød", beskrivelse = "2x Nigiri med Avocado", pris = 29.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Forloren Smørrebrød", beskrivelse = "2x Nigiri med Tofu", pris = 29.95 });

            // Maki menu
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Maki Menu", beskrivelse = "6x stykker pr. bestillinger", pris = 0 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Forloren Pizzasnegl", beskrivelse = "6x Maki med Agurk", pris = 34.95 });
            menuListe.Add(new Menu { fisk = true, vegetarisk = false, drikkevarer = false, navn = "Forloren Pizzasnegl", beskrivelse = "6x Maki med Rejer", pris = 34.95 });
            menuListe.Add(new Menu { fisk = true, vegetarisk = false, drikkevarer = false, navn = "Forloren Pizzasnegl", beskrivelse = "6x Maki med Tun", pris = 34.95 });

            // Varme Retter
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Varme Retter", beskrivelse = "", pris = 0 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = false, drikkevarer = false, navn = "Forloren Killing i Karry", beskrivelse = "Kylling i Karry", pris = 89.95 });
            menuListe.Add(new Menu { fisk = true, vegetarisk = false, drikkevarer = false, navn = "Forloren Bolognese", beskrivelse = "Laks i Rød Karry", pris = 99.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = false, drikkevarer = false, navn = "Forloren Hund", beskrivelse = "Tonkatsu (Paneret Svinekød)", pris = 109.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Forloren Øllebrød", beskrivelse = "Misosuppe", pris = 79.95 });

            // Dessert Menu
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Dessert Menu", beskrivelse = "Til den søde tand", pris = 0 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Forloren Fløderand", beskrivelse = "Vaniljeis", pris = 49.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Forloren Risalamande", beskrivelse = "Tapioka Budding", pris = 49.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Forloren Forårsrulle", beskrivelse = "Rullet pandekage med Frugt og Chokoladesauce", pris = 49.95 });

            // Børne Menu
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Børne Menu", beskrivelse = "Til den lille", pris = 0 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = false, drikkevarer = false, navn = "Forloren Dinosaur", beskrivelse = "Kyllinge nuggets", pris = 59.95 });
            menuListe.Add(new Menu { fisk = true, vegetarisk = false, drikkevarer = false, navn = "Forloren Wienerschnitzel", beskrivelse = "Fiskefillet med pomfritter", pris = 59.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = false, navn = "Pomfritter", beskrivelse = "Pomfritter", pris = 39.95 });

            // Drikkevarer
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = true, navn = "Drikkevarer", beskrivelse = "Sluk tørsten", pris = 0 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = true, navn = "Vand", beskrivelse = "50cl Vand", pris = 24.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = true, navn = "Sodavand", beskrivelse = "50cl Cola", pris = 34.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = true, navn = "Te", beskrivelse = "25cl Te", pris = 24.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = true, navn = "Øl", beskrivelse = "33cl Øl", pris = 33.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = true, navn = "Rose", beskrivelse = "25cl glas Rose", pris = 44.95 });
            menuListe.Add(new Menu { fisk = false, vegetarisk = true, drikkevarer = true, navn = "Hvidvin", beskrivelse = "25cl glas Hvidvin", pris = 43.95 });
        }

        //Thomas
        //Finder den sidste bestilling i bestillingslisten, og udskriver alle beskrivelser for de menu objekter der ligger i bestillingen. 
        public string KvitteringBesked()
        {
            string bestillingstekst = "Tak for din bestilling! Du har bestilt: " + Environment.NewLine;
            int i = 0;
            while (i < bestillinger[bestillinger.Count - 1].bestilling.Count)
            {
                bestillingstekst = bestillingstekst + bestillinger[bestillinger.Count - 1].bestilling[i].beskrivelse + Environment.NewLine;
                i++;
            }
            return bestillingstekst;
        }


        //Thomas
        //Opretter en liste med stackpanels, den looper igennem listen med bestillinger
        //og for hver bestilling looper den igennem listen med menu objekter og skriver en tekst til hver af dem.
        public List<StackPanel> OpretStackPanelTilKøkken(string status)
        {
            //Vi opretter vores liste stackpanels
            List<StackPanel> stackpanelListe = new List<StackPanel>();
            int i = 0;
            //Vi looper for hver bestilling som restauranten har. 
            while (i < bestillinger.Count)
            {
                //Hvis bestillingen har status som enten "Modtaget" eller "Forberedes" så opretter vi noget inde i vores stackpanel. 
                //Ellers looper vi bare videre til næste bestilling og tjekker der.
                if (bestillinger[i].status == status)
                {
                    //Vi opretter moderstackpanelet her
                    StackPanel panel = new StackPanel();
                    //Sættes til at være vertikalt, så tingene kommer over/under hinanden.
                    panel.Orientation = Orientation.Vertical;
                    panel.Margin = new Thickness(5);
                    //Vi kobler vores menu objekt på med .Tag her
                    panel.Tag = bestillinger[i];

                    //Vi opretter tekst til bestillingen
                    TextBlock tekst = new TextBlock();
                    tekst.Text = "Bestilling - Bord " + bestillinger[i].bord.bordNummer;
                    tekst.FontWeight = FontWeights.Bold;
                    tekst.FontSize = 18;

                    //Teksten tilføjes til moderpanelet
                    panel.Children.Add(tekst);

                    //For hver enkelt ret i menuen laver vi et loop og opretter et nyt tekst objekt til hver enkelt
                    //og det tilføjes så også til vores moderstackpanel.
                    int j = 0;
                    while (j < bestillinger[i].bestilling.Count)
                    {
                        TextBlock beskrivelse = new TextBlock();
                        beskrivelse.Text = "      " + bestillinger[i].bestilling[j].beskrivelse;
                        beskrivelse.FontSize = 10;
                        panel.Children.Add(beskrivelse);
                        j++;
                    }
                    //Til sidst er vores stackpanel færdigt, så det kan blive tilføjet til listen
                    stackpanelListe.Add(panel);
                }
                i++;
            }
            return stackpanelListe;
        }

        //Thomas
        //Finder ud af om et bord har en bestilling i bestillingslisten, og hvis det har, og bestillingen ikke er færdig, så kan bordet ikke afregnes endnu.
        public bool HarBordIkkeBestillinger(int bordnummer)
        {
            int i = 0;
            while(i < bestillinger.Count)
            {
                if (bestillinger[i].bord.bordNummer == bordnummer && bestillinger[i].status != "Færdig")
                    return false;
                i++;
            }
            return true;
        }
    }
}
