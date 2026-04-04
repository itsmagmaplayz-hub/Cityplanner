namespace CtyPlan2
{
    public class RoadNetwork
    {
        public HashSet<(int X, int Y)> ConnectedRoads { get; set; } = new();
        public HashSet<(int X, int Y)> ConnectedRails { get; set; } = new();

        public bool IsConnected(int x, int y, TileType type)
        {
            return type == TileType.Road ? ConnectedRoads.Contains((x, y)) : ConnectedRails.Contains((x, y));
        }

        public void RecalculateConnectivity(Tile[,] grid, int cols, int rows)
        {
            ConnectedRoads.Clear();
            ConnectedRails.Clear();

            // Find all road/rail tiles (base layer)
            var roadTiles = new HashSet<(int, int)>();
            var railTiles = new HashSet<(int, int)>();

            for (int x = 0; x < cols; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    var type = grid[x, y].BaseType;
                    if (type == TileType.Road || type == TileType.BridgeRoad || type == TileType.TunnelRoad)
                        roadTiles.Add((x, y));
                    if (type == TileType.Rail || type == TileType.BridgeRail || type == TileType.TunnelRail)
                        railTiles.Add((x, y));
                }
            }

            // Mark all connected roads
            foreach (var tile in roadTiles)
                if (!ConnectedRoads.Contains(tile))
                    FloodFill(tile, roadTiles, ConnectedRoads);

            // Mark all connected rails
            foreach (var tile in railTiles)
                if (!ConnectedRails.Contains(tile))
                    FloodFill(tile, railTiles, ConnectedRails);
        }

        private void FloodFill((int X, int Y) start, HashSet<(int, int)> allTiles, HashSet<(int, int)> connectedSet)
        {
            var queue = new Queue<(int, int)>();
            queue.Enqueue(start);
            var visited = new HashSet<(int, int)> { start };

            while (queue.Count > 0)
            {
                var (x, y) = queue.Dequeue();
                connectedSet.Add((x, y));

                foreach (var (nx, ny) in new[] { (x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1) })
                {
                    if (allTiles.Contains((nx, ny)) && !visited.Contains((nx, ny)))
                    {
                        visited.Add((nx, ny));
                        queue.Enqueue((nx, ny));
                    }
                }
            }
        }
    }
}
