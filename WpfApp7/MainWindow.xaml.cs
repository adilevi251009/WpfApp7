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

namespace WpfApp7
{
        public partial class MainWindow : Window
        {
            public MainWindow()
            {
                InitializeComponent();
            }

            private void btnCalculate_Click(object sender, RoutedEventArgs e)
            {
                if (calArrival.SelectedDate == null || calDeparture.SelectedDate == null)
                {
                    MessageBox.Show("יש לבחור גם תאריך הגעה וגם תאריך עזיבה.", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DateTime arrival = calArrival.SelectedDate.Value;
                DateTime departure = calDeparture.SelectedDate.Value;

                if (departure <= arrival)
                {
                    MessageBox.Show("תאריך העזיבה חייב להיות אחרי תאריך ההגעה.", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int nights = (departure - arrival).Days;
                txtNights.Text = $"מספר לילות: {nights}";

                double total = 0;

                for (DateTime date = arrival; date < departure; date = date.AddDays(1))
                {
                    if (date.DayOfWeek == DayOfWeek.Saturday)
                        total += 1200;
                    else
                        total += 500;
                }

                txtPrice.Text = $"סה\"כ לתשלום: {total} ₪";
            }
        }
    }
