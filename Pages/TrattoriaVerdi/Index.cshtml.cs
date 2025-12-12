using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Final_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Final_Project.Pages_TrattoriaVerdi
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public IList<MenuItem> MenuItem { get; set; } = new List<MenuItem>();

        
        [BindProperty(SupportsGet = true)]
        public int PageNum { get; set; } = 1;

        public int PageSize { get; set; } = 10;
        public int TotalPages { get; set; }

        
        [BindProperty(SupportsGet = true)]
        public string CurrentSort { get; set; } = "";

        
        [BindProperty(SupportsGet = true)]
        public string CurrentSearch { get; set; } = "";

        public async Task OnGetAsync()
        {
            
            IQueryable<MenuItem> query = _context.MenuItems
                .Where(m => m.RestaurantID == 3)
                .Include(m => m.Reviews);

            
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

            
            var totalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            if (TotalPages < 1) TotalPages = 1;

            if (PageNum < 1) PageNum = 1;
            if (PageNum > TotalPages) PageNum = TotalPages;

            
            MenuItem = await query
                .Skip((PageNum - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}