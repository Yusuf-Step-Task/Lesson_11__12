class Program
{
    static void Main()
        {
            Console.WriteLine("Yusuf Banka Xosgelmisiniz.");
            Console.WriteLine("Melumat daxil edin .");
            Console.WriteLine("Enter the Info .");//Ba ba ba Ingilsh ce daxgirdir da bu oghlan 
            User[] users = new User[5]
            {//Bu qisimde birini m,en yaratdim sora ai a dedimki bunlari coxalt 5 dene ele qaytar copy vur deyisdir de ola blerdi ama kart mrlumaltrini v.s her seyi deyisdirmeli olajaqdim buda hem vaxt itkisiidi de ai ile hell eledim 
        new User("Kamran", "Kerimzade",
            new Card
            {
                PAN = "1234567812345678",
                PIN = "1234",
                CVC = "123",
                ExpireDate = "06/28",
                Balance = 500m
            }),

        new User("Amil", "Eyvazli",
            new Card
            {
                PAN = "2345678923456789",
                PIN = "2345",
                CVC = "234",
                ExpireDate = "07/29",
                Balance = 750m
            }),

        new User("Ismayil", "Memmedli",
            new Card
            {
                PAN = "3456789034567890",
                PIN = "3456",
                CVC = "345",
                ExpireDate = "08/30",
                Balance = 1000m
            }),

        new User("Cavid", "Ibadzade",
            new Card
            {
                PAN = "4567890145678901",
                PIN = "4567",
                CVC = "456",
                ExpireDate = "09/31",
                Balance = 1250m
            }),

        new User("Ilham", "Namazov",
            new Card
            {
                PAN = "5678901256789012",
                PIN = "5678",
                CVC = "567",
                ExpireDate = "10/32",
                Balance = 1500m
            })
            };
            ATM atm = new ATM(users);
            atm.Start();
        }
    }