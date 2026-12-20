
using System.Collections.Generic;

namespace LibraryManagement_System.Models
{
    public static class BookPricing
    {
        private static readonly Dictionary<string, decimal> Prices =
            new Dictionary<string, decimal>
        {
            { "9780141439518", 8.50m },
            { "9780141441146", 9.00m },
            { "9780140439083", 10.00m },
            { "9780062073501", 11.50m },
            { "9780547928227", 12.00m },
            { "9780141439761", 8.00m },
            { "9780553296983", 9.50m },
            { "9780393317558", 14.00m },
            { "9780451524935", 10.00m },
            { "9780441172719", 13.50m },
            { "9780141321004", 8.50m },
            { "9780140449068", 9.00m },
            { "9780486282114", 9.50m },
            { "9780141439846", 10.50m },
            { "9780743273565", 8.00m },
            { "9780147514011", 9.00m },
            { "9780735211292", 15.00m },
            { "9780671027032", 12.50m },
            { "9780316548182", 14.00m },
            { "9781451648546", 16.00m }
        };

        public static decimal GetPrice(string isbn)
        {
            decimal price;

            if (Prices.TryGetValue(isbn, out price))
                return price;

            return 0m;
        }
    }
}
