using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WallStore.DB

{
    public partial class Partners
    {
        public string Discount 
        {
            get
            { 
            decimal?sum = RequestPartners.ToList().Sum(x => x.TotalAmount);
                if (sum < 10000)
                    return null;
                else if (sum >= 10000 && sum < 50000)
                    return "5%";
                else if (sum >= 50000 && sum < 300000)
                    return "10%";
                else if (sum >= 300000)
                    return "15%";
                return null;
            }
        }
    }
}
