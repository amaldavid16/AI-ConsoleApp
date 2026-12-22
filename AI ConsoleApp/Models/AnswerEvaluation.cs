using System;
using System.Collections.Generic;
using System.Text;

namespace AI_ConsoleApp.Models
{
    public class AnswerEvaluation
    {
        public int Score { get; set; }
        public string Feedback { get; set; } = string.Empty;
        public List<string> Strengths { get; set; } = [];
        public List<string> Improvements { get; set; } = [];
        public string ExpectedAnswer { get; set; } = string.Empty;
    }
}
