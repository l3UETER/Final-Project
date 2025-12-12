using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Final_Project.Models;

namespace Final_Project.Pages_IronSkilletGrill;

public class CreateReviewModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly ILogger<CreateReviewModel> _logger;

    [BindProperty]
    public Review Review { get; set; } = default!;

    public SelectList ProductsDropDown { get; set; } = default!;

    public CreateReviewModel(AppDbContext context, ILogger<CreateReviewModel> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void OnGet()
    {
        LoadDropDown();
    }

    public IActionResult OnPost()
    {
        
        var menuItem = _context.MenuItems
            .FirstOrDefault(m => m.MenuItemID == Review.MenuItemID
                              && m.RestaurantID == 1);

        if (menuItem == null)
        {
            ModelState.AddModelError("Review.MenuItemID",
                "Invalid menu item selection.");
        }

        if (!ModelState.IsValid)
        {
            LoadDropDown(); 
            return Page();
        }

        _context.Reviews.Add(Review);
        _context.SaveChanges();

        return RedirectToPage("./Index");
    }

    private void LoadDropDown()
    {
        ProductsDropDown = new SelectList(
            _context.MenuItems
                .Where(m => m.RestaurantID == 1)
                .OrderBy(m => m.Name)
                .ToList(),
            "MenuItemID",
            "Name"
        );
    }
}
