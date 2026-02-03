using System.Collections.Generic;

namespace Futoverseny
{
    class IdoComparer : IComparer<Futo>
    {
        public int Compare(Futo x, Futo y)
        {
            return y.Idoeredmeny.CompareTo(x.Idoeredmeny);
        }
    }
}
