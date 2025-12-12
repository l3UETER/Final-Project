using Microsoft.EntityFrameworkCore;

namespace Final_Project.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new AppDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<AppDbContext>>()
        );

        // If you already have data, don't reseed
        if (context.Restaurants.Any() || context.MenuItems.Any())
        {
            return;
        }

        // ----------------------------
        // Restaurants
        // ----------------------------
        context.Restaurants.AddRange(
            new Restaurant { RestaurantID = 1, Name = "Iron Skillet Grill"},
            new Restaurant { RestaurantID = 2, Name = "La Luna Cantina"},
            new Restaurant { RestaurantID = 3, Name = "Trattoria Verdi"}
        );

        context.SaveChanges();

        // ----------------------------
        // Menu Items (with descriptions)
        // Assumes MenuItem has: MenuItemID, RestaurantID, Name, Description, Category, Price
        // ----------------------------
        context.MenuItems.AddRange(

            // =========================
            // Iron Skillet Grill (RestaurantID = 1)
            // =========================
            new MenuItem { MenuItemID = 1, RestaurantID = 1, Name = "Classic Cheeseburger", Description = "Juicy beef patty with melted cheese, lettuce, tomato, and pickles on a toasted bun.", Category = "Entree", Price = 11.99M, ImageURL = "img/img1.jpg" },
            new MenuItem { MenuItemID = 2, RestaurantID = 1, Name = "Bacon BBQ Burger", Description = "Smoky BBQ sauce, crispy bacon, cheddar, and onion on a grilled beef burger.", Category = "Entree", Price = 13.49M },
            new MenuItem { MenuItemID = 3, RestaurantID = 1, Name = "Grilled Chicken Sandwich", Description = "Seasoned grilled chicken breast with lettuce, tomato, and mayo on a soft bun.", Category = "Entree", Price = 10.99M , ImageURL = "img/img2.jpg" },
            new MenuItem { MenuItemID = 4, RestaurantID = 1, Name = "Fried Chicken Basket", ImageURL = "img/img3.jpg", Description = "Crispy fried chicken tenders served with fries and your choice of dipping sauce.", Category = "Entree", Price = 12.99M },
            new MenuItem { MenuItemID = 5, RestaurantID = 1, Name = "Country Fried Steak", ImageURL = "img/img5.jpg", Description = "Hand-breaded steak fried golden and topped with creamy peppered gravy.", Category = "Entree", Price = 14.99M },
            new MenuItem { MenuItemID = 6, RestaurantID = 1, Name = "Ribeye Steak (12 oz)", ImageURL = "img/img6.jpg",Description = "Tender 12 oz ribeye, seasoned and grilled to your preferred temperature.", Category = "Entree", Price = 21.99M },
            new MenuItem { MenuItemID = 7, RestaurantID = 1, Name = "Grilled Pork Chops", ImageURL = "img/img7.jpg",Description = "Two grilled pork chops with a savory herb rub and a light pan sauce.", Category = "Entree", Price = 16.49M },
            new MenuItem { MenuItemID = 8, RestaurantID = 1, Name = "Southern Meatloaf", ImageURL = "img/img8.jpg",Description = "Homestyle meatloaf glazed with a sweet tomato sauce, served hot and hearty.", Category = "Entree", Price = 13.99M },
            new MenuItem { MenuItemID = 9, RestaurantID = 1, Name = "Chicken Fried Chicken", ImageURL = "img/img5.jpg",Description = "Breaded chicken breast fried crisp and covered in country-style gravy.", Category = "Entree", Price = 12.49M },
            new MenuItem { MenuItemID = 10, RestaurantID = 1, Name = "Fish and Chips", ImageURL = "img/img10.jpg",Description = "Beer-battered white fish with fries, coleslaw, and a side of tartar sauce.", Category = "Entree", Price = 14.49M },

            new MenuItem { MenuItemID = 11, RestaurantID = 1, Name = "French Fries", ImageURL = "img/img11.jpg",Description = "Classic golden fries, lightly salted and served piping hot.", Category = "Side", Price = 3.99M },
            new MenuItem { MenuItemID = 12, RestaurantID = 1, Name = "Onion Rings", ImageURL = "img/img12.jpg",Description = "Crispy battered onion rings with a crunchy, savory bite.", Category = "Side", Price = 4.49M },
            new MenuItem { MenuItemID = 13, RestaurantID = 1, Name = "Mashed Potatoes", ImageURL = "img/img13.jpg",Description = "Creamy mashed potatoes whipped with butter and a hint of black pepper.", Category = "Side", Price = 3.49M },
            new MenuItem { MenuItemID = 14, RestaurantID = 1, Name = "Coleslaw", ImageURL = "img/img14.jpg",Description = "Cool, crunchy cabbage slaw tossed in a tangy, creamy dressing.", Category = "Side", Price = 2.99M },
            new MenuItem { MenuItemID = 15, RestaurantID = 1, Name = "Mac and Cheese", ImageURL = "img/img15.jpg",Description = "Rich and cheesy macaroni baked until warm and comforting.", Category = "Side", Price = 4.99M },

            new MenuItem { MenuItemID = 16, RestaurantID = 1, Name = "House Salad", ImageURL = "img/img16.jpg",Description = "Fresh greens with tomato, cucumber, and shredded cheese with dressing.", Category = "Appetizer", Price = 5.99M },
            new MenuItem { MenuItemID = 17, RestaurantID = 1, Name = "Mozzarella Sticks", ImageURL = "img/img17.jpg",Description = "Fried mozzarella sticks served with marinara for dipping.", Category = "Appetizer", Price = 7.99M },
            new MenuItem { MenuItemID = 18, RestaurantID = 1, Name = "Loaded Nachos", ImageURL = "img/img18.jpg",Description = "Tortilla chips topped with queso, beef, jalapeños, and sour cream.", Category = "Appetizer", Price = 8.99M },

            new MenuItem { MenuItemID = 19, RestaurantID = 1, Name = "Apple Pie", ImageURL = "img/img19.jpg",Description = "Warm apple pie with a flaky crust and cinnamon-spiced filling.", Category = "Dessert", Price = 4.99M },
            new MenuItem { MenuItemID = 20, RestaurantID = 1, Name = "Chocolate Brownie", ImageURL = "img/img20.jpg",Description = "Fudgy chocolate brownie served warm with a rich cocoa flavor.", Category = "Dessert", Price = 5.49M },

            new MenuItem { MenuItemID = 21, RestaurantID = 1, Name = "Iced Tea", Description = "Fresh-brewed iced tea served chilled over ice.", Category = "Drink", Price = 2.49M },
            new MenuItem { MenuItemID = 22, RestaurantID = 1, Name = "Soft Drink", Description = "Your choice of fountain soda served cold and refreshing.", Category = "Drink", Price = 2.49M },
            new MenuItem { MenuItemID = 23, RestaurantID = 1, Name = "Coffee", Description = "Hot brewed coffee with a smooth, classic roast.", Category = "Drink", Price = 2.99M },
            new MenuItem { MenuItemID = 24, RestaurantID = 1, Name = "Milkshake", Description = "Thick, creamy milkshake blended with classic flavors.", Category = "Drink", Price = 4.99M },
            new MenuItem { MenuItemID = 25, RestaurantID = 1, Name = "Lemonade", Description = "Sweet-tart lemonade served cold for a bright citrus finish.", Category = "Drink", Price = 2.99M },

            // =========================
            // La Luna Cantina (RestaurantID = 2)
            // =========================
            new MenuItem { MenuItemID = 26, RestaurantID = 2, Name = "Chicken Tacos", ImageURL = "img/img26.jpg",Description = "Soft tortillas filled with seasoned chicken, onions, and fresh cilantro.", Category = "Entree", Price = 9.99M },
            new MenuItem { MenuItemID = 27, RestaurantID = 2, Name = "Beef Tacos", ImageURL = "img/img27.jpg",Description = "Classic beef tacos topped with shredded lettuce, cheese, and pico.", Category = "Entree", Price = 10.49M },
            new MenuItem { MenuItemID = 28, RestaurantID = 2, Name = "Carnitas Tacos", ImageURL = "img/img28.jpg",Description = "Slow-cooked pork carnitas with lime, onions, and salsa verde.", Category = "Entree", Price = 10.99M },
            new MenuItem { MenuItemID = 29, RestaurantID = 2, Name = "Cheese Enchiladas", ImageURL = "img/img29.jpg",Description = "Rolled tortillas stuffed with cheese and covered in red enchilada sauce.", Category = "Entree", Price = 11.49M },
            new MenuItem { MenuItemID = 30, RestaurantID = 2, Name = "Chicken Enchiladas", Description = "Tender chicken enchiladas topped with melted cheese and red sauce.", Category = "Entree", Price = 12.49M },
            new MenuItem { MenuItemID = 31, RestaurantID = 2, Name = "Beef Burrito", ImageURL = "img/img31.jpg",Description = "Large burrito packed with seasoned beef, rice, beans, and cheese.", Category = "Entree", Price = 11.99M },
            new MenuItem { MenuItemID = 32, RestaurantID = 2, Name = "Chicken Burrito", ImageURL = "img/img32.jpg",Description = "Flour tortilla stuffed with chicken, rice, beans, and fresh salsa.", Category = "Entree", Price = 11.49M },
            new MenuItem { MenuItemID = 33, RestaurantID = 2, Name = "Fajitas (Chicken)", ImageURL = "img/img33.jpg",Description = "Sizzling chicken fajitas with peppers, onions, tortillas, and sides.", Category = "Entree", Price = 14.99M },
            new MenuItem { MenuItemID = 34, RestaurantID = 2, Name = "Fajitas (Steak)", Description = "Sizzling steak fajitas served with peppers, onions, tortillas, and sides.", Category = "Entree", Price = 16.99M },
            new MenuItem { MenuItemID = 35, RestaurantID = 2, Name = "Chile Relleno", ImageURL = "img/img35.jpg",Description = "Roasted pepper stuffed with cheese, battered, fried, and sauced.", Category = "Entree", Price = 12.99M },

            new MenuItem { MenuItemID = 36, RestaurantID = 2, Name = "Mexican Rice", ImageURL = "img/img36.jpg",Description = "Fluffy tomato-seasoned rice with a mild savory spice.", Category = "Side", Price = 2.99M },
            new MenuItem { MenuItemID = 37, RestaurantID = 2, Name = "Refried Beans", ImageURL = "img/img37.jpg",Description = "Creamy refried beans topped with a sprinkle of cheese.", Category = "Side", Price = 2.99M },
            new MenuItem { MenuItemID = 38, RestaurantID = 2, Name = "Black Beans", ImageURL = "img/img38.jpg",Description = "Slow-simmered black beans with garlic, onion, and spices.", Category = "Side", Price = 3.49M },

            new MenuItem { MenuItemID = 39, RestaurantID = 2, Name = "Chips and Salsa", ImageURL = "img/img39.jpg",Description = "Crispy tortilla chips served with house-made salsa roja.", Category = "Appetizer", Price = 4.49M },
            new MenuItem { MenuItemID = 40, RestaurantID = 2, Name = "Queso Dip", Description = "Warm, creamy queso with a mild kick, perfect for dipping.", Category = "Appetizer", Price = 5.99M },
            new MenuItem { MenuItemID = 41, RestaurantID = 2, Name = "Guacamole", Description = "Fresh mashed avocado with lime, onion, cilantro, and tomato.", Category = "Appetizer", Price = 6.99M },
            new MenuItem { MenuItemID = 42, RestaurantID = 2, Name = "Nachos Supreme", Description = "Nachos loaded with queso, meat, beans, jalapeños, and toppings.", Category = "Appetizer", Price = 9.49M },

            new MenuItem { MenuItemID = 43, RestaurantID = 2, Name = "Churros", ImageURL = "img/img43.jpg",Description = "Cinnamon-sugar churros served warm with a sweet dipping sauce.", Category = "Dessert", Price = 4.99M },
            new MenuItem { MenuItemID = 44, RestaurantID = 2, Name = "Flan", ImageURL = "img/img44.jpg",Description = "Smooth caramel custard with a rich, sweet finish.", Category = "Dessert", Price = 5.49M },

            new MenuItem { MenuItemID = 45, RestaurantID = 2, Name = "Horchata", ImageURL = "img/img45.jpg",Description = "Sweet cinnamon rice drink served chilled over ice.", Category = "Drink", Price = 2.99M },
            new MenuItem { MenuItemID = 46, RestaurantID = 2, Name = "Jamaica", ImageURL = "img/img46.jpg",Description = "Refreshing hibiscus tea with a tart, fruity flavor.", Category = "Drink", Price = 2.99M },
            new MenuItem { MenuItemID = 47, RestaurantID = 2, Name = "Soft Drink", Description = "Chilled fountain soda with your choice of flavor.", Category = "Drink", Price = 2.49M },
            new MenuItem { MenuItemID = 48, RestaurantID = 2, Name = "Iced Tea", Description = "Lightly sweetened iced tea served cold and refreshing.", Category = "Drink", Price = 2.49M },
            new MenuItem { MenuItemID = 49, RestaurantID = 2, Name = "Mexican Coke", Description = "Classic cola in a glass bottle with a crisp, smooth taste.", Category = "Drink", Price = 3.49M },
            new MenuItem { MenuItemID = 50, RestaurantID = 2, Name = "Coffee", Description = "Hot brewed coffee, smooth and simple to pair with dessert.", Category = "Drink", Price = 2.99M },

            // =========================
            // Trattoria Verdi (RestaurantID = 3)
            // =========================
            new MenuItem { MenuItemID = 51, RestaurantID = 3, Name = "Spaghetti Marinara", ImageURL = "img/img51.jpg",Description = "Spaghetti tossed in a slow-simmered marinara with herbs and garlic.", Category = "Entree", Price = 12.99M },
            new MenuItem { MenuItemID = 52, RestaurantID = 3, Name = "Spaghetti Meatballs", Description = "Classic spaghetti with tender meatballs and rich tomato sauce.", Category = "Entree", Price = 14.49M },
            new MenuItem { MenuItemID = 53, RestaurantID = 3, Name = "Fettuccine Alfredo", ImageURL = "img/img53.jpg",Description = "Fettuccine in a creamy parmesan Alfredo sauce, smooth and rich.", Category = "Entree", Price = 14.99M },
            new MenuItem { MenuItemID = 54, RestaurantID = 3, Name = "Chicken Alfredo", Description = "Creamy Alfredo pasta topped with sliced grilled chicken.", Category = "Entree", Price = 16.49M },
            new MenuItem { MenuItemID = 55, RestaurantID = 3, Name = "Lasagna", ImageURL = "img/img55.jpg",Description = "Layered pasta with seasoned meat, ricotta, marinara, and melted cheese.", Category = "Entree", Price = 15.99M },
            new MenuItem { MenuItemID = 56, RestaurantID = 3, Name = "Eggplant Parmesan", ImageURL = "img/img56.jpg",Description = "Breaded eggplant baked with marinara sauce and melted mozzarella.", Category = "Entree", Price = 14.99M },
            new MenuItem { MenuItemID = 57, RestaurantID = 3, Name = "Chicken Parmesan", ImageURL = "img/img57.jpg",Description = "Crispy chicken cutlet topped with marinara and mozzarella over pasta.", Category = "Entree", Price = 16.99M },
            new MenuItem { MenuItemID = 58, RestaurantID = 3, Name = "Shrimp Scampi", ImageURL = "img/img58.jpg",Description = "Garlic-butter shrimp tossed with pasta and a bright lemon finish.", Category = "Entree", Price = 18.99M },
            new MenuItem { MenuItemID = 59, RestaurantID = 3, Name = "Penne Arrabiata", ImageURL = "img/img59.jpg",Description = "Penne in a spicy tomato sauce with garlic and red pepper flakes.", Category = "Entree", Price = 13.49M },
            new MenuItem { MenuItemID = 60, RestaurantID = 3, Name = "Gnocchi Pesto", ImageURL = "img/img60.jpg",Description = "Pillow-soft gnocchi coated in fresh basil pesto and parmesan.", Category = "Entree", Price = 15.49M },

            new MenuItem { MenuItemID = 61, RestaurantID = 3, Name = "Garlic Bread", ImageURL = "img/img61.jpg",Description = "Toasted bread brushed with garlic butter and sprinkled with herbs.", Category = "Side", Price = 4.49M },
            new MenuItem { MenuItemID = 62, RestaurantID = 3, Name = "Breadsticks", Description = "Warm baked breadsticks served with a side of marinara.", Category = "Side", Price = 3.99M },
            new MenuItem { MenuItemID = 63, RestaurantID = 3, Name = "Caesar Salad", ImageURL = "img/img63.jpg",Description = "Crisp romaine with Caesar dressing, parmesan, and crunchy croutons.", Category = "Appetizer", Price = 6.99M },
            new MenuItem { MenuItemID = 64, RestaurantID = 3, Name = "Caprese Salad", Description = "Fresh mozzarella, tomatoes, basil, and balsamic glaze drizzle.", Category = "Appetizer", Price = 8.49M },
            new MenuItem { MenuItemID = 65, RestaurantID = 3, Name = "Bruschetta", ImageURL = "img/img65.jpg",Description = "Toasted bread topped with tomatoes, basil, garlic, and olive oil.", Category = "Appetizer", Price = 7.99M },

            new MenuItem { MenuItemID = 66, RestaurantID = 3, Name = "Tiramisu", ImageURL = "img/img66.jpg",Description = "Classic tiramisu with espresso-soaked layers and cocoa dusting.", Category = "Dessert", Price = 6.99M },
            new MenuItem { MenuItemID = 67, RestaurantID = 3, Name = "Cannoli", ImageURL = "img/img67.jpg",Description = "Crisp pastry shells filled with sweet ricotta and chocolate chips.", Category = "Dessert", Price = 5.99M },

            new MenuItem { MenuItemID = 68, RestaurantID = 3, Name = "Espresso", Description = "Bold Italian espresso served hot with a rich crema.", Category = "Drink", Price = 2.99M },
            new MenuItem { MenuItemID = 69, RestaurantID = 3, Name = "Cappuccino", Description = "Espresso topped with steamed milk and a thick foam cap.", Category = "Drink", Price = 3.99M },
            new MenuItem { MenuItemID = 70, RestaurantID = 3, Name = "Iced Tea", Description = "Chilled brewed tea served over ice for a crisp refreshment.", Category = "Drink", Price = 2.49M },
            new MenuItem { MenuItemID = 71, RestaurantID = 3, Name = "Soft Drink", Description = "Fountain soda served cold with ice.", Category = "Drink", Price = 2.49M },
            new MenuItem { MenuItemID = 72, RestaurantID = 3, Name = "Sparkling Water", Description = "Carbonated sparkling water served chilled.", Category = "Drink", Price = 2.99M },
            new MenuItem { MenuItemID = 73, RestaurantID = 3, Name = "House Lemonade", Description = "Fresh lemonade with a bright citrus taste and light sweetness.", Category = "Drink", Price = 3.49M },
            new MenuItem { MenuItemID = 74, RestaurantID = 3, Name = "Italian Soda", Description = "Sparkling soda flavored with fruit syrup and served over ice.", Category = "Drink", Price = 3.99M },
            new MenuItem { MenuItemID = 75, RestaurantID = 3, Name = "Hot Tea", Description = "Hot tea brewed to order with your choice of classic flavors.", Category = "Drink", Price = 2.49M }
        );

        context.SaveChanges();

        if (!context.Reviews.Any())
        {
        var reviewTemplates = new List<(int Score, string Text)>
        {
            (5, "Absolutely delicious. The flavors were spot on and everything tasted fresh."),
            (4, "A very solid menu item. It delivers exactly what you expect and is consistently satisfying."),
            (3, "Good overall, but it didn’t completely stand out compared to other items on the menu."),
            (5, "One of the best things on the menu. I would order this again without hesitation."),
            (4, "Well-balanced flavors and a generous portion size make this an easy recommendation."),
            (3, "Decent and enjoyable, though it could use a little more seasoning or variety."),
            (5, "Outstanding quality and presentation. You can tell care went into making this."),
            (4, "A dependable choice that hits all the right notes without being overcomplicated."),
            (2, "Not bad, but it wasn’t really my favorite. I’d try something else next time."),
            (5, "Fantastic from start to finish. Great taste, great texture, and very memorable.")
        };

            var allMenuItems = context.MenuItems
                .OrderBy(m => m.MenuItemID)
                .ToList();

            int reviewIndex = 0;

            foreach (var item in allMenuItems)
            {
                item.Reviews = new List<Review>()
                {
                    new Review
                    {
                        Score = reviewTemplates[reviewIndex % reviewTemplates.Count].Score,
                        ReviewText = $"{reviewTemplates[reviewIndex % reviewTemplates.Count].Text} ({item.Name})"
                    },
                    new Review
                    {
                        Score = reviewTemplates[(reviewIndex + 1) % reviewTemplates.Count].Score,
                        ReviewText = $"{reviewTemplates[(reviewIndex + 1) % reviewTemplates.Count].Text} ({item.Name})"
                    }
                };

                reviewIndex += 2;
            }

            context.SaveChanges();
        }
    }
}
