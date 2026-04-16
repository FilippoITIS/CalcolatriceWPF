using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalcolatriceWPF
{
    internal class Cronologia
    {
        // Queue per memorizzare le operazioni (stringhe)
        private Queue<string> operazioni = new Queue<string>();

        // Aggiunge un'operazione alla cronologia
        public void Aggiungi(string operazione, string risultato)
        {
            operazioni.Enqueue($"{operazione} = {risultato}");
        }

        // Restituisce tutta la cronologia formattata come stringa
        public string Visualizza()
        {
            if (operazioni.Count == 0)
                return "Cronologia vuota.";

            StringBuilder sb = new StringBuilder();
            foreach (var op in operazioni)
            {
                sb.AppendLine(op);
            }
            return sb.ToString();
        }

        // Metodo per convertire la Queue in ArrayList e salvare su file
        public void SalvaSuFile()
        {
            try
            {
                // 1. Copiamo il contenuto della Queue in un ArrayList
                ArrayList listaPerFile = new ArrayList();
                foreach (var op in operazioni)
                {
                    listaPerFile.Add(op);
                }

                // 2. Definiamo il percorso (nella cartella dell'eseguibile)
                string percorsoFile = @"./File/cronologia_calcolatrice.txt";

                // 3. Scriviamo il contenuto dell'ArrayList sul file
                using (StreamWriter writer = new StreamWriter(percorsoFile, false)) // false per sovrascrivere o creare nuovo
                {
                    foreach (var riga in listaPerFile)
                    {
                        writer.WriteLine(riga);
                    }
                }

                System.Windows.MessageBox.Show($"Cronologia salvata con successo in:\n{percorsoFile}", "Salvataggio");
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Errore durante il salvataggio: " + ex.Message);
            }
        }

        public void Resetta() => operazioni.Clear();
    }
}
