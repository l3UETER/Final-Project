using System.ComponentModel.DataAnnotations;

namespace Final_Project.Models;

public class Review
{
    public int ReviewID {get; set;}

    [Range(1,5)]
    public int Score {get; set;}

    [Display(Name = "Review")]
    public string ReviewText {get; set;} = string.Empty;

    [Display(Name = "Menu")]
    public int MenuItemID {get; set;} 
    public MenuItem? MenuItem {get; set;} = default!; 
}