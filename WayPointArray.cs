namespace StarterCode_WayPoints
{
    public class WayPointArray
    {
        private WayPoint[] waypoints;
        private int count = 0;
        public WayPointArray(int arraySize)
        {
            waypoints = new WayPoint[arraySize];
        }
        public void addWayPoint(WayPoint wayPoint)
        {
            waypoints[count] = wayPoint;
            count = count + 1;
        }

        public void viewAllWayPoints()
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(waypoints[i]);
            }
        }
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
