Console.WriteLine("Please inter Price");
double Price = Convert.ToDouble(Console.ReadLine());
double discount=0;
if (Price >= 500)
{
    discount = Price * 0.20;
}
else if (Price >= 300 && Price <= 499)
{
    discount = Price * 0.10;
}
else if (Price<300)
{
    discount=0;
}
double finalPrice = Price - discount;
Console.WriteLine($"Final Price = {finalPrice}");

