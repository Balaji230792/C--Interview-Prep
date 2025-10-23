using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.DesignPatterns.Creational
{
    internal class BuilderPattern
    {
    }
    // Object for the below class we are going to construct the object stepo by step
    public class Report
    {
        public string ReportName { get; set; }
        public string ReportTitle { get; set; }
        public string ReportDescription { get; set; }

        public void printReport()
        {
            Console.WriteLine($"Report Name: {ReportName}, Report Title: {ReportTitle}, Report Description: {ReportDescription}");
        }
    }
    // Create a builder class
    public class ReportBuilder
    {
        private readonly Report _report = new();
        
        public  ReportBuilder setTitle(string title)
        {
            _report.ReportTitle = title;
            return this;
        }

        public ReportBuilder setName(string name)
        {
            _report.ReportName = name;
            return this;
        }

        public ReportBuilder setDescription(string description)
        {
            _report.ReportDescription = description;
            return this;
        }

        public Report Build()
        {
            return _report;
        }
    }
}
