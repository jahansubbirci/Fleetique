namespace Fleetique
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using Caliburn.Micro;
    using Fleetique.Backend;
    using Fleetique.Handlers;
    using Fleetique.Utilities;
    using Fleetique.ViewModels;
    using LoggerService;
    using maersk_bl_reader;
    using SharedServices;

    public class AppBootstrapper : BootstrapperBase
    {
        SimpleContainer container;

        public AppBootstrapper()
        {
            Initialize();
        }

        protected override void Configure()
        {
            container = new SimpleContainer();
            container.Instance(container);
            container.RegisterInstance(typeof(ILogger), "", new FileLogger(".txt"));
            container.Singleton<IFolderBrowserDialogService, FolderBrowserDialogService>();
            container.Singleton<BrowserBase>();
            container.Singleton<IWindowManager, WindowManager>();
            container.Singleton<IEventAggregator, EventAggregator>();
            container.Singleton<AuthHeaderHandler>();
            container.Singleton<HttpClientHandler>();
            container.Singleton<AccessInfo>();
            container.Singleton<IBLInfoExtractor, BlInfoExtractor>();
            var httpClientHandler = container.GetInstance<HttpClientHandler>();
            var authHandler = new AuthHeaderHandler(container.GetInstance<AccessInfo>())
            {
                InnerHandler = httpClientHandler
            };
            HttpClient httpClient = new HttpClient(authHandler)
            {
                BaseAddress = new Uri("https://api.maersk.com/")
            };
            container.RegisterInstance(typeof(HttpClient), "", httpClient);
            container.Singleton<IBLDownloader, MaerskBLDownloader>("Maersk");

            container.Singleton<HomeViewModel, HomeViewModel>();
            container.Singleton<CarrierViewModel, CarrierViewModel>();

            GetType().Assembly.GetTypes()
               .Where(type => type.IsClass)
               .Where(type => type.Name.EndsWith("ViewModel"))
               .ToList()
               .ForEach(viewModelType => container.RegisterPerRequest(
                   viewModelType, viewModelType.ToString(), viewModelType));

        }

        protected override object GetInstance(Type service, string key)
        {
            return container.GetInstance(service, key);
        }

        protected override IEnumerable<object> GetAllInstances(Type service)
        {
            return container.GetAllInstances(service);
        }

        protected override void BuildUp(object instance)
        {
            container.BuildUp(instance);
        }

        protected override void OnStartup(object sender, System.Windows.StartupEventArgs e)
        {
            base.OnStartup(sender, e);
            try
            {
                DisplayRootViewFor<HomeViewModel>();
            }
            catch (Exception ex)
            {

            }
        }
    }
}