using EComm_Prac1Proj.Data;
using EComm_Prac1Proj.DataAccess.Repository.IRepository;
using EComm_Prac1Proj.Data;
using EComm_Prac1Proj.DataAccess.Repository;
using EComm_Prac1Proj.DataAccess.Repository.IRepository;
using EComm_Prac1Proj.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_CommProject.DataAccess.Repository
{
    public  class CategoryRepositry : Repository<Category>, ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public CategoryRepositry(ApplicationDbContext context) : base(context)
        {
            _context = context;

        }
    }
}
