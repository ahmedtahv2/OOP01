using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace SmartDeliveryManagementSystem_P01
{
    internal struct DeliveryCenter
    {
        private Shipment[] Shipments;

        public DeliveryCenter()
        {
            Shipments = new Shipment[10];
        }


        public Shipment this[int position]
        {
            get
            {
                if (position >= 0 && position < Shipments.Length)
                    return Shipments[position];
                else
                    return default;
            }
            set
            {
                if (position >= 0 && position < Shipments.Length)
                    Shipments[position] = value;
            }
        }
        public Shipment this[string trackingCodeCheck]
        {
            get
            {
                for (int i = 0; i < Shipments.Length; i++)
                {
                    if (Shipments[i].TrackingCode == trackingCodeCheck)
                        return Shipments[i];
                } 
                    return default;
            }

        }

       public bool AddShipment(Shipment shipment)
        {
            for(int i=0; i<Shipments.Length;i++)
            {
                if (Shipments[i].TrackingCode == null)
                {
                    Shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

    }
}
