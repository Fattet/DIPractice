using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Application.Services;

namespace Infrastructure
{
    public class GenerateAndSendReport : IGenerateAndSendReport
    {
        public void GenerateReport(string reportName, IFetchDB fetchDB, IEmailSender emailSender) 
        {
            Report report = new Report(reportName, fetchDB.FetchData());
            emailSender.SendEmail("admin@example.com", "Daily Report", report.ToString());
        }
    }
}
