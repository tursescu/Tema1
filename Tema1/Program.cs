namespace Tema1
{
    class Program
    {
        static void Main()
        {
            double tarif;
            int nrh;
            double salariu;
            Console.Write("Introduceti tariful pe ora:");
            string tarifCaString=Console.ReadLine();
            while (!double.TryParse(tarifCaString, out tarif))
            {
                Console.WriteLine("Eroare: Va rugam introduceti un numar valid pentru tarif!");
                Console.Write("Introduceti tariful pe ora: ");
                tarifCaString = Console.ReadLine();
            }
            Console.Write("Introduceti numarul de ore lucrate:");
            string nrhCaString=Console.ReadLine();
            while (!int.TryParse(nrhCaString, out nrh))
            {
                Console.WriteLine("Eroare: Va rugam introduceti un numar intreg valid pentru ore!");
                Console.Write("Introduceti numarul de ore lucrate: ");
                nrhCaString = Console.ReadLine();
            }
            salariu =tarif*nrh;
            Console.WriteLine();
            Console.WriteLine($"Salariul este: {salariu}lei");
            Console.WriteLine();
            if (salariu > 3000)
            {
                Console.Write($"Salariul mare");
            }
            else
            {
                Console.Write($"Ati lucrat prea putine ore pentru a avea un salariu mare!");
            }
        }
    }
}