using System.Windows;

namespace AstraLinuxManager
{
    public partial class InputDialog : Window
    {
        public string ResultName { get; private set; }
        public string ResultVersion { get; private set; }
        public string ResultCodename { get; private set; }

        public InputDialog()
        {
            InitializeComponent();
            Loaded += InputDialog_Loaded;
        }

        private void InputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            
            TxtName.Focus();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Введите название дистрибутива",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtName.Focus();
                return;
            }

            ResultName = TxtName.Text.Trim();
            ResultVersion = string.IsNullOrWhiteSpace(TxtVersion.Text) ? "1.0" : TxtVersion.Text.Trim();
            ResultCodename = TxtCodename.Text.Trim();

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}