using System.ComponentModel.DataAnnotations;

namespace Final_Project.Models;

public class Restaurant
{
    public int RestaurantID {get; set;}
    public string Name {get; set;} = string.Empty;
    public List<MenuItem> MenuItems {get; set;} = default!; // Navigation Property to Reviews
}