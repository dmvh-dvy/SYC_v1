using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.Features;
using SYC.Data.DTOs;

namespace SYC.App.Components.Pages.ErrorHandling
{
    public partial class Error
    {
        [CascadingParameter] private HttpContext? HttpContext { get; set; }
        private string _errorTitle = string.Empty;
        private string[]? _errorMessage;

        protected override void OnInitialized()
        {
            if(Enumerable.Range(400,599).Contains(HttpContext!.Response.StatusCode))
            {
                var error = HttpContext?.Features.GetRequiredFeature<IError>();
                _errorTitle = error?.Title ?? string.Empty;

                if (error?.Message?.Length > 0)
                {
                    _errorMessage = error?.Message;
                }
            }
        }

        protected override bool ShouldRender()
        {
            return Enumerable.Range(400, 599).Contains(HttpContext!.Response.StatusCode);
        }
    }
}
