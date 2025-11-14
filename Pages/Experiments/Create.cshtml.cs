using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using CShark_lab12.Models;

namespace CShark_lab12.Pages.Experiments
{
    public class CreateModel : PageModel
    {
        private readonly CShark_lab12.Models.LaboratoryContext _context;

        public CreateModel(CShark_lab12.Models.LaboratoryContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Experiment Experiment { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Experiments.Add(Experiment);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
