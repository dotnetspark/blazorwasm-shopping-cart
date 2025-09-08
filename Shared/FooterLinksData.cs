using System.Collections.Generic;

namespace blazorwasm_shopping_cart.Shared
{
    public static class FooterLinksData
    {
        public static readonly Dictionary<string, string> ShopLinks = new()
        {
            { "All Products", "/products" },
            { "Categories", "/categories" },
            { "New Arrivals", "/new-arrivals" },
            { "Sale", "/sale" }
        };

        public static readonly Dictionary<string, string> SupportLinks = new()
        {
            { "Help Center", "/help" },
            { "Contact Us", "/contact" },
            { "Shipping Info", "/shipping" },
            { "Returns", "/returns" }
        };

        public static readonly Dictionary<string, string> ContactLinks = new()
        {
            { "LinkedIn", "https://www.linkedin.com/in/dotnetspark" },
            { "GitHub", "https://github.com/dotnetspark" },
            { "Minnect", "https://expert.minnect.com/@yadellopez" },
            { "Email", "mailto:yadel.lopez@eblsoftware.com" }
        };
    }
}
