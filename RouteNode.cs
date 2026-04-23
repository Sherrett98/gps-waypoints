namespace StarterCode_WayPoints
{
    public class RouteNode
    {
        private WayPoint data;
        private RouteNode next;
        public RouteNode(WayPoint wayPoint)
        {
            data = wayPoint;
            next = null;
        }
        public WayPoint getData()
        {
            return data;
        }
        public void setData(WayPoint wayPoint)
        {
            data = wayPoint;
        }
        public RouteNode getNext()
        {
            return next;
        }
        public void setNext(RouteNode node)
        {
            next = node;
        }
    }
}