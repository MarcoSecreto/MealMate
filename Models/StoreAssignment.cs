
using System;

namespace FINALS_PROJECT_OOP.Models
{
    public class StoreAssignment
    {
        // Attributes from UML
        private int assignmentID;
        private DateTime dateAssigned;

        // Constructor
        public StoreAssignment(int assignmentID, DateTime dateAssigned)
        {
            this.assignmentID = assignmentID;
            this.dateAssigned = dateAssigned;
        }

        // Getters
        public int AssignmentID
        {
            get { return assignmentID; }
        }

        public DateTime DateAssigned
        {
            get { return dateAssigned; }
        }

        // Methods from UML
        public void CreateAssignment()
        {
        }

        public void RemoveAssignment()
        {
        }
    }
}
