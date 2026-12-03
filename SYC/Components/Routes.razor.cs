using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace SYC.App.Components
{
    public partial class Routes
    {
        [CascadingParameter] private HttpContext? HttpContext { get; set; }
        [Inject] private NavigationManager Nav { get; set; } = default!;

        private async Task OnNavigateAsync(NavigationContext context)
        {
            if (context.Path == "error")
            {
                if (!Enumerable.Range(400, 599).Contains(HttpContext!.Response.StatusCode))
                {
                    Nav.NavigateTo("/not-found");
                }
            }
        }
    }
}
