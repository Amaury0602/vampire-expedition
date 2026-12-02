using System;
using System.Collections.Generic;

namespace TunnelDigger
{
    [Serializable]
    public class TunnelLayer
    {
        public int StartColumn;
        public List<BlockWeight> Blocks = new List<BlockWeight>();
    }
}
