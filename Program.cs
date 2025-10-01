namespace INF04_2023_czerwiec_consoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
                int n = 100;
                bool[] pierwsze = new bool[n + 1];
            //**********************
            //Nazwa funkcji: wypelnijTablice
            //Parametry wejściowe: brak
            //Wartość zwracana: brak
            //informacje: funkcja wypełnia tablicę wartościami true
            //Autor: bartosz Semczuk
            //**********************
            void wypelnijTablice()
                {
                for (int i = 2; i <= n; i++)
                    {
                        pierwsze[i] = true;
                    }
                }
            //**********************
            //Nazwa funkcji: sito_Eratostenesa
            //Parametry wejściowe: tablica typu bool
            //Wartość zwracana: brak
            //informacje: funkcja operuje na wprowadzonej tablicy, zapisuje w odpowiednim indeksie czy liczba jest pierwsza, wypisuje wartości spełniające warunek
            //Autor: bartosz Semczuk
            //**********************
            void sito_Eratostenesa (bool[] tablica)
                {
                    for (int i = 2; i <= Math.Sqrt(n); i++)
                    {
                        if (tablica[i])
                        {
                            for (int j = i * i; j <= n; j += i)
                            {
                                tablica[j] = false;
                            }
                        }
                    }
                    for (int i = 2; i <= n; i++)
                    {
                        if (tablica[i])
                        {
                            Console.WriteLine("Nr Indeksu: " + i + " Czy liczba pierwsza:" + tablica[i]);
                        }
                    }

                }
                
                wypelnijTablice();
                sito_Eratostenesa(pierwsze);
        }
    }
}
