
namespace FINALS_PROJECT_OOP.Models
{
    public class Store
    {
        // Attributes from UML
        private int storeID;
        private string storeName;
        private string storeStatus;

        // Constructor
        public Store(int storeID, string storeName, string storeStatus)
        {
            this.storeID = storeID;
            this.storeName = storeName;
            this.storeStatus = storeStatus;
        }

        // Getters
        public int StoreID
        {
            get { return storeID; }
        }

        public string StoreName
        {
            get { return storeName; }
        }

        public string StoreStatus
        {
            get { return storeStatus; }
        }

        // Store methods from UML
        public void ViewStoreDetails()
        {
        }

        public void UpdateStoreStatus()
        {
        }

        public void AddMenuItem()
        {
        }

        public void RemoveMenuItem()
        {
        }
    }
}
