using System;
using System.Collections.Generic;
using System.Text;

namespace AI_ConsoleApp.Models
{
    public class InterviewReport
    {
        public string CandidateName { get; set; } = "Candidate Name";
        public int TotalQuestions { get; set; } = 1;
        public double AverageScore { get; set; } = 0.0;
        public List<InterviewQuestion> Questions { get; set; } = [];
        public string OverallRecommendation { get; set; } = string.Empty;
    }


}
