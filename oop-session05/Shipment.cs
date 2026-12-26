using System;

namespace oop_session05
{
    public abstract partial class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public static int TotalShipmentsCreated;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value.Trim();
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();

        public Shipment(string trackingCode)
        {
            _trackingCode = "INVALID-CODE";
            _description = "Unknown";
            _weight = 1.0m;
            _deliveryFee = 50m;
            Destination = new DeliveryAddress("Cairo", "Unknown", 0);

            if (!string.IsNullOrWhiteSpace(trackingCode))
                _trackingCode = trackingCode.Trim();

            TotalShipmentsCreated++;
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress("Cairo", "Unknown", 0);
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }

        // MemberwiseClone copies the Shipment object but keeps referenced objects shared.
        public Shipment ShallowCopy()
        {
            TotalShipmentsCreated++;
            return (Shipment)MemberwiseClone();
        }

        // DeepCopy also creates an independent DeliveryAddress object.
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(
                Destination.City,
                Destination.Street,
                Destination.BuildingNumber);

            TotalShipmentsCreated++;
            return copy;
        }

        // CopyShipment is an independent copy (deep copy).
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
    }
}
