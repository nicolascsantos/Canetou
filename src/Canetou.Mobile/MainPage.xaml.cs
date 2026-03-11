namespace Canetou.Mobile
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCalculateClicked(object? sender, EventArgs e)
        {
            var isValid = await ValidateFields();

            if (!isValid)
                return;

            var result = CalculateDose(
                double.Parse(txtDoseQuantity.Text),
                int.Parse(txtClicksQuantity.Text),
                double.Parse(txtExpectedDose.Text)
            );
            txtResult.Text = result.ToString();
        }

        private void OnClearFieldsClicked(object? sender, EventArgs e)
        {
            txtDoseQuantity.Text = string.Empty;
            txtClicksQuantity.Text = string.Empty;
            txtExpectedDose.Text = string.Empty;
        }

        private double CalculateDose(double doseQuantity, int numberOfClicks, double expectedNumberOfClicks)
            => expectedNumberOfClicks / (doseQuantity / numberOfClicks);


        private async Task<bool> ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtDoseQuantity.Text))
            {
                await DisplayAlertAsync("Aviso", $"Preencha o campo {nameof(txtDoseQuantity)}.", "Voltar");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtClicksQuantity.Text))
            {
                await DisplayAlertAsync("Aviso", $"Preencha o campo {nameof(txtClicksQuantity)}.", "Voltar");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtExpectedDose.Text))
            {
                await DisplayAlertAsync("Aviso", $"Preencha o campo {nameof(txtExpectedDose)}.", "Voltar");
                return false;
            }
            return true;
        }
    }
}
