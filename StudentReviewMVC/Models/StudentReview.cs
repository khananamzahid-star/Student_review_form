using System;

namespace StudentReviewMVC.Models
{
    public class StudentReview
    {
        public int Id { get; set; }

        public string StudentID { get; set; }

        public string StudentName { get; set; }

        public string Department { get; set; }

        public int Teaching { get; set; }

        public int Infrastructure { get; set; }

        public int Overall { get; set; }

        public string Comments { get; set; }
    }
}
