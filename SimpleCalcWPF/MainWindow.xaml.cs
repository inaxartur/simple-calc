using System.Security.RightsManagement;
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
using static SimpleCalcWPF.MainWindow;

namespace SimpleCalcWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            currentState = States.None;
        }


        // NUMS
        private void btn_1_clicked(object sender, RoutedEventArgs e)
        {
            NumbersManipulator.addValue(1, this);
        }
        private void btn_2_clicked(object sender, RoutedEventArgs e)
        {
            NumbersManipulator.addValue(2, this);
        }

        private void btn_3_clicked(object sender, RoutedEventArgs e)
        {
            NumbersManipulator.addValue(3, this);
        }

        private void btn_4_clicked(object sender, RoutedEventArgs e)
        {
            NumbersManipulator.addValue(4, this);
        }

        private void btn_5_clicked(object sender, RoutedEventArgs e)
        {
            NumbersManipulator.addValue(5, this);
        }

        private void btn_6_clicked(object sender, RoutedEventArgs e)
        {
            NumbersManipulator.addValue(6, this);
        }

        private void btn_7_clicked(object sender, RoutedEventArgs e)
        {
            NumbersManipulator.addValue(7, this);
        }

        private void btn_8_clicked(object sender, RoutedEventArgs e)
        {
            NumbersManipulator.addValue(8, this);
        }

        private void btn_9_clicked(object sender, RoutedEventArgs e)
        {
            NumbersManipulator.addValue(9, this);
        }

        private void btn_0_clicked(object sender, RoutedEventArgs e)
        {
            NumbersManipulator.addValue(0, this);
        }

        // FUNCS
        private void btn_plus_clicked(object sender, RoutedEventArgs e)
        {
            OperationsManipulator.appendOperation('+', this);
        }

        private void btn_multiply_clicked(object sender, RoutedEventArgs e)
        {
            OperationsManipulator.appendOperation('*', this);
        }

        private void btn_minus_clicked(object sender, RoutedEventArgs e)
        {
            OperationsManipulator.appendOperation('-', this);
        }

        private void btn_divide_clicked(object sender, RoutedEventArgs e)
        {
            OperationsManipulator.appendOperation('/', this);
        }

        // EQUAL
        private void btn_equal_clicked(object sender, RoutedEventArgs e)
        {
            OperationsManipulator.appendOperation('=', this);
        }

        public enum States
        {
            None,
            Add,
            Subtract,
            Multiply,
            Divide,
            Equals,
            WhileOperation
        }
        public States currentState = States.None;
    }

    public static class NumbersManipulator
    {
        public static void addValue(double value, MainWindow mainWindow)
        {
            if (mainWindow.currentState == States.None)
            {
                if(currNumberIter == 0 && value == 0)
                {
                    return;
                }
                else if (currNumberIter == 0 && value != 0)
                {
                    currNumber = value;
                    Display.appendText(value.ToString(), mainWindow);
                    ++currNumberIter;
                    return;
                }
                Display.appendText(value.ToString(), mainWindow);
                currNumber = (currNumber * 10) + value;
                ++currNumberIter;
            }
        }

        public static void appendValue(MainWindow mainWindow)
        {
            if(currNumber == 0)
            {
                Display.appendText("0", mainWindow);
            }
            Numbers.Add(currNumber);
            currNumber = 0;
            currNumberIter = 0;
        }

        public static List<double> Numbers = new List<double>();
        private static double currNumber = 0;
        private static int currNumberIter = 0;
    }

    public static class OperationsManipulator
    {
        public static void appendOperation(char operation, MainWindow mainWindow)
        {
            if (mainWindow.currentState == States.None)
            {
                switch (operation)
                {
                    case '=':
                        if (Operations.Count == 0)
                        {
                            return;
                        }
                        NumbersManipulator.appendValue(mainWindow);
                        Display.appendText(" " + operation + " ", mainWindow);
                        Calculator.CalculateResult(mainWindow);
                        mainWindow.currentState = States.WhileOperation;
                        return;
                    case '+':
                        break;
                    case '-':
                        break;
                    case '*':
                        break;
                    case '/':
                        break;
                }
                NumbersManipulator.appendValue(mainWindow);
                Display.appendText(" " + operation + " ", mainWindow);
                Operations.Add(operation);
            }
        }
        public static List<char> Operations = new List<char>();
    }

    public static class Calculator
    {
        public static void CalculateResult(MainWindow mainWindow)
        {
            iterator = 0;
            _result = 0;

            foreach (var operation in OperationsManipulator.Operations)
            {
                if(iterator == 0)
                {
                    _result = NumbersManipulator.Numbers[iterator];
                }
                switch (operation)
                {
                    case '+':
                        _result += NumbersManipulator.Numbers[iterator + 1];
                        break;
                    case '-':
                        _result -= NumbersManipulator.Numbers[iterator + 1];
                        break;
                    case '*':
                        _result *= NumbersManipulator.Numbers[iterator + 1];
                        break;
                    case '/':
                        _result /= NumbersManipulator.Numbers[iterator + 1];
                        break;
                }
                ++iterator;
            }
            Display.appendText(_result.ToString(), mainWindow);
        }

        private static int iterator = 0;
        private static double _result = 0;
    }

    public static class Display
    {
        public static void appendText(string stringToAppend, MainWindow mainWindow)
        {
            mainWindow.TextBox.Text += stringToAppend;
        }
        public static void showError(MainWindow mainWindow, string errorString = "Error!")
        {
            mainWindow.TextBox.Text = errorString;
        }
        public static void showText(string stringToShow, MainWindow mainWindow)
        {
            mainWindow.TextBox.Text = stringToShow;
        }
    }
}