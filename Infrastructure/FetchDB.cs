using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Services;

namespace Infrastructure
{
    public class FetchDB : IFetchDB
    {
        public List<string> FetchData()
        {
            return
            [
                "Data1",
                "Data2",
                "Data3"
            ];
        }
    }
}
