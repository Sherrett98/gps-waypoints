namespace StarterCode_WayPoints
{
    // Represents a node in the linked list which holds a WayPoint and points to the next node
    public class RouteNode
    {
        private WayPoint data;
        private RouteNode? next;

        // Constructor which makes a node with no reference to another 
        public RouteNode(WayPoint wayPoint)
        {
            data = wayPoint;
            next = null;
        }

        // Constructor which makes a node with a reference to the next node in the list
        public RouteNode(WayPoint wayPoint, RouteNode? node)
        {
            data = wayPoint;
            next = node;
        }

        // Getters & setters 
        public WayPoint getData()
        {
            return data;
        }
        public void setData(WayPoint wayPoint)
        {
            data = wayPoint;
        }
        public RouteNode? getNext()
        {
            return next;
        }
        public void setNext(RouteNode? node)
        {
            next = node;
        }
    }
}