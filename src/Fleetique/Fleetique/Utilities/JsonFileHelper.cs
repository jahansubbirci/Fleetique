using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleetique.Utilities
{
    using maersk_bl_reader.Entities;
    using System.IO;
    using System.Text.Json;

    public static class JsonFileHelper
    {
        public static void SaveBillOfLadingsToJson(
            List<BillOfLading> billOfLadings,
            string filePath)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(billOfLadings, options);
            File.WriteAllText(filePath, json);
        }
    }
}
