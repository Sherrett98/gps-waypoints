namespace StarterCode_WayPoints
{
    public class Route
    {
        private string name;
        private RouteNode head;


        public Route(string routeName)
        {
            name = routeName;
            head = null;
        }
    }
}