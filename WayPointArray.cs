namespace StarterCode_WayPoints
{
    // Stores all WayPoints loaded from the CSV in an array
    public class WayPointArray
    {
        private WayPoint[] waypoints;
        private int count = 0; // Counts how many WayPoints have been added, starts at 0 because the array is empty

        // Constructor that creates an empty array of WayPoints 
        public WayPointArray(int arraySize)
        {
            waypoints = new WayPoint[arraySize];
        }

        // Adds a WayPoint to the next available slot 
        public void addWayPoint(WayPoint wayPoint)
        {
            waypoints[count] = wayPoint;
            count = count + 1;
        }

        // Loops through the array and prints every WayPoint it has stored
        public void viewAllWayPoints()
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(waypoints[i]);
            }
        }

        // Searches the array for a WayPoint with a specific name. Returns null if not found
        public WayPoint? searchAllWayPoints(string search)
        {
            for (int i = 0; i < count; i++)
            {
                if (waypoints[i].getName() == search)
                {
                    return waypoints[i];
                }
            }
            return null;
        }
    }
}
