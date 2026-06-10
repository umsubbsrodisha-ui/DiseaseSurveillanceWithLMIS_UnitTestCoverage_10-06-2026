using System;
using System.Collections.Generic;
using System.Text;

namespace Surveillance.Domain.Entities
{
    public class NominatimResponse
    {
        public string lat { get; set; } = "";

        public string lon { get; set; } = "";

        public string display_name { get; set; } = "";
    }
}
