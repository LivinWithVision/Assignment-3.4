namespace Assignment_3._4
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Data.Coffees.Add(new Coffee() { Roast = Strength.light, Milk = Cream.cream, Sweetness = Sweetner.none, BevSize = Sizes.large, Temp = Tempurature.hot});
            Application.Run(new Form1());
        }
    }
}