using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleetique.ViewModels
{
    public class HomeViewModel : Screen
    {
        private readonly SimpleContainer container;
        public CarrierViewModel CarrierViewModel { get; }

        public HomeViewModel(SimpleContainer container)
        {
            this.container = container;
            CarrierViewModel = container.GetInstance<CarrierViewModel>();

        }
     
        

     



    }
}
