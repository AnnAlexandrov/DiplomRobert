// StatusColorConverter.cs
using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Diplom_Robert
{
    public class DeviceViewModel
    {
        public int Id { get; set; }
        public string InventoryNumber { get; set; }
        public string Name { get; set; }
        public string DeviceType { get; set; }
        public string SerialNumber { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
        public string Responsible { get; set; }
    }
}
