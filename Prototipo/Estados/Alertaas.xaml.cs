using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Mail;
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
    /// Lógica de interacción para Alertaas.xaml
    /// </summary>
    public partial class Alertaas : Window
    {
        private DispatcherTimer timer;
        private ObservableCollection<Alerta> alertas;

        private PerformanceCounter cpuCounter;
        private PerformanceCounter ramCounter;

        private Random rand = new Random();

        private const float UMBRAL_CPU = 80;
        private const float UMBRAL_RAM = 90;
        private const float UMBRAL_TEMP = 75;  // Temperatura crítica °C

        private const double MAX_BAR_WIDTH = 350;

        private DateTime ultimoCorreoCpu = DateTime.MinValue;
        private DateTime ultimoCorreoRam = DateTime.MinValue;
        private DateTime ultimoCorreoTemp = DateTime.MinValue;

        public Alertaas()
        {
            InitializeComponent();

            alertas = new ObservableCollection<Alerta>();
            AlertasList.ItemsSource = alertas;

            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            ramCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");

            cpuCounter.NextValue();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(5);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            float cpuUsage = cpuCounter.NextValue();
            float ramUsage = ramCounter.NextValue();
            float tempCpu = ObtenerTemperaturaCPU();

            // CPU
            CpuAlertBar.Width = (cpuUsage / 100.0) * MAX_BAR_WIDTH;
            if (cpuUsage > UMBRAL_CPU)
            {
                CpuAlertBar.Fill = System.Windows.Media.Brushes.Red;
                CpuAlertLabel.Text = $"CPU Alerta: {cpuUsage:F1}% (Crítico)";
                RegistrarAlerta("CPU", $"Uso de CPU crítico: {cpuUsage:F1}%");
                EnviarCorreoAlerta("CPU", $"Uso de CPU crítico detectado: {cpuUsage:F1}%");
            }
            else
            {
                CpuAlertBar.Fill = System.Windows.Media.Brushes.LimeGreen;
                CpuAlertLabel.Text = $"CPU Alerta: {cpuUsage:F1}% (Normal)";
            }

            // RAM
            RamAlertBar.Width = (ramUsage / 100.0) * MAX_BAR_WIDTH;
            if (ramUsage > UMBRAL_RAM)
            {
                RamAlertBar.Fill = System.Windows.Media.Brushes.Red;
                RamAlertLabel.Text = $"RAM Alerta: {ramUsage:F1}% (Crítico)";
                RegistrarAlerta("RAM", $"Uso de RAM crítico: {ramUsage:F1}%");
                EnviarCorreoAlerta("RAM", $"Uso de RAM crítico detectado: {ramUsage:F1}%");
            }
            else
            {
                RamAlertBar.Fill = System.Windows.Media.Brushes.Orange;
                RamAlertLabel.Text = $"RAM Alerta: {ramUsage:F1}% (Normal)";
            }

            // Temperatura simulada
            double porcentajeTemp = tempCpu / 100.0;
            TempAlertBar.Width = porcentajeTemp * MAX_BAR_WIDTH;

            if (tempCpu > UMBRAL_TEMP)
            {
                TempAlertBar.Fill = System.Windows.Media.Brushes.Red;
                TempAlertLabel.Text = $"Temperatura CPU: {tempCpu:F1}°C (Crítico)";
                RegistrarAlerta("Temperatura", $"Temperatura CPU crítica: {tempCpu:F1}°C");
                EnviarCorreoAlerta("Temperatura", $"Temperatura CPU crítica detectada: {tempCpu:F1}°C");
            }
            else
            {
                TempAlertBar.Fill = System.Windows.Media.Brushes.LightBlue;
                TempAlertLabel.Text = $"Temperatura CPU: {tempCpu:F1}°C (Normal)";
            }
        }

        // Temperatura simulada, sin hardware ni WMI
        private float ObtenerTemperaturaCPU()
        {
            return 35 + (float)(rand.NextDouble() * 50);
        }

        private void RegistrarAlerta(string tipo, string mensaje)
        {
            if (alertas.Count > 0)
            {
                var last = alertas[alertas.Count - 1];
                if (last.Tipo == tipo && last.Mensaje == mensaje) return;
            }
            alertas.Add(new Alerta
            {
                Fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Tipo = tipo,
                Mensaje = mensaje
            });

            if (alertas.Count > 20) alertas.RemoveAt(0);
        }

        private void EnviarCorreoAlerta(string tipo, string mensaje)
        {
            DateTime ahora = DateTime.Now;
            bool puedeEnviar = tipo switch
            {
                "CPU" => (ahora - ultimoCorreoCpu).TotalMinutes > 10,
                "RAM" => (ahora - ultimoCorreoRam).TotalMinutes > 10,
                "Temperatura" => (ahora - ultimoCorreoTemp).TotalMinutes > 10,
                _ => false
            };

            if (!puedeEnviar) return;

            try
            {
                // Configura aquí tu email y contraseña
                string fromEmail = "tuemail@gmail.com";
                string fromPassword = "tu_contraseña";
                string toEmail = "destino@gmail.com";

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromEmail);
                mail.To.Add(toEmail);
                mail.Subject = $"Alerta crítica: {tipo}";
                mail.Body = $"Se ha detectado una alerta crítica en {tipo}:\n\n{mensaje}\n\nHora: {DateTime.Now}";

                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(fromEmail, fromPassword),
                    EnableSsl = true
                };

                smtpClient.Send(mail);

                switch (tipo)
                {
                    case "CPU": ultimoCorreoCpu = ahora; break;
                    case "RAM": ultimoCorreoRam = ahora; break;
                    case "Temperatura": ultimoCorreoTemp = ahora; break;
                }
            }
            catch (Exception ex)
            {
                // Puedes loguear o manejar errores aquí
                Debug.WriteLine($"Error enviando correo: {ex.Message}");
            }
        }

        private void BtnMinimizar_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Clase para las alertas en la lista
        public class Alerta
        {
            public string Fecha { get; set; }
            public string Tipo { get; set; }
            public string Mensaje { get; set; }
        }
    }
}