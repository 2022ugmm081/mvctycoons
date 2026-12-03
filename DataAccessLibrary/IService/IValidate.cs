using DataAccessLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLibrary.IService
{
    public interface IValidate
    {
        public Task<bool> Validate(Validate data);
    }
}

