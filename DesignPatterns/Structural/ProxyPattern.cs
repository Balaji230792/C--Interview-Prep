using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBAInterviewPrep.DesignPatterns.Structural
{
    internal class ProxyPattern
    {
    }

    public interface IServer
    {
        public void Access();
    }

    public class Server: IServer
    {
        public void Access()
        {
            Console.WriteLine("Access Granted for Real Server");
        }
    }

    public class ProxyServer : IServer
    {
        private readonly Server _server = new();
        private readonly string _userRole;
        public ProxyServer(string userRole)
        {
            _userRole = userRole;
        }
        public void Access()
        {
            if(this._userRole == "Admin")
            {
                Console.WriteLine("Proxy Access Granted");
                _server.Access();
            }
            else
            {
                Console.WriteLine("Proxy Access Denied, Admins only");
            }
        }
    }
}
