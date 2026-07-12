namespace QuickNote;

public partial class AppShell : Shell   
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(Pages.HomePage), typeof(Pages.HomePage));
        Routing.RegisterRoute(nameof(Pages.AddNotePage), typeof(Pages.AddNotePage));
        //Routing.RegisterRoute(nameof(Pages.EditNotePage), typeof(Pages.EditNotePage));
        Routing.RegisterRoute(nameof(Pages.CategoryPage), typeof(Pages.CategoryPage));
        Routing.RegisterRoute(nameof(Pages.SharePage), typeof(Pages.SharePage));
    }
}