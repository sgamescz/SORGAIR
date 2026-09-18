
using System.Windows;
using System;
using System.Threading;

using MahApps.Metro.Controls;

using WpfApp6.Model;
using System.IO;
using NAudio;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using MahApps.Metro.Controls.Dialogs;
using System.Threading;
using System.Threading.Tasks;
using SORGAIR.Properties.Lang;
using System.Globalization;

using WpfApp6.Helper;
namespace SORGAIR
{
    /// <summary>
    /// Interakèní logika pro languageselector.xaml
    /// </summary>
    public partial class languageselector : MetroWindow
    {

        private MODEL_ViewModel VM => this.DataContext as MODEL_ViewModel;


        public languageselector()
        {
            this.DataContext = new MODEL_ViewModel();
            var langcode = SORGAIR.Properties.Settings.Default.Languagecode;
            Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(langcode);

            InitializeComponent();
            InitializeDatabase();


            if (System.IO.Directory.Exists("autoupdate"))
            {
                if (System.IO.Directory.Exists("_autoupdate"))
                {
                    Directory.Delete("_autoupdate", true);
                }
                Directory.Move("autoupdate", "_autoupdate");
            }


            if (System.IO.File.Exists(@"sorgair.zip"))
            {

                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_autoupdate\\autoupdate.exe");

                System.Diagnostics.Process.Start("_autoupdate\\autoupdate.exe");
                System.Environment.Exit(0); 

            }


        }

        private async void InitializeDatabase()
        {
            await VM.SQL_OPENCONNECTION("SORG");

            try
            {
                VM.SQL_READSORGDATA("select hodnota from nastaveni where polozka='pozadi'", "pozadi");
                VM.typpozadi = VM.SQL_READSORGDATA("select hodnota from nastaveni where polozka='pozadi'", "");
                DebugLogger.Log(DebugCategory.GENERAL, VM.typpozadi);
                DebugLogger.Log(DebugCategory.GENERAL, "xx");

                VM.SQL_READSORGDATA("select hodnota from nastaveni where polozka='popredi' ", "popredi");
            }
            catch (Exception ex)
            {
                DebugLogger.Log(DebugCategory.GENERAL, $"Chyba pøi ètení z databáze: {ex.Message}");
                MessageBox.Show($"Nepodaøilo se naèíst nastavení z databáze:\n{ex.Message}", 
                    "Chyba", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                VM.SQL_CLOSECONNECTION("SORG");
            }
        }


       


        private async void nacti_core(string jazyk)
        {
            SORGAIR.Properties.Settings.Default.Languagecode = jazyk;
            SORGAIR.Properties.Settings.Default.Save();
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(jazyk);
            var currentWindow = this;

            var controller = await currentWindow.ShowProgressAsync("SORG AIR", Lang.home_load_caption);
            controller.SetProgress(0.2);
            await Task.Delay(1000);
            controller.SetProgress(0.4);
            await Task.Delay(1000);
            MetroWindow f2 = new WpfApp6.Core();
            controller.SetProgress(0.6);
            controller.SetMessage(Lang.home_load_complete);
            await Task.Delay(500);
            controller.CloseAsync();
            await Task.Delay(500);
            all.Visibility = Visibility.Collapsed;
            f2.Show(); // Shows Form2
            this.Close();
            await Task.Delay(100);
            this.Close();
        }


        private void lang_cze(object sender, RoutedEventArgs e)
        {
            nacti_core("cs-CZ");

        }

        private void lang_svk(object sender, RoutedEventArgs e)
        {
            nacti_core("sk-SK");

        }

        private void lang_eng(object sender, RoutedEventArgs e)
        {
            nacti_core("en-US");
        }

        private void lang_ger(object sender, RoutedEventArgs e)
        {
            nacti_core("de-DE");

        }

        private void lang_hun(object sender, RoutedEventArgs e)
        {
            nacti_core("hu-HU");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MODEL_ViewModel existingViewModel = this.DataContext as MODEL_ViewModel;  // Pøedpokládá, že DataContext hlavního okna je MODEL_ViewModel
            exres newExresWindow = new exres(existingViewModel);
            newExresWindow.Show();
        }
    }
}
