using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IAnimal
{
    internal class Program
    {
           static void Main(string[] args)
    {
        Cat cat = new Cat();
        cat.Breed = "Британская";
        cat.Age = 4;
        cat.Weight = 4.5;
        cat.Gender = "Самец";

        Dog dog = new Dog();
        Parrot parrot = new Parrot();

        cat.Voice();
        Console.WriteLine($"Осталось жизней: {cat.Lives()}");
        cat.DailyFoodWater();
        Console.WriteLine();

        dog.Voice();
        Console.WriteLine();
        parrot.Voice();


    }
}
interface IAnimal
{
    void Voice();
}
class Cat : IAnimal
{
    public string Breed;
    public int Age;
    public double Weight;
    public string Gender;

    public void Voice()
    {
        Console.WriteLine("Мяу-мяу");
    }

    public int Lives()
    {
        int maxLives = 9;
        int usedLives = Age / 2;
        int a = maxLives - usedLives;
        return a > 0 ? a : 0;
    }

    public void DailyFoodWater()
    {
        double dryFood = Weight * 0.03;
        double wetFood = Weight * 0.05;
        double water = Weight * 0.06;

        if (Age < 2)
        {
            dryFood = dryFood * 1.2;
            wetFood = wetFood * 1.2;
        }
        else if (Age > 8)
        {
            dryFood = dryFood * 0.8;
            wetFood = wetFood * 0.8;
        }

        Console.WriteLine($"Сухой корм: {dryFood} кг");
        Console.WriteLine($"Влажный корм: {wetFood} кг");
        Console.WriteLine($"Вода: {water} л");
    }
}
class Dog : IAnimal
{
    public void Voice()
    {
        Console.WriteLine("Гав-гав");
    }
}
class Parrot : IAnimal
{
    public void Voice()
    {
        Console.WriteLine("Говорит: Привет!");
    }
} 
            
        
    
}
