using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment02
{
    internal class Search
    {
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> matchSearch = new List<Product>();
            foreach(Product product in products)
            {
                if (filter(product))
                {
                    matchSearch.Add(product);
                }
            }
            return matchSearch;
        }
    }
}
