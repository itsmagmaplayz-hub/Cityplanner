using System.Text.Json;
using System.IO;

namespace CtyPlan2
{
    public class MapManager
    {
        public static MapState SerializeMap(Tile[,] grid, List<Building> buildings, int cols, int rows)
        {
            var state = new MapState { Width = cols, Height = rows };

            // Serialize buildings
            foreach (var b in buildings)
            {
                state.Buildings.Add(new SerializableBuilding
                {
                    X = b.X,
                    Y = b.Y,
                    Width = b.Width,
                    Depth = b.Depth,
                    Floors = b.Floors,
                    Type = b.Type.ToString(),
                    Form = b.Form.ToString(),
                    ColorR = b.Color.Color.R,
                    ColorG = b.Color.Color.G,
                    ColorB = b.Color.Color.B
                });
            }

            // Serialize non-empty tiles
            for (int x = 0; x < cols; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    if (grid[x, y].BaseType != TileType.Empty || grid[x, y].UpperType.HasValue)
                    {
                        state.Tiles.Add(new SerializableTile 
                        { 
                            X = x, 
                            Y = y, 
                            BaseType = grid[x, y].BaseType.ToString(),
                            UpperType = grid[x, y].UpperType?.ToString()
                        });
                    }
                }
            }

            return state;
        }

        public static void DeserializeMap(MapState state, out Tile[,] grid, out List<Building> buildings)
        {
            int cols = state.Width;
            int rows = state.Height;
            grid = new Tile[cols, rows];
            buildings = new List<Building>();

            // Initialize grid
            for (int x = 0; x < cols; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    grid[x, y] = new Tile { X = x, Y = y, Type = TileType.Empty };
                }
            }

            // Deserialize tiles
            foreach (var t in state.Tiles)
            {
                if (Enum.TryParse<TileType>(t.BaseType, out var baseType))
                {
                    grid[t.X, t.Y].BaseType = baseType;
                    
                    if (!string.IsNullOrEmpty(t.UpperType) && Enum.TryParse<TileType>(t.UpperType, out var upperType))
                    {
                        grid[t.X, t.Y].UpperType = upperType;
                    }
                }
            }

            // Deserialize buildings
            foreach (var sb in state.Buildings)
            {
                if (Enum.TryParse<BuildingType>(sb.Type, out var btype) &&
                    Enum.TryParse<BuildingForm>(sb.Form, out var form))
                {
                    var color = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(
                            (byte)sb.ColorR, (byte)sb.ColorG, (byte)sb.ColorB));

                    buildings.Add(new Building
                    {
                        X = sb.X,
                        Y = sb.Y,
                        Width = sb.Width,
                        Depth = sb.Depth,
                        Floors = sb.Floors,
                        Type = btype,
                        Form = form,
                        Color = color
                    });
                }
            }
        }

        public static void SaveToFile(string path, MapState state)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(state, options);
            File.WriteAllText(path, json);
        }

        public static MapState LoadFromFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Map file not found: {path}");

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<MapState>(json) ?? new MapState();
        }
    }
}
