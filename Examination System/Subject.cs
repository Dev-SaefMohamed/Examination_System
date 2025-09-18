using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    // This class represents a Subject (like "CS101" or "Mathematics").
    // Every Exam will be connected to one Subject.
    public class Subject
    {
        // Short unique code for the subject (example: "CS101").
        public string Code { get; set; }

        // Full name of the subject (example: "Programming Fundamentals").
        public string Name { get; set; }

        // Optional description for more details about the subject.
        public string Description { get; set; }

        // Number of credit hours (optional, default is 0).
        public int CreditHours { get; set; }


        // Main constructor: you must give a code and a name.
        // Description and CreditHours are optional.
        public Subject(string code, string name, string description = "", int creditHours = 0)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Subject code must not be empty.", nameof(code));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Subject name must not be empty.", nameof(name));

            // Normalize code (make it uppercase, remove extra spaces).
            Code = code.Trim().ToUpperInvariant();
            Name = name.Trim();
            Description = description?.Trim() ?? string.Empty;
            CreditHours = creditHours >= 0 ? creditHours : 0;
        }

        // Empty constructor (useful if a framework needs it).
        public Subject() { }

        // Show a short string for the subject.
        public override string ToString()
        {
            return $"{Code} - {Name}";
        }

        // Two subjects are equal if they have the same Code.
        public override bool Equals(object? obj)
        {
            if (obj is Subject other)
            {
                return string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }


        // Hash code is based on Code, so it matches Equals.
        public override int GetHashCode()
        {
            return (Code ?? string.Empty).ToUpperInvariant().GetHashCode();
        }

        // Show detailed info about the subject (multi-line string).
        public string GetFullInfo()
        {
            return $"Code: {Code}\nName: {Name}\nCredits: {CreditHours}\nDescription: {Description}";
        }
    }
}
