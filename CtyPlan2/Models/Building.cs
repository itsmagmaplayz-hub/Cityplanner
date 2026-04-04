using System.Windows.Media;

namespace CtyPlan2
{
    public enum BuildingType
    {
        Living,
        Commercial,
        Industry
    }

    public class Building
    {
        // grid coordinates
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; } = 1; // in grid squares
        public int Depth { get; set; } = 1; // in grid squares
        public int Floors { get; set; } = 1;
        public BuildingType Type { get; set; } = BuildingType.Living;
        public BuildingForm Form { get; set; } = BuildingForm.Rectangle;
        public SolidColorBrush Color { get; set; }
        
        // For drag/resize operations
        public bool IsSelected { get; set; }

        public Building()
        {
            Color = new SolidColorBrush(System.Windows.Media.Color.FromRgb(120, 180, 200));
        }
    }
}
