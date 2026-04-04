# CtyPlan2 - City Planner (WPF C#)

Advanced 2.5D city planning application with isometric rendering.

## Features

- **Isometric 2.5D rendering**: All buildings rendered in isometric projection with proper depth
- **Building placement** with custom properties:
  - Types: Living (blue), Commercial (orange), Industry (gray)
  - Shapes: Rectangle, L-Shape, Circle
  - Customizable width (1-N), depth (1-N), and floors (1-N)
  - Drag to move buildings with grid snapping
  
- **Infrastructure elements**:
  - Roads (gray)
  - Rails (brown) with automatic connectivity tracking
  - Tunnels (road, rail) - shown as dark circles
  - Bridges (road, rail) - shown in light gray
  - Rivers (blue)
  - Parks (green)
  
- **Advanced features**:
  - **Undo/Redo** system with command pattern
  - **Save/Load maps** to/from JSON format
  - **Road network** connectivity (automatic flood-fill tracking)
  - **Building selection** - click any building to select/drag it
  - **Grid snapping** for precise placement

## Grid Scale

- 1 grid square = 5 m²

## Controls

- **Place Building**: Select from toolbar, set properties, click grid to place
- **Click building**: Select and drag to move it
- **Place tiles**: Select road/rail/etc from toolbar, click to place single tiles
- **Save Map**: Export current map as JSON
- **Load Map**: Import previously saved JSON map
- **Undo/Redo**: Navigate command history
- **Clear All**: Reset map to empty state

## Building & Run

### Prerequisites
- .NET 6 SDK or later (Windows)
- Visual Studio 2022 or VS Code

### From Visual Studio
1. Open `CtyPlan2.csproj`
2. Press F5 or Build → Run

### From Command Line
```powershell
cd "path\to\CtyPlan2"
dotnet build
dotnet run
```

## Architecture

- **Models/**
  - `Tile.cs`: Grid tile with type (Road, Rail, River, etc.)
  - `Building.cs`: Building entity with position, dimensions, type, shape, and color
  - `BuildingForm.cs`: Enum for building shapes (Rectangle, LShape, Circle)
  - `RoadNetwork.cs`: Flood-fill connectivity tracking for roads and rails
  - `MapState.cs`: Serializable map format
  - `CommandHistory.cs`: Undo/redo implementation using command pattern
  - `MapManager.cs`: JSON serialization/deserialization

- **Rendering/**
  - `IsometricRenderer.cs`: Isometric projection and drawing logic

- **MainWindow.xaml/cs**: UI and event handling

## Future Enhancements

- Terrain height variations (elevation map)
- Zone designations and statistics
- Population simulation
- Traffic flow analysis
- Multiple map layers
- Building destruction/removal
- Network pathfinding visualization
- Import/export to external formats (PNG, SVG)
- Performance optimization for large maps

