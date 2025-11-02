using System;

class Order
{
    private string state = "нове";

    public void Next()
    {
        if (state == "нове") state = "оплачене";
        else if (state == "оплачене") state = "відправлене";
        else state = "доставлене";

        Console.WriteLine("Стан замовлення: " + state);
    }
}

class Program
{
    static void Main()
    {
        var order = new Order();
        order.Next();
        order.Next();
        order.Next();
    }
}












