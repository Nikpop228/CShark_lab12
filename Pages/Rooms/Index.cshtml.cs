using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CShark_lab12.Models;

namespace CShark_lab12.Pages.Rooms
{
    public class IndexModel : PageModel
    {
        private readonly CShark_lab12.Models.LaboratoryContext _context;

        public IndexModel(CShark_lab12.Models.LaboratoryContext context)
        {
            _context = context;
        }

        public IList<Room> Room { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Room = await _context.Rooms.ToListAsync();
        }
    }
}
