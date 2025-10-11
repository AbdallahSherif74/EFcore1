using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using EFcore1.Contexts;
using EFcore1.Models;

namespace EFcore1.data
{
    internal class itiDataSeed
    {
        public static bool DataSeed(iti dbContext){
            try
            {
                if (!dbContext.departments.Any())
                {
                    var DepsData = File.ReadAllText("Files\\departments.json");
                    var Departments = JsonSerializer.Deserialize<List<Department>>(DepsData);
                    if(Departments is not null)
                    {
                        dbContext.departments.AddRange(Departments);
                        dbContext.SaveChanges();
                    }
                    return true;

                }
                return false;
            }
            finally { }


}
    }
}
