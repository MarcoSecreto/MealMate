
using System;

namespace FINALS_PROJECT_OOP.Models
{
    public class Order
    {
        private int orderID;
        private int userID;
        private int storeID;
        private DateTime orderDate;
        private double totalAmount;
        private string orderStatus;
        private string paymentMethod;
        private string paymentReferenceNumber;
        private string paymentStatus;
        private DateTime? readyForPickupAt;
        private DateTime? pickupDeadline;

        public Order(int orderID, int userID, int storeID,
                     DateTime orderDate, double totalAmount,
                     string orderStatus, string paymentMethod,
                     string paymentReferenceNumber, string paymentStatus,
                     DateTime? readyForPickupAt, DateTime? pickupDeadline)
        {
            this.orderID = orderID;
            this.userID = userID;
            this.storeID = storeID;
            this.orderDate = orderDate;
            this.totalAmount = totalAmount;
            this.orderStatus = orderStatus;
            this.paymentMethod = paymentMethod;
            this.paymentReferenceNumber = paymentReferenceNumber;
            this.paymentStatus = paymentStatus;
            this.readyForPickupAt = readyForPickupAt;
            this.pickupDeadline = pickupDeadline;
        }

        public int OrderID { get { return orderID; } }
        public int UserID { get { return userID; } }
        public int StoreID { get { return storeID; } }
        public DateTime OrderDate { get { return orderDate; } }
        public double TotalAmount { get { return totalAmount; } }
        public string OrderStatus { get { return orderStatus; } }
        public string PaymentMethod { get { return paymentMethod; } }
        public string PaymentReferenceNumber { get { return paymentReferenceNumber; } }
        public string PaymentStatus { get { return paymentStatus; } }
        public DateTime? ReadyForPickupAt { get { return readyForPickupAt; } }
        public DateTime? PickupDeadline { get { return pickupDeadline; } }

        public void CreateOrder() { }

        public double CalculateTotal()
        {
            return totalAmount;
        }

        public void AcceptOrder()
        {
            if (orderStatus == "Pending")
            {
                orderStatus = "Accepted";
            }
        }

        public void RejectOrder()
        {
            if (orderStatus == "Pending")
            {
                orderStatus = "Rejected";
            }
        }

        public void UpdateOrderStatus(string newStatus)
        {
            orderStatus = newStatus;
        }

        public void MarkReadyForPickup(int pickupMinutes)
        {
            if (orderStatus == "Accepted")
            {
                readyForPickupAt = DateTime.Now;
                pickupDeadline = readyForPickupAt.Value.AddMinutes(pickupMinutes);
                orderStatus = "ReadyForPickup";
            }
        }

        public void SetPickupDeadline(int pickupMinutes)
        {
            if (readyForPickupAt.HasValue)
            {
                pickupDeadline = readyForPickupAt.Value.AddMinutes(pickupMinutes);
            }
        }

        public bool CheckPickupDeadline()
        {
            return pickupDeadline.HasValue &&
                   DateTime.Now > pickupDeadline.Value;
        }

        public void MarkUnclaimed()
        {
            if (orderStatus == "ReadyForPickup" && CheckPickupDeadline())
            {
                orderStatus = "Unclaimed";
            }
        }

        public void VerifyPayment()
        {
            paymentStatus = "Paid";
        }

        public void ConfirmCashPayment()
        {
            if (paymentMethod == "Cash")
            {
                paymentStatus = "Paid";
            }
        }

        public void ConfirmReceived()
        {
            if (orderStatus == "ReadyForPickup")
            {
                orderStatus = "Received";
            }
        }
    }
}
