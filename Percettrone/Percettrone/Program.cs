using System;
using System.IO;
using System.Globalization;

namespace PercettroneInterattivo
{
    class Program
    {
        const int FEATURES = 5;
        const double THRESHOLD = 1.5; // Soglia per attivare il percettrone

        static void Main(string[] args)
        {
            double[] weights = new double[FEATURES];
            double bias = 0.0;
            string filename = "pesi.txt";

            // Controllo ed eventuale creazione automatica del file se manca
            VerificaOCreaFile(filename);

            // 1. CARICAMENTO PESI DA FILE
            if (!CaricaPesi(filename, weights, ref bias))
            {
                Console.WriteLine("Premi un tasto per uscire...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Pesi caricati con successo!\n");

            // 2. LETTURA DEGLI INPUT DELL'UTENTE
            int[] input = new int[FEATURES];
            Console.WriteLine("Inserisci i dati:");

            input[0] = LeggiInput("Artista famoso? (1=Si, 0=No): ");
            input[1] = LeggiInput("Bel meteo? (1=Si, 0=No): ");
            input[2] = LeggiInput("Amici presenti? (1=Si, 0=No): ");
            input[3] = LeggiInput("Cibo? (1=Si, 0=No): ");
            input[4] = LeggiInput("Alcol disponibile? (1=Si, 0=No): ");

            // 3. CALCOLO DELLA PREVISIONE E RISULTATO
            int decisione = Prevedi(weights, bias, input);

            if (decisione == 1)
            {
                Console.WriteLine("\nVai al concerto!");
            }
            else
            {
                Console.WriteLine("\nResta a casa!");
            }

            Console.WriteLine("\nPremi un tasto per uscire...");
            Console.ReadKey();
        }

        // Se il file non esiste, lo crea in automatico con i valori della traccia
        static void VerificaOCreaFile(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine($"[AVVISO] Il file '{filename}' non è stato trovato.");
                Console.WriteLine("Lo sto creando automaticamente nella cartella corretta...\n");

                string contenuto = "Peso 1: 0.7\n" +
                                   "Peso 2: 0.6\n" +
                                   "Peso 3: 0.5\n" +
                                   "Peso 4: 0.3\n" +
                                   "Peso 5: 0.4\n" +
                                   "Bias: 0.0";

                File.WriteAllText(filename, contenuto);
            }
        }

        // Funzione per leggere il file di testo
        static bool CaricaPesi(string filename, double[] weights, ref double bias)
        {
            try
            {
                string[] lines = File.ReadAllLines(filename);

                if (lines.Length < FEATURES + 1)
                {
                    Console.WriteLine("Errore: Il file non contiene abbastanza righe.");
                    return false;
                }

                // Estrae i numeri dalle stringhe "Peso X: 0.7"
                for (int i = 0; i < FEATURES; i++)
                {
                    string[] parti = lines[i].Split(':');
                    weights[i] = double.Parse(parti[1].Trim(), CultureInfo.InvariantCulture);
                }

                // Estrae il Bias da "Bias: 0.0"
                string[] partiBias = lines[FEATURES].Split(':');
                bias = double.Parse(partiBias[1].Trim(), CultureInfo.InvariantCulture);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Errore durante la lettura del file '{filename}': {ex.Message}");
                return false;
            }
        }

        static int Activation(double x)
        {
            if (x > THRESHOLD) return 1;
            else return 0;
        }

        static int Prevedi(double[] weights, double bias, int[] input)
        {
            double somma = bias;
            for (int i = 0; i < FEATURES; i++)
            {
                somma += input[i] * weights[i];
            }
            return Activation(somma);
        }

        // Chiede l'input
        static int LeggiInput(string messaggio)
        {
            Console.Write(messaggio);
            int valore;
            while (!int.TryParse(Console.ReadLine(), out valore) || (valore != 0 && valore != 1))
            {
                Console.Write("Errore. Inserisci solo 1 o 0: ");
            }
            return valore;
        }
    }
}