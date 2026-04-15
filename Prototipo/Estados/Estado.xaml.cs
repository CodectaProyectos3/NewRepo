using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Prototipo.Estados
{
    public partial class Estado : Window
    {
        private PerformanceCounter cpuCounter;
        private PerformanceCounter ramCounter;
        private Random rnd = new Random();

        // Perímetro del círculo = 2 * PI * radio (radio aprox 78)
        private const double CirclePerimeter = 2 * Math.PI * 78;

        public Estado()
        {
            InitializeComponent();
            InicializarContadores();
            IniciarActualizacionAsync();
        }

        private void InicializarContadores()
        {
            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            ramCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");
        }

        private async void IniciarActualizacionAsync()
        {
            while (true)
            {
                try
                {
                    float cpuUso = cpuCounter.NextValue();
                    CpuPctText.Text = $"{cpuUso:F0}%";
                    CpuTempText.Text = $"{rnd.Next(40, 70)} °C";
                    ActualizarProgreso(CpuCircleProgress, cpuUso);

                    float ramUso = ramCounter.NextValue();
                    RamPctText.Text = $"{ramUso:F0}%";
                    RamDetailText.Text = $"{(ramUso / 100.0 * 16):F1} GB / 16 GB"; // Ajustá la RAM total aquí
                    ActualizarProgreso(RamCircleProgress, ramUso);

                    int gpuUso = rnd.Next(0, 100);
                    GpuPctText.Text = $"{gpuUso}%";
                    GpuTempText.Text = $"{rnd.Next(40, 65)} °C";
                    ActualizarProgreso(GpuCircleProgress, gpuUso);

                    FechaHoraText.Text = DateTime.Now.ToString("HH:mm:ss - dd MMM yyyy");
                }
                catch
                {
                    // Ignorar errores para evitar crash
                }

                await Task.Delay(1000);
            }
        }

        private void ActualizarProgreso(Ellipse circle, float porcentaje)
        {
            double progressLength = (porcentaje / 100.0) * CirclePerimeter;
            double remainder = CirclePerimeter - progressLength;
            circle.StrokeDashArray = new DoubleCollection() { progressLength, remainder };
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BtnPeque_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }
    }
}

