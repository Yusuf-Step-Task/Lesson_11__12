using System;
public class ATM
{
    private User[] users;
    public ATM(User[] users)
    {
        this.users = users;
    }
    public void Start()
    {
        while (true)
        {
            Console.Write("Pin: ");
            string pin = Console.ReadLine();
            User User1 = null;
            for (int i = 0; i < users.Length; i++)
            {
                if (users[i].CreditCard.PIN == pin)
                {
                    User1 = users[i];
                    break;
                }
            }
            if (User1 == null)
            {
                Console.WriteLine("Error: Daxil etdiyiniz Pine uygun card tapilmadi !!!");
                continue;
            }
            Console.WriteLine($"{User1.Name} {User1.Surname} Salam ayqa");
            ShowMenu(User1);
        }
    }
    private void ShowMenu(User User1)
    {
        while (true)
        {
            Console.WriteLine("-> Yusuf Bank <-");
            Console.WriteLine("1. Show Balans");
            Console.WriteLine("2. Mexaric");
            Console.WriteLine("3. Medaxil carddan carda ");
            Console.WriteLine("4. Exit");
            Console.Write("Secim: ");
            int choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    ShowBalance(User1);
                    break;
                case 2:
                    Mexarix(User1);
                    break;
                case 3:
                    Medaxil(User1);
                    break;
                case 4:
                    return;
                default:
                    Console.WriteLine("Error: Yanlis secim !!!");
                    break;
            }
        }
    }
    private void ShowBalance(User user)
    {
        Console.WriteLine($"Balans: {user.CreditCard.Balance} $");//bu $ mennen basqa hec kim qoymuyubdu .
    }
    private void Mexarix(User user)
    {
        Console.WriteLine("1. 10 AZN");
        Console.WriteLine("2. 20 AZN");
        Console.WriteLine("3. 50 AZN");
        Console.WriteLine("4. 100 AZN");
        Console.WriteLine("5. Diger");
        Console.Write("Secim: ");
        int choice = Convert.ToInt32(Console.ReadLine());
        decimal Money = 0;
        switch (choice)
        {
            case 1:
                Money = 10;
                break;
            case 2:
                Money = 20;
                break;
            case 3:
                Money = 50;
                break;
            case 4:
                Money = 100;
                break;

            case 5:
                Console.Write("Enter the money ayqa: ");//englis please
                Money = Convert.ToDecimal(Console.ReadLine());
                break;
            default:
                Console.WriteLine("Error: Yanlis secim !!!");
                return;
        }
        try
        {
            if (Money > user.CreditCard.Balance)
                throw new Exception("Error: Balance yeterli deyil kasib sbsdbsdbcsghdbcsj");//mirtdasmasaq olmazda 

            ///--------------------------
            user.CreditCard.Balance -= Money;
            Console.WriteLine($"{Money} $ Verildi.");
            Console.WriteLine($"New Balance: {user.CreditCard.Balance} $");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    private void Medaxil(User Send_Ele)
    {
        Console.Write("Pin: ");
        string NewPin = Console.ReadLine();
        User Check = null;
        for (int i = 0; i < users.Length; i++)
        {
            if (users[i].CreditCard.PIN == NewPin)
            {
                Check = users[i];
                break;
            }
        }
        if (Check == null)
        {
            Console.WriteLine("Error: This pin code Incorrecteee Italyano qaqa");
            return;
        }
        Console.Write("Enter Money: ");
        decimal Money = Convert.ToDecimal(Console.ReadLine());
        try
        {
            if (Money > Send_Ele.CreditCard.Balance)
                throw new Exception("Error: Balance catmir kasib sdnas");

            Send_Ele.CreditCard.Balance -= Money;
            Check.CreditCard.Balance += Money;
            Console.WriteLine("Money gonderildi.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}