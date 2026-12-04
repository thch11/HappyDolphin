using System;
using System.Collections.Generic;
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
    }
}
