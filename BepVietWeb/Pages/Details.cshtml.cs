using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BepVietWeb.Data;
using BepVietWeb.Models;

namespace BepVietWeb.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly BepVietWeb.Data.ApplicationDbContext _context;

        public DetailsModel(BepVietWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public MonAn MonAn { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var monan = await _context.MonAns.FirstOrDefaultAsync(m => m.Id == id);

            if (monan is not null)
            {
                MonAn = monan;

                return Page();
            }

            return NotFound();
        }
    }
}
