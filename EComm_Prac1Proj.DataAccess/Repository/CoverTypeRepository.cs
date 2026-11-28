using EComm_Prac1Proj.Data;
using EComm_Prac1Proj.DataAccess.Repository.IRepository;
using EComm_Prac1Proj.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EComm_Prac1Proj.DataAccess.Repository
{
    public class CoverTypeRepositry : Repository<CoverType>, ICoverTypeRepository
    {
        private readonly ApplicationDbContext _context;
        public CoverTypeRepositry(ApplicationDbContext context) : base(context)
        {
            _context = context;

        }
    }
}
