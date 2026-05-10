using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_3._4
{
    public enum Sizes
    {
        small,
        medium,
        large
    }
    public enum Tempurature
    {
        hot,
        iced
    }

    public abstract class Beverage
    {
        private static int lastOrderNumber = 0;
        public int OrderNumber { get; private set; }
        public Sizes BevSize { get; set; }
        public Tempurature Temp {  get; set; }
        public Beverage()
        {
            OrderNumber = ++lastOrderNumber;
        }
    }

    public enum Strength
    {
        none,
        light = 1,
        medium,
        dark
    }
    public enum Cream
    {
        none,
        milk = 1,
        cream,
        halfAndHalf
    }
    public enum Sweetner
    {
        none,
        oneSuger = 1,
        twoSuger,
        threeSugar,
        fourSugar 
    }
    public class Coffee: Beverage
    {
        public Strength Roast {  get; set; }
        public Cream Milk { get; set; }
        public Sweetner Sweetness { get; set; }

    }

    internal class Data
    {
        public static List<Coffee> Coffees = new List<Coffee>();
    }
}
