namespace Recruitment_Management_System__EF_Core.Models.ViewModels
{
    public class ApplicantViewModel
    {
        public int Count { get; set; }
        public double AverageAge { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
        public int TotalExperience { get; set; }

        public List<QualificationGroup> GroupedByQualification { get; set; }
    }

    public class QualificationGroup
    {
        public string Qualification { get; set; }
        public int Count { get; set; }
    }
}
