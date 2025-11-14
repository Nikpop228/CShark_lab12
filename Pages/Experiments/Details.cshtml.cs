using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CShark_lab12.Models;

namespace CShark_lab12.Pages.Experiments
{
    public class DetailsModel : PageModel
    {
        private readonly CShark_lab12.Models.LaboratoryContext _context;

        public DetailsModel(CShark_lab12.Models.LaboratoryContext context)
        {
            _context = context;
        }

        public Experiment Experiment { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var experiment = await _context.Experiments.FirstOrDefaultAsync(m => m.Id == id);

            if (experiment is not null)
            {
                Experiment = experiment;

                return Page();
            }

            return NotFound();
        }
    }
}
