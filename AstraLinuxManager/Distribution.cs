using System;
using System.Collections.Generic;

namespace AstraLinuxManager
{
    public class Distribution
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Version { get; set; }
        public string Codename { get; set; }
        public string Status { get; set; }
        public string ReleaseDate { get; set; }
        public int PackageCount { get; set; }
        public string Architecture { get; set; }

        public Distribution()
        {
            Id = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            Status = "В разработке";
            ReleaseDate = DateTime.Now.ToString("dd.MM.yyyy");
            Architecture = "x86_64";
            PackageCount = 1000;
        }

        
        public string ToFileString()
        {
            return $"{Id}|{Name}|{Version}|{Codename}|{Status}|{ReleaseDate}|{PackageCount}|{Architecture}";
        }

        
        public static Distribution FromFileString(string line)
        {
            var parts = line.Split('|');
            if (parts.Length < 8) return new Distribution();

            return new Distribution
            {
                Id = parts[0],
                Name = parts[1],
                Version = parts[2],
                Codename = parts[3],
                Status = parts[4],
                ReleaseDate = parts[5],
                PackageCount = int.TryParse(parts[6], out int count) ? count : 1000,
                Architecture = parts[7]
            };
        }

        public string DisplayInfo => $"{Name} {Version} ({Codename})";
        public string FullInfo => $"{Name} {Version} | {Codename} | {Status} | {PackageCount} пакетов";
    }
}