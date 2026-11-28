using EComm_Prac1Proj.Data;
using EComm_Prac1Proj.DataAccess.Repository.IRepository;
using EComm_Prac1Proj.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EComm_Prac1Proj.DataAccess.Repository
{
    public class ProductRepository:Repository<Product>,IProductRepository
    {
        private readonly ApplicationDbContext _context;
        public ProductRepository(ApplicationDbContext context):base(context)
        {
            _context = context;
        }
    }
}
