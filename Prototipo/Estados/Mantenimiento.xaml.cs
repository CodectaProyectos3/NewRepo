using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Prototipo.Estados
{
    /// <summary>
    /// Lógica de interacción para Mantenimiento.xaml
    /// </summary>
    public partial class Mantenimiento : Window
    {
        private ObservableCollection<string> historial;
        private DispatcherTimer timer;

        public Mantenimiento()
        {
            InitializeComponent();

            historial = new ObservableCollection<string>();
            HistorialList.ItemsSource = historial;

            // Datos iniciales (puedes cargar desde BD o archivo)
            ProximaLimpiezaTxt.Text = "Próxima limpieza interna: " + DateTime.Now.AddDays(30).ToString("dd/MM/yyyy");
            UltimoMantenimientoTxt.Text = "Fecha último mantenimiento técnico: " + DateTime.Now.AddDays(-15).ToString("dd/MM/yyyy");

            // Inicializa el timer para agregar eventos automáticos cada 10 segundos
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(10);
            timer.Tick += Timer_Tick;
            timer.Start();

            // Agregar evento inicial al historial
            AgregarEvento($"Mantenimiento inicial registrado.");
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Simular evento automático
            string maquina = ObtenerNombreMaquinaAleatoria();
            string evento = $"Intervención automática en máquina {maquina}";

            AgregarEvento(evento);
        }

        private string ObtenerNombreMaquinaAleatoria()
        {
            // Lista de máquinas ejemplo, puedes modificar
            string[] maquinas = { "A100", "B200", "C300", "D400", "E500" };
            Random rnd = new Random();
            int index = rnd.Next(maquinas.Length);
            return maquinas[index];
        }

        private void AgregarEvento(string mensaje)
        {
            string evento = $"{DateTime.Now:dd/MM/yyyy HH:mm:ss} - {mensaje}";
            historial.Add(evento);

            // Opcional: para que el ListBox se desplace automáticamente al último item
            if (HistorialList.Items.Count > 0)
            {
                HistorialList.ScrollIntoView(HistorialList.Items[HistorialList.Items.Count - 1]);
            }
        }

        private void AgregarIntervencion_Click(object sender, RoutedEventArgs e)
        {
            string texto = NuevaIntervencionText.Text.Trim();
            if (!string.IsNullOrEmpty(texto))
            {
                AgregarEvento($"Intervención manual: {texto}");
                NuevaIntervencionText.Clear();
            }
        }
        // -- Botones --
        private void BtnPeque_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void BtnCerrar_click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}