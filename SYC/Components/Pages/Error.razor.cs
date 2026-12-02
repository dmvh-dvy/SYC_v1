using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.Features;
using SYC.Data.DTOs;

namespace SYC.App.Components.Pages
{
    public partial class Error
    {
        [CascadingParameter] private HttpContext? HttpContext { get; set; }
        private string _errorTitle = string.Empty;
        private string[]? _errorMessage;

        protected override void OnInitialized()
        {
            var error = HttpContext?.Features.GetRequiredFeature<IError>();
            _errorTitle = error?.Title ?? string.Empty;
            
            if (error?.Message?.Length > 0 )
            {
                _errorMessage = error?.Message;
            }
        }
    }
}
