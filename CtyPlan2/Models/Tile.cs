namespace CtyPlan2
{
    public enum TileType
    {
        Empty,
        Road,
        Rail,
        TunnelRoad,
        TunnelRail,
        BridgeRoad,
        BridgeRail,
        River,
        Park
    }

    public class Tile
    {
        public int X { get; set; }
        public int Y { get; set; }
        public TileType BaseType { get; set; } // Ground level infrastructure
        public TileType? UpperType { get; set; } // Can have tunnel+road, bridge+rail, etc.

        public Tile()
        {
            BaseType = TileType.Empty;
            UpperType = null;
        }

        // Get the "primary" display type
        public TileType Type
        {
            get => UpperType ?? BaseType;
            set
            {
                if (value == TileType.Empty)
                {
                    BaseType = TileType.Empty;
                    UpperType = null;
                }
                else if (IsTunnel(value))
                {
                    // Tunnels are upper layer
                    UpperType = value;
                }
                else if (IsBridge(value))
                {
                    // Bridges can be combined with roads/rails
                    if (IsBridge(BaseType))
                        BaseType = value;
                    else
                        UpperType = value;
                }
                else
                {
                    // Regular infrastructure goes to base
                    BaseType = value;
                    UpperType = null;
                }
            }
        }

        private static bool IsTunnel(TileType t)
        {
            return t == TileType.TunnelRoad || t == TileType.TunnelRail;
        }

        private static bool IsBridge(TileType t)
        {
            return t == TileType.BridgeRoad || t == TileType.BridgeRail;
        }
    }
}
