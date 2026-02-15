using AppSales.Data;
using AppSales.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppSales.Services
{
    public class CustomerServices
    {
        private readonly AppDbContext _context;

        public CustomerServices()
        {
            _context = new AppDbContextFactory().CreateDbContext(null);
        }
        public async Task<List<Customer>>GetCustomersAsync()
        {
            return _context.Customers.AsNoTracking().ToList();
        }
    }
}
