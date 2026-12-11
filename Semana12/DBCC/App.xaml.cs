namespace DBCC;
public partial class App : Application
{
 public App() { InitializeComponent(); }
 protected override Window CreateWindow(IActivationState? activationState)
 {
  return new Window(new NavigationPage(new LoginPage())) { Title = "DBCC · Semana 12", Width = 1100, Height = 850 };
 }
}
