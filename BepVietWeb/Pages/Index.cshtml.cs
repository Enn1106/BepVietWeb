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
    public class IndexModel : PageModel
    {
        private readonly BepVietWeb.Data.ApplicationDbContext _context;

        public IndexModel(BepVietWeb.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<MonAn> MonAn { get;set; } = default!;
        public IList<DanhMuc> DanhMucs { get; set; } = default!;
        public async Task OnGetAsync(int? danhMucId) 
        {
            // Lấy danh sách danh mục để hiện lên thanh menu
            DanhMucs = await _context.DanhMucs.ToListAsync();

            // Khởi tạo câu truy vấn
            var monAnQuery = _context.MonAns.Include(m => m.DanhMuc).AsQueryable();

            // Nếu người dùng chọn một danh mục cụ thể, tiến hành lọc
            if (danhMucId.HasValue)
            {
                monAnQuery = monAnQuery.Where(m => m.DanhMucId == danhMucId.Value);
            }

            // Lấy kết quả cuối cùng
            MonAn = await monAnQuery.ToListAsync();
        }
    }
}