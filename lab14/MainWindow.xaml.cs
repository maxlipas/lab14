using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace lab14
{
    public partial class MainWindow : Window
    {
        private Ellipse circle1, circle2;
        private DispatcherTimer timer;
        private int step = 0;
        private UdpClient udpServer;
        private bool forward = true;
        private int speed=20;

        public MainWindow()
        {
            InitializeComponent();
            Draw1();
            Draw2();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(speed);
            timer.Tick += Timer_Tick;
            udpServer = new UdpClient(5555);
            GetMessage();
        }

        private async void GetMessage()
        {
            while (true)
            {
                var result = await udpServer.ReceiveAsync();
                string message = Encoding.UTF8.GetString(result.Buffer);
                speed = int.Parse(message);
            }
        }

        private void Draw1()
        {
            circle1 = new Ellipse();
            circle1.Width = 1;
            circle1.Height = 400;
            circle1.Fill = Brushes.Red;
            circle1.Stroke = Brushes.Black;
            Canvas.SetLeft(circle1, 50);
            Canvas.SetTop(circle1, 100);
            canva.Children.Add(circle1);
        }

        private void Draw2()
        {
            circle2 = new Ellipse();
            circle2.Width = 400;
            circle2.Height = 400;
            circle2.Fill = Brushes.Blue;
            circle2.Stroke = Brushes.Black;
            Canvas.SetLeft(circle2, 500);
            Canvas.SetTop(circle2, 100);
            canva.Children.Add(circle2);
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (forward == true)
            {
                circle1.Width = 1 + step * 4;
                circle2.Height = 400 - step * 4;
            }
            else
            {
                circle1.Width = 400 - step * 4;
                circle2.Height = 1 + step * 4;
            }

            step++;

            if (step >= 100)
            {
                step = 0;
                forward = !forward;

                Brush temp = circle1.Fill;
                circle1.Fill = circle2.Fill;
                circle2.Fill = temp;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (timer.IsEnabled)
                timer.Stop();
            else
                timer.Start();
        }

        private void canva_MouseDown(object sender, MouseButtonEventArgs e)
        {
            timer.Stop();
        }
    }
}