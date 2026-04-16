using System;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CalcolatriceWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool numCalcolato = false;
        double ultimoNumero = 0;
        double valore = 0;
        Cronologia miaCronologia = new Cronologia();
        public MainWindow()
        {
            InitializeComponent();
            AssegnaEventi();
        }

        private void AssegnaEventi()
        {
            // Assegniamo i numeri (0-9) e la virgola
            btn_0.Click += Numero_Click; btn_1.Click += Numero_Click;
            btn_2.Click += Numero_Click; btn_3.Click += Numero_Click;
            btn_4.Click += Numero_Click; btn_5.Click += Numero_Click;
            btn_6.Click += Numero_Click; btn_7.Click += Numero_Click;
            btn_8.Click += Numero_Click; btn_9.Click += Numero_Click;
            btn_virgola.Click += Numero_Click;

            // Operazioni
            btn_somma.Click += Operazione_Click;
            btn_sottrai.Click += Operazione_Click;
            btn_moltiplica.Click += Operazione_Click;
            btn_dividi.Click += Operazione_Click;
            btn_percent.Click += Percentuale_Click;
            btn_del.Click += Del_Click;
            btn_inverti.Click += InvertiSegno_Click;
            btn_reset.Click += (s, e) => reset();

            //// Azioni speciali
            btn_uguale.Click += (s, e) => Calcola();
            btn_history.Click += (s, e) => Cronologia_Click(s, e);
        }

        private void Cronologia_Click(object sender, RoutedEventArgs e)
        {
            // Recuperiamo il testo della cronologia
            string contenuto = miaCronologia.Visualizza();

            // Mostriamo il messaggio con la cronologia e chiediamo se vuole salvare
            MessageBoxResult result = MessageBox.Show(
                contenuto + "\n\nVuoi salvare questa cronologia su un file .txt?",
                "Cronologia Operazioni",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            // Se l'utente clicca SI, eseguiamo il salvataggio
            if (result == MessageBoxResult.Yes)
            {
                miaCronologia.SalvaSuFile();
            }
        }

        private void InvertiSegno_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string testoCodificato = txt_display.Text.Replace(",", ".");

                // Verifichiamo se il testo è un numero singolo valido
                // TryParse con InvariantCulture gestisce correttamente i segni e i punti decimali
                if (double.TryParse(testoCodificato, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double numero))
                {
                    // Se è 0, non facciamo nulla (evitiamo -0)
                    if (numero == 0) return;

                    // Invertiamo il segno
                    double risultato = numero * -1;

                    // Aggiorniamo il display riportando la virgola per l'utente
                    txt_display.Text = risultato.ToString().Replace(".", ",");
                }
                // Se TryParse fallisce, significa che c'è un'espressione (es. "10+5") 
                // o il display è vuoto, quindi il tasto non farà nulla come richiesto.
            }
            catch
            {
                // Gestione errore silenziosa per non interrompere l'app
            }
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            if (txt_display.Text.Length > 0)
            {
                txt_display.Text = txt_display.Text.Substring(0, txt_display.Text.Length - 1);
                if (txt_display.Text == "") txt_display.Text = "0";
            }
        }

        private void Percentuale_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Se il display non è vuoto e non è solo un operatore
                if (!string.IsNullOrEmpty(txt_display.Text) && double.TryParse(txt_display.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double n))
                {
                    double risultato = n / 100;
                    txt_display.Text = risultato.ToString().Replace(".", ",");
                    numCalcolato = true; // Così se premi un numero dopo, ricomincia da zero
                }
            }
            catch { }
        }

        private void Numero_Click(object sender, RoutedEventArgs e)
        {
            string valore = (sender as Button).Content.ToString();

            if (txt_display.Text == "0" || numCalcolato)
            {
                txt_display.Text = valore;
                numCalcolato = false;
            }
            else
            {
                txt_display.Text += valore;
            }
        }

        private void Operazione_Click(object sender, RoutedEventArgs e)
        {
            string valore = (sender as Button).Content.ToString();
            

            if (numCalcolato)
            {
                numCalcolato = false;
                txt_display.Text += valore;
            }
            else
            {
                txt_display.Text += valore;
            }

        }

        private void Calcola()
        {
            try
            {
                string espressioneOriginale = txt_display.Text; // Salviamo l'espressione originale per la cronologia
                string espressione = espressioneOriginale;

                // Sostituiamo la virgola con il punto e i simboli grafici 
                // con quelli matematici standard se necessario
                espressione = espressione.Replace(",", ".");
                espressione = espressione.Replace("×", "*"); // Se il tuo tasto moltiplica usa 'X'
                espressione = espressione.Replace("÷", "/"); // Se il tuo tasto dividi usa ':'

                // Utilizziamo DataTable.Compute per valutare l'espressione stringa
                DataTable dt = new DataTable();
                var risultatoRaw = dt.Compute(espressione, "");
                string risultatoFinale = risultatoRaw.ToString().Replace(".", ",");

                // --- SALVATAGGIO NELLA CRONOLOGIA ---
                miaCronologia.Aggiungi(espressioneOriginale, risultatoFinale);

                // Mostriamo il risultato nel display
                txt_display.Text = risultatoFinale;
                numCalcolato = true;
            }
            catch (Exception)
            {
                // In caso di errore (es. divisione per zero o sintassi errata)
                MessageBox.Show("Espressione non valida", "Errore", MessageBoxButton.OK, MessageBoxImage.Error);
                reset();
            }
        }

        public void reset()
        {
            ultimoNumero = 0;
            txt_display.Text = "0";
        }

    }
}