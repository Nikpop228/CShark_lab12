using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CShark_lab12.Models;

namespace CShark_lab12.Pages.Employees
{
    public class IndexModel : PageModel
    {
        private readonly CShark_lab12.Models.LaboratoryContext _context;

        public IndexModel(CShark_lab12.Models.LaboratoryContext context)
        {
            _context = context;
        }

        public IList<Employee> Employee { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Employee = await _context.Employees.ToListAsync();
        }
    }
}
