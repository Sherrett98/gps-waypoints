namespace StarterCode_WayPoints
{
    public class Route
    {
        private string name;
        private RouteNode? head;

        public Route(string routeName)
        {
            name = routeName;
            head = null;
        }

        public void addFront(WayPoint wayPoint)
        {
            head = new RouteNode(wayPoint, head);
        }
    }
}