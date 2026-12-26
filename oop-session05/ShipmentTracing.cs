using System;

namespace oop_session05
{
    public abstract partial class Shipment
    {
        private string _trackingStatus = "In Transit";

        public string TrackingStatus
        {
            get { return _trackingStatus; }
        }

        public virtual string GetTrackingStatus()
        {
            return _trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            string normalizedStatus = newStatus.Trim();

            if (_trackingStatus.Equals(normalizedStatus, StringComparison.OrdinalIgnoreCase))
                return;

            _trackingStatus = normalizedStatus;
            OnTrackingStatusChanged(_trackingStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);

        // Implementation is in this part of the same partial Shipment class.
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }

    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment == null)
                return "Invalid shipment";

            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");
            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight:0.##} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment != null &&
                   shipment.TrackingStatus.Equals("Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }

    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("==========================================");
        }

        public static void PrintSystemTitle()
        {
            PrintSeparator();
            Console.WriteLine("Delivery Center");
            PrintSeparator();
        }
    }
}
