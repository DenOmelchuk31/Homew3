namespace Homework3
{
    public class Website
    {
        private string _name;
        private string _url;
        private string _bio;
        private string _ip;

        public string Name
        {
            get { return _name; }
            set
            {
                foreach (char c in value)
                {
                    if (!char.IsLetterOrDigit(c) && c != ' ' && c != '-' && c != '\'')
                        throw new NameException("Name cannot have special symbols");
                }
                _name = value;
            }
        }

        public string Url
        {
            get { return _url; }
            set
            {
                if (value.Contains(' '))
                    throw new UrlException("URL cannot have spaces");

                if (!value.Contains('.'))
                    throw new UrlException("Wrong url adress");

                _url = value;
            }
        }

        public string Bio
        {
            get { return _bio; }
            set
            {
                if (string.IsNullOrEmpty(value)) {
                    throw new ArgumentNullException("Value cannot be null");
                }
                _bio = value;
            }
        }

        public string Ip
        {
            get { return _ip; }
            set
            {
                foreach(char c in value)
                {
                    if (char.IsLetter(c))
                        throw new IpException("Ip adress cannot have letters");   
                }
                _ip = value;
            }
        }
        public Website()
        {
            _name = "unknown";
            _url = "unknown";
            _bio = "unknown";
            _ip = "unknown";
        }

        public Website(string name, string url,string bio, string ip)
        {
            Name = name;
            Url = url;
            Ip = ip;
            Bio = bio;
        }

        public void Input()
        {
            Console.Write("Enter site name: ");
            Name = Console.ReadLine();

            Console.Write("Enter site url: ");
            Url = Console.ReadLine();

            Console.Write("Enter site bio: ");
            Bio = Console.ReadLine();

            Console.Write("Enter site ip: ");
            Ip = Console.ReadLine();
        }

        public void Print()
        {
            Console.WriteLine($"Name: {_name}");
            Console.WriteLine($"Url: {_url}");
            Console.WriteLine($"Bio: {_bio}");
            Console.WriteLine($"Ip: {_ip}");
        }
    }
    public class NameException : FormatException
    {
        public NameException(string message) : base(message) { }
    }

    public class UrlException : FormatException
    {
        public UrlException(string message) : base(message) { }
    }
    public class IpException : FormatException
    {
        public IpException(string message) : base(message) { }
    }
}
