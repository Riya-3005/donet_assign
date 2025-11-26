using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication12.Models
{
    public class report
    {
        public int  patientid { get; set; }

        public int doctorid { get; set; }

        public int bp {  get; set; }

        public int sugar { get; set; }

        public string result { get; set; }
    }
}