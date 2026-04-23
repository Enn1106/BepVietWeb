using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using BepVietWeb.Data;
using BepVietWeb.Models;

namespace BepVietWeb.Pages
{
    public class CreateModel : PageModel
    {
        private readonly BepVietWeb.Data.ApplicationDbContext _context;

        public CreateModel(BepVietWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["DanhMucId"] = new SelectList(_context.DanhMucs, "Id", "TenDanhMuc");
            return Page();
        }

        [BindProperty]
        public MonAn MonAn { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.MonAns.Add(MonAn);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
