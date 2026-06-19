using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;


namespace AEI.IntuitiveAPI.Configuration
{

    public static class ConfigurationLoader
    {
        public static IntuitiveApiSettings Load(string path)
        {
            var builder = new ConfigurationBuilder()
                .AddJsonFile(path, optional: false, reloadOnChange: true);

            var config = builder.Build();

            var settings = new IntuitiveApiSettings();
            config.GetSection("IntuitiveAPI").Bind(settings);

            return settings;
        }
    }

}
