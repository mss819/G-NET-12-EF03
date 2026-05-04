using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_12_EF02.Models
{
    public class Badge
    {
        public int id { get; set; }
        public int Number { get; set; }
        public string IssueDate { get; set; }
        public string Tier { get; set; }
        public Attendee Attendee { get; set; }
        public int AttendeeId { get; set; }
    }
}
