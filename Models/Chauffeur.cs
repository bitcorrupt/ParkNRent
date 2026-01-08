using System;

namespace ParkNRent.Models
{
    public class Chauffeur : User
    {
        // Matches SQL: LicenseCategory
        public string LicenseCategory { get; set; }

        // Matches SQL: ExperienceYears
        public int ExperienceYears { get; set; }

        public Chauffeur()
        {
            // Automatically set the Role
            this.Role = "Chauffeur";
        }
    }
}