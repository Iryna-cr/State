# State
Ідея стану: 

поведінка об’єкта змінюється залежно від його стану.

Як працює код: 

замовлення переходить з “нового” -> “оплаченого” -> “доставленого”.
Це дозволяє уникнути купи умов у коді.

Навіщо: 

зручно змінювати поведінку без купи if.

## Код
```csharp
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
```
## Результат
![Результат виконання](sc19.png)
