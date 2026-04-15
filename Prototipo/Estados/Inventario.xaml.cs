using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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

namespace Prototipo.Estados
{
    /// <summary>
    /// Lógica de interacción para Inventario.xaml
    /// </summary>
    public partial class Inventario : Window
    {
        public Inventario()
        {
            InitializeComponent();
            ObtenerDatos();
        }

        private void ObtenerDatos()
        {
            SerialNumberText.Text = Environment.MachineName;  // no número de serie real
            ModeloMarcaText.Text = $"{Environment.OSVersion}";
            RamText.Text = ObtenerMemoria();
            DiscosText.Text = ObtenerDiscos();
            PerifericosText.Text = "Información limitada";
        }

        
        private string ObtenerMemoria()
        {
            try
            {
                // Usa “Working Set” del proceso para tener una idea de memoria usada
                using PerformanceCounter pc = new PerformanceCounter("Memory", "Available Bytes");
                float availableBytes = pc.NextValue();
                double availableGB = availableBytes / (1024.0 * 1024 * 1024);
                return $"Disponible: {availableGB:F2} GB";
            }
            catch
            {
                return "No disponible";
            }
        }

        private string ObtenerDiscos()
        {
            try
            {
                return string.Join(Environment.NewLine,
                    DriveInfo.GetDrives()
                    .Where(d => d.IsReady)
                    .Select(d => $"{d.Name} = {Math.Round(d.TotalSize / (1024.0 * 1024 * 1024), 2)} GB ({d.DriveType})"));
            }
            catch
            {
                return "No disponible";
            }
        }


        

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