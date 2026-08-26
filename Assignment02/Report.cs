using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment02
{
    internal class Report
    {
        public static void PrintReport(List<Product> products, Action<Product> filter)
        {
            foreach (Product product in products)
            {
                filter(product);
               
            }
      
        }

        public static List<string> TransformProducts(List<Product> products, Func<Product, string> filter)
        {
            List<string> stringList = new List<string>();
            foreach (Product product in products)
            {

                 stringList.Add(filter(product));
            }
            return stringList;
        }


        public static List<Product> FilterProducts(List<Product> products,Predicate<Product> filter )
        {
            List<Product> low = new List<Product>();
            foreach (Product product in products)
            {
                if (filter(product))
                {
                    low.Add(product);

                }
            }
            return low;


        }



    }
}
