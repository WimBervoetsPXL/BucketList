using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PE_BucketList.Models
{
    public class Place
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Description { get; set; }
        public bool IsVisited { get; set; }
        public string ImageSource { get; set; }

        public override string ToString()
        {
            //hier kan code komen
            return $"{this.Name} ({this.City})";
            return this.IsVisited.ToString(); //Kan nooit uitgevoerd worden omdat slechts 1 return kan gebeuren
        }
    }
}
