using System.Net.Http.Headers;
using Blazored.LocalStorage;

namespace OCR.ClientWASM.Services
{
    public class HttpClientAuthorizationHandler : DelegatingHandler
    {
        private readonly ILocalStorageService _localStorage;
        private readonly ILogger<HttpClientAuthorizationHandler> _logger;

        private const string TOKEN_KEY = "authToken";

        public HttpClientAuthorizationHandler(ILocalStorageService localStorage, ILogger<HttpClientAuthorizationHandler> logger)
        {
            _localStorage = localStorage;
            _logger = logger;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                // Obtener el token del localStorage
                var token = await _localStorage.GetItemAsync<string>(TOKEN_KEY);

                // Si existe el token, agregarlo al header Authorization
                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error agregando token de autorización a la solicitud HTTP");
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}