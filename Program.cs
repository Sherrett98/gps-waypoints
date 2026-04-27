using System.Text;

namespace StarterCode_WayPoints
{
    internal class Program
    {
        //directory containing file
        static string FILE_PATH = "../../../"; //set path to solution directory
        static string fileName = "UK_waypoints.csv"; //file to read

        static void Main(string[] args)
        {
            Console.WriteLine("\n============== WAYPOINTS LOADED ==============\n"); 

            WayPointArray allWayPoints = readDisplayFileWayPoints(FILE_PATH + fileName);

            WayPoint? wrexham = allWayPoints.searchAllWayPoints("Wrexham")!;
            WayPoint? aylesbury = allWayPoints.searchAllWayPoints("Aylesbury")!;
            WayPoint? fakenham = allWayPoints.searchAllWayPoints("Fakenham")!;
            WayPoint? stafford = allWayPoints.searchAllWayPoints("Stafford")!;
            WayPoint? scarborough = allWayPoints.searchAllWayPoints("Scarborough")!;
            WayPoint? towcester = allWayPoints.searchAllWayPoints("Towcester")!;

            // Testing adding node to front and end of linked list 

            Console.WriteLine ("\n============== TEST 1 ============== \naddFront/End \n");
            
            Route test1 = new Route ("TEST1");
            
            Console.WriteLine("--- Empty route ---\n");
            test1.displayRoute();
            
            Console.WriteLine("\n--- addFront ---\n");
            test1.addFront(aylesbury);
            test1.displayRoute();
            
            Console.WriteLine("\n--- addEnd ---\n");
            test1.addEnd(wrexham);
            test1.addEnd(aylesbury);
            test1.displayRoute();

            // Testing removal of node from linked list

            Console.WriteLine ("\n============== TEST 2 ============== \nremoveWayPoint \n");

            Route test2 = new Route ("TEST2");
            
            test2.addEnd(fakenham);
            test2.addEnd(stafford);
            test2.addEnd(fakenham);

            Console.WriteLine("--- initial route ---\n");
            test2.displayRoute();
            
            Console.WriteLine("\n--- removeWayPoint ---\n");
            test2.removeWayPoint("Stafford");
            test2.displayRoute();

            // Testing inserting node at a specified postion 

            Console.WriteLine ("\n============== TEST 3 ============== \ninsertAtPosition \n");

            Route test3 = new Route ("TEST3");

            test3.addEnd(scarborough);
            test3.addEnd(towcester);
            test3.addEnd(towcester);
            test3.addEnd(scarborough);
            
            Console.WriteLine("--- initial route ---\n");
            test3.displayRoute();
            
            Console.WriteLine("\n--- insertAtPosition ---\n");
            test3.insertAtPosition(scarborough,0);
            test3.displayRoute();
            
            Console.WriteLine("\n--- insertAtPosition ---\n");
            test3.insertAtPosition(towcester,3);
            test3.displayRoute();
        }

        static WayPointArray readDisplayFileWayPoints(string fileName)
        {
            string[] linesInFile = File.ReadAllLines(fileName); //Read whole file into array of string
            int lineNumber = 0;

            WayPointArray allWaypoints = new WayPointArray(linesInFile.Length);

            foreach (string line in linesInFile) //take each line string from the file one at a time
            {
                lineNumber++; //increment the current line number
                              //split up line into separate features split by commas array of strings, each element is a word on the current line
                if (lineNumber != 1 && line != "") //ignore line 1 (column headers) and any empty lines
                {
                    string[] featuresInLine = line.Split(','); //csv file, split each line based on ','
                                                               //11 features, ignore: country,style,rwdir,rwlen,freq
                    string name = featuresInLine[0];
                    string code = featuresInLine[1];
                    string latitude = featuresInLine[3];
                    string longitude = featuresInLine[4];
                    int elevation = convertElevationToMeters(featuresInLine[5]); //some in ft, some in m - convert to meters
                    string description = buildDescription(featuresInLine);

                    WayPoint wayPoint = new WayPoint(name, code, latitude, longitude, elevation, description);

                    allWaypoints.addWayPoint(wayPoint);
                    
                }
            }
            allWaypoints.viewAllWayPoints();

            WayPoint? wayPointToSeach = allWaypoints.searchAllWayPoints("Wrexham");
            if (wayPointToSeach != null)
            {
                Console.WriteLine("Found: " + wayPointToSeach.ToString());
            }
            else
            {
                Console.WriteLine("Waypoint not found");
            }
            return allWaypoints;
        }
        static void displayWayPoint(string name, string code, string latitude, string longitude, int elevation, string description)
        {
            Console.Write("WayPoint: " + name + ",Code:" + code);
            Console.Write(",Position:[" + latitude + "," + longitude + "]");
            Console.WriteLine(",Elevation:" + elevation + "m");
            Console.WriteLine(description);
        }


        //Description starts at feature 11 but it may contain commas
        //so we need to concat all remaining strings on the line to be the description
        static string buildDescription(string[] featuresInLine)
        {
            StringBuilder description = new StringBuilder();
            int arrayPosition = 11; //position of start of Description
            string descriptionPart;
            while (arrayPosition < featuresInLine.Length)
            {
                descriptionPart = featuresInLine[arrayPosition];
                if (isText(descriptionPart))
                {
                    description.Append(descriptionPart + ",");
                }
                arrayPosition++;
            }
            return description.ToString();
        }
        static Boolean isText(string str)
        {
            if (str == "" || str == " ")
                return false;
            return true;
        }

        static int convertElevationToMeters(string elevationStr)
        {
            char[] unitChars = { 'f', 't', 'M', 'm' };
            if (elevationStr.ToLower().EndsWith("m"))
            {
                return (int)Double.Parse(elevationStr.TrimEnd(unitChars));
            }

            double elevationFeet = Double.Parse(elevationStr.TrimEnd(unitChars));
            return (int)(elevationFeet / 3.142); //constant for ft to m
        }
    }
}

