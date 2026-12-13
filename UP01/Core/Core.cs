using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using AutoService;

namespace AutoService.Core
{
    public class Core
{
    public static AutoServiceDBEntities2 Context =
        new AutoServiceDBEntities2();

    public static users CurrentUSer { get; set; }

    public static bool TestConnection()
    {
        try
        {
            return Context.Database.Exists()
                && Context.users.Any();
        }
        catch (Exception)
        {
            return false;
        }
    }
}
}