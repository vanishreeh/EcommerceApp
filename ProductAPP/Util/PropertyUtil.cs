using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductAPP.Util
{
    internal static class PropertyUtil
    {
        public static string GetPropertyString() {
            IConfiguration configuration =
                new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json").Build();

            string? connectionString = configuration.GetConnectionString("EcommerceDb");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw  new InvalidOperationException("Connection string is not found");
            }
            return connectionString;
                }
    }
}
