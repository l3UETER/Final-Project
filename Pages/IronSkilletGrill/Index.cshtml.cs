using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Final_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Final_Project.Pages_IronSkilletGrill
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<MenuItem> MenuItem { get; set; } = new List<MenuItem>();

        // Paging
        [BindProperty(SupportsGet = true)]
        public int PageNum { get; set; } = 1;

        public int PageSize { get; set; } = 10;
        public int TotalPages { get; set; }

        // Sorting
        [BindProperty(SupportsGet = true)]
        public string CurrentSort { get; set; } = "";

        // Search
        [BindProperty(SupportsGet = true)]
        public string CurrentSearch { get; set; } = "";

        public async Task OnGetAsync()
        {
            // Base query: only RestaurantID = 1
            IQueryable<MenuItem> query = _context.MenuItems
                .Where(m => m.RestaurantID == 1)
                .Include(m => m.Reviews);

            // Search (optional)
            if (!string.IsNullOrWhiteSpace(CurrentSearch))
            {
                var s = CurrentSearch.ToUpper();

                query = query.Where(m =>
                    m.Name.ToUpper().Contains(s) ||
                    m.Category.ToUpper().Contains(s) ||
                    m.Description.ToUpper().Contains(s) ||
                    (m.Reviews != null && m.Reviews.Any(r => r.ReviewText.ToUpper().Contains(s)))
                );
            }

            // Sorting (optional)
            switch (CurrentSort)
            {
                case "name_asc":
                    query = query.OrderBy(m => m.Name);
                    break;
                case "name_desc":
                    query = query.OrderByDescending(m => m.Name);
                    break;
                case "price_asc":
                    query = query.OrderBy(m => m.Price);
                    break;
                case "price_desc":
                    query = query.OrderByDescending(m => m.Price);
                    break;
                default:
                    query = query.OrderBy(m => m.MenuItemID);
                    break;
            }

            // Paging calculations
            var totalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            if (TotalPages < 1) TotalPages = 1;

            if (PageNum < 1) PageNum = 1;
            if (PageNum > TotalPages) PageNum = TotalPages;

            // Final materialization (THIS is what you await)
            MenuItem = await query
                .Skip((PageNum - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
