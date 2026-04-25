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

        public Route()
        {
            name = "TEMPORARY ROUTE";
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
        public void removeWayPoint(string searchName)
        {
            RouteNode? temporaryNode = head;
            Route newList = new Route();

            while (temporaryNode != null)
            {
                if (searchName.CompareTo(temporaryNode.getData().getName()) != 0)

                    newList.addEnd(temporaryNode.getData());

                temporaryNode = temporaryNode.getNext();
            }
            head = newList.head;
        }

        public void insertAtPosition(WayPoint wayPoint, int position)
        {
            RouteNode newNode = new RouteNode(wayPoint);

            if (head == null)
            {
                head = newNode;
                return;
            }

            if (position <= 1)
            {
                addFront(wayPoint);
                return;
            }

            RouteNode current = head;

            for (int i = 1; i < position - 1; i++)
            {
                current = current.getNext();
            }
            newNode.setNext(current.getNext());
            current.setNext(newNode);
        }
    }
}
