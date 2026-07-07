using System;

public class Card
{
    public string PAN { get; set; }
    public string PIN { get; set; }
    public string CVC { get; set; }
    public string ExpireDate { get; set; }
    public decimal Balance { get; set; }
    public Card()
    {
        Random rand = new Random();
        PAN = "";
        for (int i = 0; i < 4; i++)
        {
            PAN += rand.Next(1000, 10000);
        }
        PIN = rand.Next(1000, 10000).ToString();
        CVC = rand.Next(100, 1000).ToString();
        Console.WriteLine($"Pan: {PAN}");
        Console.WriteLine($"Pin: {PIN}");
        Console.WriteLine($"Cvc: {CVC}");
        int month = rand.Next(1, 13);
        int year = rand.Next(26, 36);
        ExpireDate = $"{month}/{year}";
        Balance = 100m;
    }
}