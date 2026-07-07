using SharedServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Fleetique.Handlers
{
    public class AuthHeaderHandler : DelegatingHandler
    {
        private readonly AccessInfo _access;

        public AuthHeaderHandler(AccessInfo access)
        {
            _access = access ?? throw new ArgumentNullException(nameof(access));
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            request.Headers.TryAddWithoutValidation("accept", "application/json");
            request.Headers.TryAddWithoutValidation("authorization", $"Bearer {_access.IdToken}");
            request.Headers.TryAddWithoutValidation("Consumer-Key", _access.ApplicationKey);
            request.Headers.TryAddWithoutValidation("origin", "https://www.maersk.com");
            request.Headers.TryAddWithoutValidation("sec-fetch-mode", "cors");

            return base.SendAsync(request, cancellationToken);
        }
    }

}
