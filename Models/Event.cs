using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_12_EF02.Models
{
    public class Event
    {
        public int id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string MaxAttendees { get; set; }
        public Organizer Organizer { get; set; }
        public int OrganizerId { get; set; }
        public ICollection<Registration> RegiosEvent { get; set; }

    }
}
