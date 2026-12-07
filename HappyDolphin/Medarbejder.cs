using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json.Serialization;

namespace HappyDolphin
{
    public class Medarbejder
    {
        [JsonInclude]
        public string brugernavn { get; private set; }
        [JsonInclude]
        public string adgangskode { get; private set;  }
        [JsonInclude]
        public bool administratorbruger { get; private set; }
        
        public Medarbejder(string brugernavn, string adgangskode, bool administratorbruger)
        {
            this.brugernavn = brugernavn;
            this.adgangskode = adgangskode;
            this.administratorbruger = administratorbruger;
        }

    }
}
