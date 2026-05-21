using System;

class Program
{
    // Costanti per la configurazione del modello
    const int N = 8;
    const int EPOCHS = 100;
    const double LEARNING_RATE = 0.1;

    // Funzione di attivazione con soglia pari a 0.5
    static int Activation(double sum)
    {
        return sum > 0.5 ? 1 : 0;
    }

    static void Main(string[] args)
    {
        // Dati di addestramento (Matrice bidimensionale in C#)
        int[,] input = new int[N, 3] {
            {0, 0, 0}, {0, 0, 1},
            {0, 1, 0}, {0, 1, 1},
            {1, 0, 0}, {1, 0, 1},
            {1, 1, 0}, {1, 1, 1}
        };

        int[] expected = new int[N];

        // Crea il dataset in base alla logica: (tempo OR sole) AND NOT stanco
        for (int i = 0; i < N; i++)
        {
            int sole = input[i, 0];
            int tempo = input[i, 1];
            int stanco = input[i, 2];

            if ((tempo == 1 && stanco == 0) || (sole == 1 && stanco == 0))
            {
                expected[i] = 1;
            }
            else
            {
                expected[i] = 0;
            }
        }

        // Pesi iniziali (impostati a 0.0) e bias
        double[] weights = new double[3] { 0.0, 0.0, 0.0 };
        double bias = 0.0;

        // Addestramento del percettrone
        for (int epoch = 0; epoch < EPOCHS; epoch++)
        {
            for (int i = 0; i < N; i++)
            {
                double sum = bias;
                for (int j = 0; j < 3; j++)
                {
                    sum += weights[j] * input[i, j];
                }

                // Predizione e calcolo dell'errore
                int output = Activation(sum);
                int error = expected[i] - output;

                // Aggiornamento dei pesi e del bias
                for (int j = 0; j < 3; j++)
                {
                    weights[j] += LEARNING_RATE * error * input[i, j];
                }
                bias += LEARNING_RATE * error;
            }
        }

        // Output dei pesi finali (formattati a 6 cifre decimali per coerenza)
        Console.WriteLine("Pesi allenati:");
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Peso {i}: {weights[i]:F6}");
        }
        Console.WriteLine($"Bias: {bias:F6}\n");

        // Test finale del percettrone
        Console.WriteLine("Test del percettrone:");
        for (int i = 0; i < N; i++)
        {
            double sum = bias;
            for (int j = 0; j < 3; j++)
            {
                sum += weights[j] * input[i, j];
            }

            int output = Activation(sum);
            Console.WriteLine($"Input [{input[i, 0]}, {input[i, 1]}, {input[i, 2]}] => Correre: {output} (Atteso: {expected[i]})");
        }
    }
}