using System;

namespace CafeOrderSystem
{
    // --- ENUMLAR ---
    public enum DrinkType { Coffee, Tea, Juice, Water }
    public enum DrinkSize { Small, Medium, Large }
    public enum OrderStatus { New, Preparing, Ready, Delivered }

    // --- KLASLAR ---
    public class DrinkOrder
    {
        public int OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public DrinkType Drink { get; set; }
        public DrinkSize Size { get; set; }
        public OrderStatus Status { get; set; }
        public decimal Price { get; set; }

        // Constructor
        public DrinkOrder(int orderNumber, string customerName, DrinkType drink, DrinkSize size)
        {
            OrderNumber = orderNumber;
            CustomerName = customerName;
            Drink = drink;
            Size = size;
            Status = OrderStatus.New; // Default status
            Price = CalculatePrice(); // Qiyməti hesablayır
        }

        // Qiyməti Hesablayan Metod
        public decimal CalculatePrice()
        {
            switch (Drink)
            {
                case DrinkType.Coffee:
                    if (Size == DrinkSize.Small) return 3;
                    if (Size == DrinkSize.Medium) return 4;
                    return 5;
                case DrinkType.Tea:
                    if (Size == DrinkSize.Small) return 2;
                    if (Size == DrinkSize.Medium) return 3;
                    return 4;
                case DrinkType.Juice:
                    if (Size == DrinkSize.Small) return 4;
                    if (Size == DrinkSize.Medium) return 5;
                    return 6;
                case DrinkType.Water:
                    if (Size == DrinkSize.Small) return 1;
                    if (Size == DrinkSize.Medium) return 1.5m;
                    return 2;
                default:
                    return 0;
            }
        }

        // Statusu Yeniləyən Metod
        public void UpdateStatus(OrderStatus newStatus)
        {
            Status = newStatus;
            Console.WriteLine($"Sifariş #{OrderNumber} statusu: {newStatus}");
        }

        // Məlumatları Göstərən Metod
        public void DisplayOrder()
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine($"Sifariş: #{OrderNumber} | Müştəri: {CustomerName}");
            Console.WriteLine($"İçki: {Drink} ({Size}) | Qiymət: {Price} AZN");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine("---------------------------------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Azərbaycan şriftləri üçün
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // --- 1. SSENARİLƏR (SİFARİŞLƏR) ---

            // Sifariş 1
            DrinkOrder order1 = new DrinkOrder(101, "Ali", DrinkType.Coffee, DrinkSize.Medium);
            order1.DisplayOrder();
            order1.UpdateStatus(OrderStatus.Preparing);
            order1.UpdateStatus(OrderStatus.Ready);
            order1.UpdateStatus(OrderStatus.Delivered);

            // Sifariş 2
            DrinkOrder order2 = new DrinkOrder(102, "Leyla", DrinkType.Tea, DrinkSize.Large);
            order2.DisplayOrder();
            order2.UpdateStatus(OrderStatus.Ready);
            order2.DisplayOrder();

            // Sifariş 3
            DrinkOrder order3 = new DrinkOrder(103, "Vüqar", DrinkType.Juice, DrinkSize.Small);
            order3.DisplayOrder();

            // --- 2. ENUM METODLARI ---
            Console.WriteLine("\n=== ENUM METODLARI TESTİ ===\n");

            // GetValues() istifadəsi
            Console.WriteLine("Bütün İçki Növləri:");
            foreach (var drink in Enum.GetValues(typeof(DrinkType))) Console.WriteLine("- " + drink);

            Console.WriteLine("\nBütün Ölçülər:");
            foreach (var size in Enum.GetValues(typeof(DrinkSize))) Console.WriteLine("- " + size);

            Console.WriteLine("\nBütün Statuslar:");
            foreach (var status in Enum.GetValues(typeof(OrderStatus))) Console.WriteLine("- " + status);

            // ToString() istifadəsi
            Console.WriteLine($"\nToString Test: {DrinkType.Coffee.ToString()} və {DrinkSize.Large.ToString()}");

            // Parse() istifadəsi
            DrinkType parsedType = (DrinkType)Enum.Parse(typeof(DrinkType), "Tea");
            DrinkSize parsedSize = (DrinkSize)Enum.Parse(typeof(DrinkSize), "Medium");
            Console.WriteLine($"Parse Test: {parsedType} , {parsedSize}");

            // --- 3. SADƏ STATİSTİKA ---
            Console.WriteLine("\n=== STATİSTİKA ===");
            decimal totalAmount = order1.Price + order2.Price + order3.Price;
            Console.WriteLine($"Ümumi sifariş sayı: 3");
            Console.WriteLine($"1-ci sifariş: {order1.Price} AZN");
            Console.WriteLine($"2-ci sifariş: {order2.Price} AZN");
            Console.WriteLine($"3-ci sifariş: {order3.Price} AZN");
            Console.WriteLine($"Cəmi məbləğ: {totalAmount} AZN");

            Console.ReadKey();
        }
    }
}