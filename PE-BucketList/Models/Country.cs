using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;

namespace PE_BucketList.Models
{
    public class Country
    {
        public string Name { get; set; }
        public List<Place> Places { get; set; } = new List<Place>();

        public List<string> PlacesAsString { get; set; }

        public override string ToString()
        {
            return $"{this.Name} ({this.Places.Count})";
        }
    }
}
