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

        public void addEnd(WayPoint wayPoint)
        {
            RouteNode newNode = new RouteNode(wayPoint);

            if (head == null)
            {
                head = newNode;
                return;
            }
            RouteNode current = head;

            while (current.getNext() != null)
            {
                current = current.getNext();
            }
            current.setNext(newNode);
        }
        public void displayRoute()
        {
            if (head == null)
            {
                Console.WriteLine("Current list is empty");
                return;
            }
            RouteNode current = head;

            while (current != null)
            {
                Console.WriteLine(current.getData());
                current = current.getNext();
            }
        }
    }
}