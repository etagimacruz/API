using System;
using System.Collections.Generic;
using System.Text;

namespace AEI.IntuitiveAPI.Configuration
{

    public class IntuitiveApiSettings
    {
        public EnvironmentSettings Test { get; set; }
        public EnvironmentSettings Prod { get; set; }
    }

    public class EnvironmentSettings
    {
        public string TokenURL { get; set; }
        public string ApiBaseURL { get; set; }
        public string Client_Id { get; set; }
        public string Client_Secret { get; set; }
        public string Scope { get; set; }
        public string Grant_Type { get; set; }
    }

}
