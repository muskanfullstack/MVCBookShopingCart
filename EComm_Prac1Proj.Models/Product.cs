using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EComm_Prac1Proj.Models
{
    public class  Product
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        //[Required]
        public string Description { get; set; }
        [Required]
        public string ISBN { get; set; }
        [Required]
        [Range(1, 1000)]
        public double ListPrice { get; set; } ///outerpack/box
        [Required]
        [Range(1, 1000)]
        public double Price { get; set; }//550
        [Required]
        [Range(1, 1000)]
        public double Price50 { get; set; } //prie for50Products
        [Required]
        [Range(1, 1000)]
        public double Price100 { get; set; }
        [Display(Name = "Image Url")]
        public string ImageUrl { get; set; }
        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        [Required]
        [Display(Name = "CoverType")]
        public int CoverTypeId { get; set; }
        public CoverType CoverType { get; set; }


    }
}
