using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_12_EF02.Models
{
    public class Organizer
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public bool IsVerified { get; set; }
        public OrganizerProfile OrganizerProfile { get; set; }
        public ICollection<Event>? Events { get; set; }
    }
}
