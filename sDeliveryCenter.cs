using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
	internal struct sDeliveryCenter
	{
		#region Attributes
		private const int MaxCapacity = 10;
		private cShipment[] _shipments = new cShipment[MaxCapacity];
		private int _count = 0;
		#endregion

		#region Constructor
		public sDeliveryCenter()
		{
		}
		#endregion

		#region Parameters
			public cShipment this[int index]
			{
				get
				{
					if (index < 0 || index >= _count)
						return default;

					return _shipments[index];
				}
				set
				{
					if (index < 0 || index >= _count)
						return;

					_shipments[index] = value;
				}
			}

			public cShipment this[string trackingCode]
			{
				get
				{
					if (string.IsNullOrEmpty(trackingCode))
						return default;

					for (int i = 0; i < _count; i++)
					{
						if (_shipments[i]?.TrackingCode == trackingCode)
							return _shipments[i];
					}

					return default;
				}
			}

		#endregion

		#region Methods
		public bool AddShipment(cShipment shipment)
		{
			if (shipment == null)
				return false;

			// Guard in case the struct was created with `default(DeliveryCenter)`
			_shipments ??= new cShipment[MaxCapacity];

			if (_count >= MaxCapacity)
				return false;

			_shipments[_count] = shipment;
			_count++;
			return true;
		}

		#endregion
	}
}
