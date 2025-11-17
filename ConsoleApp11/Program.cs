/* 
***********************************************
klasa: Produkty
opis:  Klasa reprezentuje sklep internetowy, który przechowuje ceny produktów 
       w obcej walucie oraz umożliwia przewalutowanie wybranego produktu na PLN.

pola:
    ceny – tablica przechowująca ceny produktów w walucie obcej
    liczbaProduktow – przechowuje liczbę dostępnych produktów
    waluta – informacja o aktualnej walucie (EUR lub USD)
    wynikPrzeliczenia – przechowuje wynik przewalutowanej ceny na PLN

autor: <tu wpisz swój numer zdającego / PESEL>
***********************************************
*/

using System;

class Produkty
{
    private int[] ceny;
    private int liczbaProduktow;
    private string waluta;
    private double wynikPrzeliczenia;

    public Produkty(int[] ceny, string waluta)
    {
        this.ceny = ceny;
        this.liczbaProduktow = ceny.Length;
        this.waluta = waluta;
    }

    public void WyswietlProdukty()
    {
        Console.WriteLine("Lista produktów:\n");
        for (int i = 0; i < liczbaProduktow; i++)
            Console.WriteLine($"{i + 1}: {ceny[i]} {waluta}");
    }

    public void PrzeliczNaPLN(int numer)
    {
        if (numer < 1 || numer > liczbaProduktow)
        {
            Console.WriteLine("Niepoprawny numer produktu!");
            return;
        }

        int cena = ceny[numer - 1];
        double kurs = (waluta == "EUR") ? 4.50 : 4.10;
        wynikPrzeliczenia = cena * kurs;

        Console.WriteLine($"\nCena w PLN: {wynikPrzeliczenia} PLN");
    }
}

class Program
{
    static void Main()
    {
        int[] ceny = { 120, 59, 200, 15 };
        string waluta = "EUR";

        Produkty sklep = new Produkty(ceny, waluta);

        sklep.WyswietlProdukty();

        Console.Write("\nWybierz numer produktu do przewalutowania: ");
        int wybor = int.Parse(Console.ReadLine());

        sklep.PrzeliczNaPLN(wybor);

        Console.WriteLine("\nNaciśnij dowolny klawisz, aby zakończyć...");
        Console.ReadKey();
    }
}

