using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BPA
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// Note on the correct answer: In the quiz_data.txt file (and in the parsing logic inside the Question class), the format for each line is:
    //Question Text | Correct Answer | Wrong Answer 1 | Wrong Answer 2 | Wrong Answer 3
    //Therefore, the item immediately following the first pipe | symbol is always treated as the Correct Answer.
    //Your questions for each answer should load randomly, so the answer isn't always "A".

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            BPAQuiz quiz = new BPAQuiz("quiz_data.txt");
            this.DataContext = quiz;


        }
    }
}
