namespace StarterCode_WayPoints
{
    // Represents a route as a linked list of WayPoints
    public class Route
    {
        private string name;
        private RouteNode? head;

        // Constructor that creates an empty route 
        public Route(string routeName)
        {
            name = routeName;
            head = null;
        }

        // Second constructor used to create a temporary list in the removeWayPoint method
        public Route()
        {
            name = "TEMPORARY ROUTE";
            head = null;
        }

        // Adds a new node to the front of the linked list, making it the new head
        public void addFront(WayPoint wayPoint)
        {
            head = new RouteNode(wayPoint, head!);
        }

        // Adds a new node to the end of the linked list. If the list is empty it makes the new node the head  
        // Uses a while loop to walk through the list until there is no next node, then attaches the new node to the end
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
                current = current.getNext()!;
            }
            current.setNext(newNode);
        }

        // Walks through the linked list and prints every WayPoint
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
                current = current.getNext()!;
            }
        }

        // Removes all WayPoints whose name matches the search. Based on the removal method in the supplementary slides 
        // Uses a while loop to walk through the list adding every non-matching name to a temporary list 
        // The temporary route then becomes the new linked list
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

        // Inserts a new node at a specific position in the list 
        // Uses a for loop to walk the list until it finds the node before the target position, then puts the new node in the requested position
        // If a number <= 1 is entered it uses the addFront method
        // If the position is bigger than the list, the new node is added to the end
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

            for (int i = 1; i < position - 1 && current.getNext() != null; i++)
            {
                current = current.getNext()!;
            }
            newNode.setNext(current.getNext()!);
            current.setNext(newNode);
        }
    }
}
