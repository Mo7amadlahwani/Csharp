using System.Reflection;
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

namespace Telhai.CS.Csharp.Events
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            GetColors();
        }

        public void GetColors()
        {
            PropertyInfo[] colorsProps =
                typeof(Colors).GetProperties(BindingFlags.Public | BindingFlags.Static);
            PropertyInfo firstColor = colorsProps[0];
            object obj = firstColor.GetValue(null);
            if (obj is Color color)
            {
                // USE color
            }

            var colors = colorsProps.Select(p => new
            {
                Name = p.Name,
                Brush = new SolidColorBrush((Color)p.GetValue(null))
            }).OrderBy(c => c.Name).ToList();

            this.lstColors.ItemsSource = colors;
        }
    }
}