using _4994891Ney.Views;
namespace _4994891Ney
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(TodoListPage), typeof(Views.TodoListPage));
            Routing.RegisterRoute(nameof(TodoItemPage), typeof(Views.TodoItemPage));
        }
    }
}
