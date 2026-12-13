
namespace FINALS_PROJECT_OOP.Models
{
    public class MenuItem
    {
        // Attributes from UML
        private int itemID;
        private string itemName;
        private string description;
        private double price;
        private int stock;
        private bool availability;

        // Constructor
        public MenuItem(int itemID, string itemName, string description,
                        double price, int stock, bool availability)
        {
            this.itemID = itemID;
            this.itemName = itemName;
            this.description = description;
            this.price = price;
            this.stock = stock;
            this.availability = availability;
        }

        // Getters
        public int ItemID
        {
            get { return itemID; }
        }

        public string ItemName
        {
            get { return itemName; }
        }

        public string Description
        {
            get { return description; }
        }

        public double Price
        {
            get { return price; }
        }

        public int Stock
        {
            get { return stock; }
        }

        public bool Availability
        {
            get { return availability; }
        }

        // Methods from UML
        public void UpdateItemDetails()
        {
        }

        public void UpdatePrice()
        {
        }

        // Update the item's stock quantity
        public void UpdateStock(int newStock)
        {
            if (newStock >= 0)
            {
                stock = newStock;
            }
        }

        // Check whether the item can still be ordered
        public bool CheckAvailability()
        {
            return availability && stock > 0;
        }
    }
}
