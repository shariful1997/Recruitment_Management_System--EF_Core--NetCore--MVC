using System.ComponentModel.DataAnnotations.Schema;

namespace Recruitment_Management_System__EF_Core.Models
{
    public class Applicant
    {
        public Applicant()
        {
            Experience = new List<Experience>();
        }
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public DateOnly DOB { get; set; }
        public int? Age { get; set; }
        public string Qualification { get; set; }
        public int? TotalExperience { get; set; }
        public string PhotoUrl { get; set; }

        [NotMapped]     //Not to include this property in the database
        public IFormFile ProfilePhoto { get; set; }
        public virtual List<Experience> Experience { get; set; } // One-to-many,Lazy Loading automatically loaded from the database
    }
    public class Experience
    {
        public int ExperienceId { get; set; }
        public int? ApplicantId { get; set; }
        public string CompanyName { get; set; }
        public string Designation { get; set; }
        public int? YearsWorked { get; set; }

        public virtual Applicant Applicant { get; set; }
    }
}
