using EComm_Prac1Proj.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace EComm_Prac1Proj.Models.ViewModels

{
    public class ProductVm
    {
        public Product Product { get; set; }

        public IEnumerable<SelectListItem> CategoryList {  get; set; }
        public IEnumerable<SelectListItem> CoverTypeList { get; set; }

    }
}
