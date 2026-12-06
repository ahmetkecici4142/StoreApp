using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Services.Concrete;

namespace MvcUI.Components
{
    public class ProductSummary : ViewComponent
    {


        public string Invoke()
        {
            return 15.ToString();
        }
    }
}