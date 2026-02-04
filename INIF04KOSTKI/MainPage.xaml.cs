namespace INIF04KOSTKI
{
    public partial class MainPage : ContentPage
    {
        public int WynikGry = 0;
        public MainPage()
        {
            InitializeComponent();
        }
        private void LosujClick(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int n1 = rnd.Next(1, 7);
            int n2 = rnd.Next(1, 7);
            int n3 = rnd.Next(1, 7);
            int n4 = rnd.Next(1, 7);
            int n5 = rnd.Next(1, 7);
            x1.Source = $"k{n1}.jpg";
            x2.Source = $"k{n2}.jpg";
            x3.Source = $"k{n3}.jpg";
            x4.Source = $"k{n4}.jpg";
            x5.Source = $"k{n5}.jpg";
            int WynikLos = 0;
            if (n1 == n2 || n1 == n3 || n1 == n4 || n1 == n5)
            {
                WynikLos = WynikLos + n1;
            }
            if (n2 == n1 || n2 == n3 || n2 == n4 || n2 == n5)
            {
                WynikLos = WynikLos + n2;
            }
            if (n3 == n1 || n2 == n3 || n3 == n4 || n3 == n5)
            {
                WynikLos = WynikLos + n3;
            }
            if (n4 == n1 || n2 == n4 || n4 == n3 || n4 == n5)
            {
                WynikLos = WynikLos + n4;
            }
            if (n5 == n1 || n2 == n5 || n5 == n3 || n4 == n5)
            {
                WynikLos = WynikLos + n5;
            }
            WynikL.Text = $"Wynik tego losowania: {WynikLos}";
            WynikGry = WynikGry + WynikLos;
            WynikG.Text = $"Wynik gry: {WynikGry}";
        }

        private void ResetClick(object sender, EventArgs e)
        {
            WynikGry = 0;
            WynikL.Text = "Wynik tego losowania:";
            WynikG.Text = "Wynik gry:";
            x1.Source = "question.jpg";
            x2.Source = "question.jpg";
            x3.Source = "question.jpg";
            x4.Source = "question.jpg";
            x5.Source = "question.jpg";
        }
    }
}
