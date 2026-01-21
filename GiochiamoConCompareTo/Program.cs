using System;

namespace LaboratorioCompareTo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== LABORATORIO: CAPIRE IL METODO CompareTo() ===\n");

            // ---------------------------------------------------------
            // 1. CONFRONTO TRA NUMERI INTERI (La base)
            // ---------------------------------------------------------
            Console.WriteLine("--- 1. NUMERI INTERI ---");
            int numeroA = 5;
            int numeroB = 10;
            int numeroC = 5;

            Console.WriteLine($"Confronto {numeroA} vs {numeroB} (5 vs 10)");
            int risultato1 = numeroA.CompareTo(numeroB);
            StampaRisultato(risultato1); // Ci aspettiamo -1 (perché 5 è minore)

            Console.WriteLine($"Confronto {numeroB} vs {numeroA} (10 vs 5)");
            int risultato2 = numeroB.CompareTo(numeroA);
            StampaRisultato(risultato2); // Ci aspettiamo 1 (perché 10 è maggiore)

            Console.WriteLine($"Confronto {numeroA} vs {numeroC} (5 vs 5)");
            int risultato3 = numeroA.CompareTo(numeroC);
            StampaRisultato(risultato3); // Ci aspettiamo 0 (sono uguali)

            Console.WriteLine();

            // ---------------------------------------------------------
            // 2. CONFRONTO TRA STRINGHE (Ordine Alfabetico)
            // ---------------------------------------------------------
            Console.WriteLine("--- 2. STRINGHE (Ordine Lessicografico) ---");
            string nome1 = "Anna";
            string nome2 = "Zorro";

            // In informatica, 'A' è "minore" di 'Z' perché viene prima nell'alfabeto (e nel codice ASCII)
            Console.WriteLine($"Confronto '{nome1}' vs '{nome2}'");
            int risultatoStringhe = nome1.CompareTo(nome2);
            StampaRisultato(risultatoStringhe);

            Console.WriteLine($"Confronto '{nome2}' vs '{nome1}'");
            StampaRisultato(nome2.CompareTo(nome1));

            Console.WriteLine();

            // ---------------------------------------------------------
            // 3. CONFRONTO TRA BOOLEANI (Curiosità)
            // ---------------------------------------------------------
            Console.WriteLine("--- 3. BOOLEANI (False vs True) ---");
            bool falso = false; // Vale 0
            bool vero = true;   // Vale 1

            Console.WriteLine($"Confronto FALSE vs TRUE");
            // False viene considerato "minore" di True
            StampaRisultato(falso.CompareTo(vero));

            Console.WriteLine("\nPremi invio per chiudere...");
            Console.ReadLine();
        }

        // METODO HELPER PER SPIEGARE IL SIGNIFICATO DEL NUMERO
        // Questo metodo serve a tradurre il numero "magico" (-1, 0, 1) in parole umane
        static void StampaRisultato(int valore)
        {
            Console.Write($"   Risultato grezzo: {valore} -> ");

            if (valore < 0)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("L'oggetto di SINISTRA è PIÙ PICCOLO (viene prima)");
            }
            else if (valore > 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("L'oggetto di SINISTRA è PIÙ GRANDE (viene dopo)");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Gli oggetti sono UGUALI");
            }

            Console.ResetColor();
            Console.WriteLine("- - - - - -");
        }
    }
}