// ReportViewModels.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diplom_Robert
{
    // Модель для реестра устройств
    public class DeviceRegistryViewModel
    {
        public string InventoryNumber { get; set; }
        public string DeviceName { get; set; }
        public string DeviceType { get; set; }
        public string SerialNumber { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
        public string Responsible { get; set; }
    }

    // Модель для статистики по типам
    public class TypeStatisticViewModel
    {
        public string DeviceType { get; set; }
        public int Count { get; set; }
        public int InUse { get; set; }
        public int InRepair { get; set; }
        public int InStock { get; set; }
        public double Percentage { get; set; }
    }

    // Модель для статистики по статусам
    public class StatusStatisticViewModel
    {
        public string Status { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
        public string Color { get; set; }
    }
}