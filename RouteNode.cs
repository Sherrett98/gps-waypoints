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
        public RouteNode(WayPoint wayPoint, RouteNode node)
        {
            data = wayPoint;
            next = node;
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