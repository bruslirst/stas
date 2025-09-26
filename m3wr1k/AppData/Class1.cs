using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace m3wr1k.AppData
{
    internal class Class1
    {
        public static m3wEntities c;
        public static m3wEntities context
        {
            get
            {
                if (c == null)
                    c = new m3wEntities();
                return c;
            }
        }
    }
}
