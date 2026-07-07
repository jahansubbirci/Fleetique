using Caliburn.Micro;
using Fleetique.Handlers;
using Refit;
using SharedServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Fleetique.APIs
{
    public static class MaerskApiFactory
    {
        public static HttpClient CreateClient(AccessInfo access)
        {
            var handler = new AuthHeaderHandler(access)
            {
                InnerHandler = new HttpClientHandler()
            };

            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://api.maersk.com")
            };
            return httpClient;
           // return RestService.For<ISearchBLApi>(httpClient);
        }
        public static ISearchBLApi CreateSearchApi(AccessInfo access)
       => RestService.For<ISearchBLApi>(CreateClient(access));

        public static IDownloadBLApi CreateDownloadApi(AccessInfo access)
            => RestService.For<IDownloadBLApi>(CreateClient(access));

        public static IDownloadBLApiEndpoint CreateDownloadApiEndpoint(AccessInfo access)
            => RestService.For<IDownloadBLApiEndpoint>(CreateClient(access));
    }

}
