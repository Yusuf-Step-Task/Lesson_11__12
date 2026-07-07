public class User
{
    public string Name;
    public string Surname;
    public Card CreditCard;
    public User(string Name, string Surname, Card CreditCard)
    {
        this.Name = Name;
        this.Surname = Surname;
        this.CreditCard = CreditCard;
    }
}