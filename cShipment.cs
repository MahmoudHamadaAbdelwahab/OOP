using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
	internal class cShipment
	{
		public string TrackingCode { get; set; }
		public string Destination { get; set; }

		public cShipment(string trackingCode, string destination = "")
		{
			TrackingCode = trackingCode;
			Destination = destination;
		}

		public override string ToString() => $"[{TrackingCode}] -> {Destination}";
	}
}
