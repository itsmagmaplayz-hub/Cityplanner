using System.Text.Json.Serialization;

namespace CtyPlan2
{
    [Serializable]
    public class SerializableBuilding
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Depth { get; set; }
        public int Floors { get; set; }
        public string Type { get; set; } = "Living";
        public string Form { get; set; } = "Rectangle";
        public int ColorR { get; set; }
        public int ColorG { get; set; }
        public int ColorB { get; set; }
    }

    [Serializable]
    public class SerializableTile
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string BaseType { get; set; } = "Empty";
        public string? UpperType { get; set; }
    }

    [Serializable]
    public class MapState
    {
        public int Width { get; set; } = 60;
        public int Height { get; set; } = 40;
        public List<SerializableBuilding> Buildings { get; set; } = new();
        public List<SerializableTile> Tiles { get; set; } = new();
    }
}
