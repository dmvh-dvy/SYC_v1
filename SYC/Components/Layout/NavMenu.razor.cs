using Microsoft.AspNetCore.Components;

namespace SYC.App.Components.Layout
{
    public partial class NavMenu
    {
        [Inject] private NavigationManager Nav { get; set; } = default!;

    }
}
