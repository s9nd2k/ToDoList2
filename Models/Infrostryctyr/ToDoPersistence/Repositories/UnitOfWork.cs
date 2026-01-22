using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using DDD.Repositories;
using Microsoft.EntityFrameworkCore;
using ToDo.Application.Abstachens.Repositories;
using ToDoPersistence.Contexts;

namespace ToDoPersistence.Repositories
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public UnitOfWork(ApplicationDbContext context) {
            _context = context;
        }
        public void Save() {
            _context.SaveChanges();
        }
    }
}
