using System;

namespace am.kon.packages.services.dac.mysql.Config
{
    /// <summary>
    /// Class representing a map of named MySQL connection strings.
    /// </summary>
    public class ConnectionStringsConfig : Dictionary<string, string>
    {
        public const string SectionDefaultName = "ConnectionStrings";
    }
}
