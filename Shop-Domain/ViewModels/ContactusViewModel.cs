using Shop_Domain.Entities.Public;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class ContactUsViewModel
    {
        public WebInfo WebInfo { get; set; }
        public MessageViewModel Message  { get; set; }
    }
}
