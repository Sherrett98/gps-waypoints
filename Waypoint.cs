namespace StarterCode_WayPoints
{
    // Represents a single WayPoint 
    public class WayPoint
    {
        private string name;
        private string code;
        private string latitude;
        private string longitude;
        private int elevation;
        private string description;

        // Constructor
        public WayPoint(string name, string code, string latitude, string longitude, int elevation, string description)
        {
            this.name = name;
            this.code = code;
            this.latitude = latitude;
            this.longitude = longitude;
            this.elevation = elevation;
            this.description = description;
        }

        //Getters
        public string getName()
        {
            return name;
        }
        public string getCode()
        {
            return code;
        }
        public string getLatitude()
        {
            return latitude;
        }
        public string getLongitude()
        {
            return longitude;
        }
        public int getElevation()
        {
            return elevation;
        }
        public string getDescription()
        {
            return description;
        }

        // Formats the WayPoint as specified 
        public override string ToString()
        {
            return "{ " + name + ", " + code + ", pos[" + longitude + "," + latitude + "], h:" + elevation + "m, " + description + " }";
        }
    }
}

