
using System;

namespace FINALS_PROJECT_OOP.Models
{
    public class ReportService
    {
        // Attributes from UML
        private int reportID;
        private string reportType;
        private DateTime dateGenerated;

        // Constructor
        public ReportService(int reportID, string reportType,
                             DateTime dateGenerated)
        {
            this.reportID = reportID;
            this.reportType = reportType;
            this.dateGenerated = dateGenerated;
        }

        // Getters
        public int ReportID
        {
            get { return reportID; }
        }

        public string ReportType
        {
            get { return reportType; }
        }

        public DateTime DateGenerated
        {
            get { return dateGenerated; }
        }

        // Methods from UML
        public void GenerateSalesReport()
        {
        }

        public void GetTotalSales()
        {
        }

        public void GetTotalOrders()
        {
        }

        public void GetBestSellingItems()
        {
        }

        public void GetLeastSellingItems()
        {
        }

        public void GetSalesByDateRange()
        {
        }

        public void GetOrderStatistics()
        {
        }

        public void GetLowStockItems()
        {
        }

        public void ForecastItemDemand()
        {
        }
    }
}
