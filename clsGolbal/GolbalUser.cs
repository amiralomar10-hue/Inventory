using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL;
namespace clsGolbal
{
 
        public class GolbalUser
        {
            public static clsUsers CurrentUser = clsUsers.GetUserByEmailAndPassword("", "");
        }

}
