
namespace ConvertersMauiApp
{
    public partial class MainPage : ContentPage
    {
        private double grade;

        public double Grade
        {
            get { return grade; }
            set 
            { 
                grade = value;
                OnPropertyChanged();

                switch (grade)
                {
                    case 1:
                        TextGrade = "Niedostateczny";
                        break;
                    case 2:
                        TextGrade = "Dopuszczający";
                        break;
                    default:
                        break;
                }
            }
        }

        private string textGrade;

        public string TextGrade
        {
            get { return textGrade; }
            set { textGrade = value; OnPropertyChanged(); }
        }


        public MainPage()
        {
            InitializeComponent();
        }

    }
}
