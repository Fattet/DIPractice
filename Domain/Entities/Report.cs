using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Report
    {
        private readonly string _reportName;
        private readonly List<string> _data;

        public Report(string reportName, List<string> data)
        {
            _reportName = reportName;
            _data = data ?? throw new ArgumentNullException(nameof(data), "Data cannot be null");
        }
    }
}
