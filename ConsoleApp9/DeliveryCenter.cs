using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp9
{
    internal class DeliveryCenter
    {
        #region Fields

        private Shipment?[] shipments = new Shipment?[10];

        #endregion

        #region Methods

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        #endregion
    }
}
