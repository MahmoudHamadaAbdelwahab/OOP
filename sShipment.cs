using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
	internal struct sShipment
	{
		#region Attributes
		private string trackingcode;
		private string description;
		private double weight;
		private double deliveryFee;
		#endregion

		#region Constructor
		public sShipment(string TrackingCode)
		{
			this.trackingcode = TrackingCode;
		}
		public sShipment(sDeliveryAddress destination, string Description = "Unknown", int Weight = 1, int DeliveryFee = 50)
		{
			this.description = Description;
			this.weight = Weight;
			this.deliveryFee = DeliveryFee;
			this.Destination = destination;
		}
		public sShipment(string trackingCode, sDeliveryAddress destination, string description, int weight, int deliveryFee)
		{
			this.trackingcode = trackingCode;
			this.description = description;
			this.weight = weight;
			this.deliveryFee = deliveryFee;
			this.Destination = destination;
		}
		#endregion

		#region Parameters
		public string TrackingCode
		{
			// read-only from outside the struct
			get { return trackingcode; }

			//set 
			//{ 
			//	if(!string.IsNullOrWhiteSpace(value))
			//		trackingcode = value;
			//	else
			//		throw new ArgumentException("Tracking code cannot be null or empty.");
			//}
		}
		public string Description
		{
			get { return description; }
			set
			{
				if (!string.IsNullOrWhiteSpace(value))
					description = value;
				else
					throw new ArgumentException("Description cannot be null or empty.");
			}
		}
		public double Weight
		{
			get { return weight; }
			set
			{
				if (value >= 0)
					weight = value;
				else
					throw new ArgumentException("Weight cannot be negative.");

			}
		}
		public double DeliveryFee
		{
			// public getter
			get { return deliveryFee; }

			// private setter
			set
			{
				if (value >= 0)
					deliveryFee = value;
				else
					throw new ArgumentException("Delivery fee cannot be negative.");
			}
		}
		public sDeliveryAddress Destination { get; set; }
		public double EstimatedCost
		{
			get { return DeliveryFee + (Weight * 5); }
		}

		#endregion

		#region Methods
		public decimal UpdateDeliveryFee(decimal newFee) //: updates the fee only when newFee is greater than 0.
		{
			return newFee > 0 ? newFee : 0;
		}		 
			//PrintShipment() : prints all shipment information, including the estimated cost
		public void PrintShipment()
		{
			Console.WriteLine($"Tracking Code: {TrackingCode}");
			Console.WriteLine($"Description: {Description}");
			Console.WriteLine($"Weight: {Weight} kg");
			Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
			Console.WriteLine($"Destination: {Destination.Street} {Destination.Number}, {Destination.City}");
			Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
		}

		#endregion

	}
}
