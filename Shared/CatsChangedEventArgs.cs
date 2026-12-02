using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class CatsChangedEventArgs : EventArgs
    {
        public IReadOnlyList<CatDto> Cats { get; }

        public CatsChangedEventArgs(IReadOnlyList<CatDto> cats)
        {
            Cats = cats;
        }
    }
}
