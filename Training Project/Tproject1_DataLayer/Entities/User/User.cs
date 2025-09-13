using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tproject1_DataLayer.Entities.User
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Family { get; set; }
        public string Tel { get; set; }
        public DateTime CreateDate { get; set; }


    }
}
