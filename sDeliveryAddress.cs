using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
	internal struct sDeliveryAddress
	{
		#region Attributes
		private string street;
		private string city;
		private int number;
		#endregion

		#region Parameters
			public string Street
			{
				get { return street; }
				set 
				{ 
					if(value != null)
						street = value;
				}
			}
			public string City
			{
				get { return city; }
				set
				{
						if (value != null)
							city = value;
				}
			}
			public int Number
			{
				get { return number; }
				set
				{
					if (value >= 0)
						number = value;
				}
			}
		#endregion

		#region Constructor
		sDeliveryAddress(string street, string city, int number)
		{
			this.street = street;
			this.city = city;
			this.number = number;
		}
		#endregion

		#region Methods
		public void GetFullAddress()
		{
			// Implementation of the method to get the full address from user
			Console.WriteLine("please enter the full address:");
			Console.WriteLine($"enter street:");
			Street = Console.ReadLine();
			Console.WriteLine($"enter number:");		
			Number = int.Parse(Console.ReadLine());
			Console.WriteLine($"enter city:");
			City = Console.ReadLine();
			Console.WriteLine($"The full address is: {Street} {Number}, {City}");
		}
		#endregion

	}
}
