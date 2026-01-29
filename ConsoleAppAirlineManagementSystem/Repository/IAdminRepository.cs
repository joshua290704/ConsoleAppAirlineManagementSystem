using ConsoleAppAirlineManagementSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAirlineManagementSystem.Repository
{
        public interface IAdminRepository
        {
            AdminModel Login(string username, string password);
        }
    }
