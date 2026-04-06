using VisionConsole1;

namespace VisionConsole3
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        PhiVisionEngine _visionEngine;
        public MainPage()
        {
            InitializeComponent();
        }

        private async void goBtn_Pressed(object sender, EventArgs e)
        {
            if (_visionEngine == null) return;

            goBtn.IsEnabled = false;
            readyLabel.Text = "AI is thinking...";
            readyLabel.TextColor = Colors.Red;
            responseLabel.Text = "...";
            try
            {
                await Task.Run(() =>
                {
                    _visionEngine.RunText(promptEditor.Text, token =>
                    {

                    // Update the UI with the generated token
                    //BeginInvoke((Action)(() =>
                    //{
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            // Normalize line endings: Replace \n with \r\n 
                            // (but only if it isn't already part of an \r\n)
                            String normalizedToken = token.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);

                                responseLabel.Text+=normalizedToken;
                                //responseTextBox.AppendText(normalizedToken);
                                // Auto-scroll to the bottom as text generates
                                //responseTextBox.SelectionStart = responseTextBox.Text.Length;
                                //responseTextBox.ScrollToCaret();
                        });
                    });
                });
            }

            catch (Exception ex)
            {
                await DisplayAlertAsync("",$"Error during generation: {ex.Message}","Okay");
            }
            finally
            {
                //Restore UI state
                goBtn.IsEnabled = true;
                readyLabel.Text = "Model Loaded and Ready!";
                readyLabel.TextColor = Colors.Green;
            }
        }

        private async void ContentPage_Loaded(object sender, EventArgs e)
        {
            try
            {
                _visionEngine = await Task.Run(() => new PhiVisionEngine());
                readyLabel.Text = "Model Loaded and Ready!";
                readyLabel.TextColor = Colors.Green;
                goBtn.IsEnabled = true;
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Error!",$"Initialization Error: {ex.Message}","Ok");
            }
        }
    }
}
