using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppFDETycoons
{
    class MySqlDatabase_
    {
        public void Save(string data)
        {
            // Code to save data to MySQL database
            Console.WriteLine($"Saving '{data}' to MySQL database");

        }
    }
    class UserService
    {
        private MySqlDatabase_ _database;
        public UserService(IDatabase db)
        {
            _database = new MySqlDatabase_();
        }
        public void AddUser(string username)
        {
            // Code to add user to the database
            _database.Save(username);
        }
    }
}
