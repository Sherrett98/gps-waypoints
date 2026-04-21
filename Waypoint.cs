namespace StarterCode_WayPoints
{
    public class WayPoint
    {
        private string name;
        private string code;
        private string latitude;
        private string longitude;
        private int elevation;
        private string description;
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
        public string getcode()
        {
            return code;
        }
        public string getlatitude()
        {
            return latitude;
        }
        public string getlongitude()
        {
            return longitude;
        }
        public int getelevation()
        {
            return elevation;
        }
        public string getdescription()
        {
            return description;
        }
        public override string ToString()
        {
            return "{ " + name + ", " + code + ", pos[" + longitude + "," + latitude + "], h:" + elevation + "m, " + description + " }";
        }
    }
}

