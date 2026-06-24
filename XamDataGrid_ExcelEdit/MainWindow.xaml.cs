using Infragistics.Windows.DataPresenter;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace XamDataGrid_ExcelEdit
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ObservableCollection<TestData>? testData = null;
        public MainWindow()
        {
            InitializeComponent();

            testData = new ObservableCollection<TestData>();

            for (var i = 0; i < 100; i++)
            {
                testData.Add(new TestData { Test1 = "Test" + i, Test2 = "Test" + i, Test3 = "Test" + i, Test4 = "Test" + i });
            }

            this.DataContext = testData;
        }

        private void xamDataGrid1_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                if (e.KeyboardDevice.Modifiers == System.Windows.Input.ModifierKeys.Shift)
                {
                    xamDataGrid1.ExecuteCommand(DataPresenterCommands.CellAbove);
                }
                else
                {
                    xamDataGrid1.ExecuteCommand(DataPresenterCommands.CellBelow);
                }
                e.Handled = true;
            }
        }
    }

    public class TestData : INotifyPropertyChanged
    {
        private String? m_test1;
        public String? Test1
        {
            get { return m_test1; }
            set
            {
                m_test1 = value;
                NotifyPropertyChanged("Test1");
            }
        }

        private String? m_test2;
        public String? Test2
        {
            get { return m_test2; }
            set
            {
                m_test2 = value;
                NotifyPropertyChanged("Test2");
            }
        }

        private String? m_test3;
        public String? Test3
        {
            get { return m_test3; }
            set
            {
                m_test3 = value;
                NotifyPropertyChanged("Test3");
            }
        }

        private String? m_test4;
        public String? Test4
        {
            get { return m_test4; }
            set
            {
                m_test4 = value;
                NotifyPropertyChanged("Test4");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void NotifyPropertyChanged(String info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }
    }
}