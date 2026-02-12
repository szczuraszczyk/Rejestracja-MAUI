namespace Rejestracja
{
    public partial class MainPage : ContentPage
    {
        //bool zatwierdzone = false;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnBtnClick(object sender, EventArgs e)
        {

            bool mailOk = false;
            bool hasloOk = false;


            if (hasloEntry1.Text == hasloEntry2.Text)
            {
                hasloOk = true;
            }

            if (emailEntry.Text.Contains("@"))
            {
                mailOk = true;
            }

            if (hasloOk == true && mailOk == true)
            {
                wyswietlKomunikat.Text = $"Witaj {emailEntry.Text}";
            }
            else if (mailOk == false)
            {
                wyswietlKomunikat.Text = "Nieprawidłowy adres e-mail";
            }
            else if (hasloOk == false)
            {
                wyswietlKomunikat.Text = "Hasła się róznią";
            }
            
        }
    }
}
