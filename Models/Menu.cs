using System.ComponentModel.DataAnnotations;

namespace Final_Project.Models;

public class MenuItem
{
    public int MenuItemID {get; set;}
    public int RestaurantID {get; set;}
    public string Name {get; set;} = string.Empty;
    public string Category {get; set;} = string.Empty;
    public string Description {get; set;} = string.Empty;
    public decimal Price {get; set;}
    
    [Display(Name = "Menu Image")]
    public string ImageURL {get; set;} = string.Empty;
    public List<Review> Reviews {get; set;} = default!; 
}