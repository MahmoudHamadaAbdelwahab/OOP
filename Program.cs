//using System.Collections.Generic;
//using System.Security.Principal;

//namespace OOP
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//			#region OOP Session01


//			#region a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
//			/*
//			 * a value type, so when you copy it into another variable, a new instance of the struct is created. If you modify the copy, it does not affect the original instance. Each variable holds its own separate copy of the data.
//			 */
    
//			#endregion
//			#region b) What happens when a Customer variable is copied into another variable and one variable modifies the object
//			/*
//			 * a reference type, so when you copy it into another variable, both variables refer to the same instance of the class. If you modify the object through one variable, the changes will be reflected in the other variable as well since they both point to the same object in memory.
//			 */
//			#endregion
//			#region a) Identify at least three problems with this design from an encapsulation perspective.
//			/*
//			 * 1. Lack of encapsulation: The fields are public, which means they can be accessed and modified directly from outside the class. This violates the principle of encapsulation
//			 * 2. No validation or control: Since the fields are public, there is no way to enforce any validation or control over the values being assigned to them.
//			 * 3. Tight coupling: The design tightly couples the internal representation of the object with its external usage. If the internal structure changes, it may require changes in all code that uses this class
//			 */
//			#endregion
//			#region b) How can private fields and public properties improve this design?
//			/*
//			 * Private , public filed properties can improve the design by encapsulating the internal state of the object. By making the fields private, you prevent direct access from outside the class. Public properties can be used to provide controlled access to the fields, allowing you to implement validation
//			 */
//			#endregion
//			#region Smart Delivery Management System
//				#region MyRegion
//					sDeliveryAddress deliveryAddress = new sDeliveryAddress();
//					sDeliveryAddress deliveryAddress2 = deliveryAddress;
//					deliveryAddress2.Street = "123 Main St";
//					deliveryAddress2.City = "New York";
//					deliveryAddress2.Number = 456;
//					deliveryAddress.GetFullAddress();
//					Console.WriteLine(deliveryAddress2.Street);
//					Console.WriteLine(deliveryAddress2.Number);
//					Console.WriteLine(deliveryAddress2.City);
//			#endregion

//			#region Indexer

//			sDeliveryCenter center = new sDeliveryCenter();

//			// Add three shipments
//			center.AddShipment(new cShipment("TRK-101", "Cairo"));
//			center.AddShipment(new cShipment("TRK-102", "Alexandria"));
//			center.AddShipment(new cShipment("TRK-103", "Giza"));

//			// d) Print the three shipments using the integer indexer
//			Console.WriteLine("=== Shipments by Index ===");
//			for (int i = 0; i < 3; i++)
//			{
//				Console.WriteLine($"Index {i}: {center[i]}");
//			}

//			// f) Search for shipments using the string indexer
//			Console.WriteLine("\n=== Search by Tracking Code ===");
//			string searchCode = "TRK-102";
//			cShipment found = center[searchCode];

//			if (found != null)
//				Console.WriteLine($"Found {searchCode}: {found}");
//			else
//				Console.WriteLine($"Shipment '{searchCode}' not found.");

//			string missingCode = "TRK-999";
//			cShipment notFound = center[missingCode];
//			Console.WriteLine($"Search '{missingCode}': {(notFound != null ? notFound.ToString() : "Not found (default/null)")}");

//			#endregion

//			#endregion

//			#endregion
		
//		}
//	}
//}
