using Microsoft.AspNetCore.Components;

namespace SYC.App.Components
{
    public partial class App
    {
        [CascadingParameter] private HttpContext? HttpContext { get; set; }
    }
}
