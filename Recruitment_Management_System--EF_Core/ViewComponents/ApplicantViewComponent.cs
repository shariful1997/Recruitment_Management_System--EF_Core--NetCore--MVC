using Microsoft.AspNetCore.Mvc;
using Recruitment_Management_System__EF_Core.Data;

namespace Recruitment_Management_System__EF_Core.ViewComponents
{
    [ViewComponent]
    public class ApplicantViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public ApplicantViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            // Count
            int applicantCount = _context.Applicant.Count();

            // Average Age
            double? avgAge = _context.Applicant.Average(a => (double?)a.Age);

            // Minimum Age
            int? minAge = _context.Applicant.Min(a => (int?)a.Age);

            // Maximum Age
            int? maxAge = _context.Applicant.Max(a => (int?)a.Age);

            // Sum of TotalExperience
            int? totalExp = _context.Applicant.Sum(a => (int?)a.TotalExperience);

            // Group by Qualification
            var groupedByQualification = _context.Applicant
                .GroupBy(a => a.Qualification)
                .Select(g => new
                {
                    Qualification = g.Key,
                    Count = g.Count()
                }).ToList();

            // Data Send
            ViewBag.Count = applicantCount;
            ViewBag.AverageAge = avgAge ?? 0;
            ViewBag.MinAge = minAge ?? 0;
            ViewBag.MaxAge = maxAge ?? 0;
            ViewBag.TotalExperience = totalExp ?? 0;
            ViewBag.GroupedByQualification = groupedByQualification;

            return View();
        }
    }
}
