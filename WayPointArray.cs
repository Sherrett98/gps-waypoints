using System.Runtime.Versioning;

namespace StarterCode_WayPoints
{
    public class WayPointArray
    {

        private WayPoint[] waypoints;
        private int count;

        public WayPointArray(int size)
        {
            waypoints = new WayPoint[size];
            count = 0;
        }
    }
}