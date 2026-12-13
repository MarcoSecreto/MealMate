
namespace FINALS_PROJECT_OOP.Models
{
    public class OrderItem
    {
        // Attributes from UML and additional relationship IDs
        private int orderItemID;
        private int orderID;
        private int itemID;
        private int quantity;
        private double unitPrice;
        private double subtotal;

        // Constructor
        public OrderItem(int orderItemID, int orderID, int itemID,
                         int quantity, double unitPrice)
        {
            this.orderItemID = orderItemID;
            this.orderID = orderID;
            this.itemID = itemID;
            this.quantity = quantity;
            this.unitPrice = unitPrice;

            CalculateSubtotal();
        }

        // Getters
        public int OrderItemID { get { return orderItemID; } }
        public int OrderID { get { return orderID; } }
        public int ItemID { get { return itemID; } }
        public int Quantity { get { return quantity; } }
        public double UnitPrice { get { return unitPrice; } }
        public double Subtotal { get { return subtotal; } }

        // Calculate subtotal
        public void CalculateSubtotal()
        {
            subtotal = quantity * unitPrice;
        }

        // Update quantity
        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity > 0)
            {
                quantity = newQuantity;
                CalculateSubtotal();
            }
        }
    }
}
