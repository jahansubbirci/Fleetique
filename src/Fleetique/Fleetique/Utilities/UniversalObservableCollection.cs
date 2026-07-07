using SharedServices.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleetique.Utilities
{
    public class UniqueObservableCollection<T> : ObservableCollection<T> where T:Document
    {
        public new void Add(T item)
        {
            // Check if the item already exists in the collection
            if (!Contains(item))
            {
                base.Add(item);
            }
        }

        // Optional: You can also override InsertItem for more control
        protected override void InsertItem(int index, T item)
        {
            // Ensure type-specific logic for duplicates
            //if (typeof(T) == typeof(Document))
            //{
            //    // Check if a Booking with the same Number already exists
            //    if (!this.Any(a=>a.Number==item.Number))
            //    {
            //        base.InsertItem(index, item);
            //    }
            //}
            //else
            {
                // For other types, default to adding without duplicate check
                //if (!Contains(item))
                if(!this.Any(a=>a.Number==item.Number))
                {
                    base.InsertItem(index, item);
                }
            }
        }
    }
}
