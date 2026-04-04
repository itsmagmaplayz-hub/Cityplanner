using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace CtyPlan2
{
    public partial class MainWindow : Window
    {
        const int cols = 60;
        const int rows = 40;
        const int TileSize = 32;

        private Tile[,]? grid = new Tile[cols, rows];
        private List<Building> buildings = new List<Building>();
        private CommandHistory history = new CommandHistory();
        private RoadNetwork roadNetwork = new RoadNetwork();
        private IsometricRenderer? renderer;
        private ViewMode currentViewMode = ViewMode.Normal;

        private Building? selectedBuilding = null;
        private Point lastMousePos;
        private Point currentMousePos;
        private (int gx, int gy) currentGridPos = (-1, -1);

        public MainWindow()
        {
            InitializeComponent();
            renderer = new IsometricRenderer(MainCanvas);
            InitGrid();
            Redraw();
            MainCanvas.MouseMove += MainCanvas_MouseMove;
            MainCanvas.MouseLeftButtonUp += MainCanvas_MouseLeftButtonUp;
        }

        private void InitGrid()
        {
            for (int x = 0; x < cols; x++)
                for (int y = 0; y < rows; y++)
                    grid[x, y] = new Tile { X = x, Y = y, Type = TileType.Empty };
        }

        private void Redraw()
        {
            if (grid != null && renderer != null)
            {
                renderer.DrawGrid(grid, rows, cols, currentViewMode, buildings);
                renderer.DrawBuildings(buildings, currentViewMode);
                
                // Draw ghost preview if mouse is over canvas
                if (currentGridPos.gx >= 0 && currentGridPos.gx < cols && currentGridPos.gy >= 0 && currentGridPos.gy < rows)
                {
                    var toolItem = ToolCombo.SelectedItem as System.Windows.Controls.ComboBoxItem;
                    var tool = toolItem?.Content.ToString() ?? "";
                    
                    if (tool == "Place Building")
                    {
                        if (!int.TryParse(InputWidth.Text, out int bw)) bw = 1;
                        if (!int.TryParse(InputDepth.Text, out int bd)) bd = 1;
                        bool canPlace = CanPlaceBuilding(currentGridPos.gx, currentGridPos.gy, bw, bd);
                        renderer.DrawBuildingPreview(currentGridPos.gx, currentGridPos.gy, bw, bd, canPlace);
                    }
                    else
                    {
                        bool canPlace = CanPlaceTile(currentGridPos.gx, currentGridPos.gy);
                        renderer.DrawTilePreview(currentGridPos.gx, currentGridPos.gy, canPlace);
                    }
                }
            }
        }
        
        private bool CanPlaceBuilding(int gx, int gy, int width, int depth)
        {
            // Check if building would overlap with existing buildings or infrastructure
            for (int x = gx; x < gx + width && x < cols; x++)
            {
                for (int y = gy; y < gy + depth && y < rows; y++)
                {
                    // Check for building overlap
                    if (buildings.Any(b => x >= b.X && x < b.X + b.Width && y >= b.Y && y < b.Y + b.Depth))
                        return false;
                    
                    // Check for infrastructure
                    if (grid != null && grid[x, y].BaseType != TileType.Empty)
                        return false;
                }
            }
            return true;
        }
        
        private bool CanPlaceTile(int gx, int gy)
        {
            if (grid == null || gx < 0 || gx >= cols || gy < 0 || gy >= rows) return false;
            
            // Check if there's a building at this location
            if (buildings.Any(b => gx >= b.X && gx < b.X + b.Width && gy >= b.Y && gy < b.Y + b.Depth))
                return false;
            
            return true;
        }

        private void MainCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (renderer == null) return;
            var p = e.GetPosition(MainCanvas);
            lastMousePos = p;
            var (gx, gy) = renderer.IsoToGrid(p.X, p.Y);

            // Check if clicking on a building
            selectedBuilding = buildings.FirstOrDefault(b =>
                gx >= b.X && gx < b.X + b.Width &&
                gy >= b.Y && gy < b.Y + b.Depth);

            if (selectedBuilding != null)
            {
                selectedBuilding.IsSelected = true;
                Redraw();
                return;
            }

            var toolItem = ToolCombo.SelectedItem as System.Windows.Controls.ComboBoxItem;
            var tool = toolItem?.Content.ToString() ?? "";
            if (tool == "Place Building")
            {
                PlaceBuilding(gx, gy);
            }
            else
            {
                PlaceTile(gx, gy, tool);
            }
        }

        private void MainCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (renderer == null) return;
            
            currentMousePos = e.GetPosition(MainCanvas);
            var (gx, gy) = renderer.IsoToGrid(currentMousePos.X, currentMousePos.Y);
            
            // Clamp to grid bounds
            gx = Math.Max(0, Math.Min(cols - 1, gx));
            gy = Math.Max(0, Math.Min(rows - 1, gy));
            currentGridPos = (gx, gy);
            
            if (e.LeftButton == MouseButtonState.Pressed && selectedBuilding != null)
            {
                selectedBuilding.X = gx;
                selectedBuilding.Y = gy;
            }
            
            Redraw();
        }

        private void MainCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (selectedBuilding != null)
            {
                selectedBuilding.IsSelected = false;
                Redraw();
                selectedBuilding = null;
            }
        }

        private void PlaceBuilding(int gx, int gy)
        {
            if (!int.TryParse(InputWidth.Text, out int bw)) bw = 1;
            if (!int.TryParse(InputDepth.Text, out int bd)) bd = 1;
            if (!int.TryParse(InputFloors.Text, out int bf)) bf = 1;

            bw = Math.Max(1, bw);
            bd = Math.Max(1, bd);
            bf = Math.Max(1, bf);

            var typeItem = TypeCombo.SelectedItem as System.Windows.Controls.ComboBoxItem;
            var typeStr = typeItem?.Content.ToString() ?? "Living";
            Enum.TryParse(typeStr, out BuildingType btype);

            var formItem = FormCombo.SelectedItem as System.Windows.Controls.ComboBoxItem;
            var formStr = formItem?.Content.ToString() ?? "Rectangle";
            Enum.TryParse(formStr, out BuildingForm form);

            var color = btype switch
            {
                BuildingType.Living => new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 180, 240)),
                BuildingType.Commercial => new SolidColorBrush(System.Windows.Media.Color.FromRgb(240, 170, 80)),
                BuildingType.Industry => new SolidColorBrush(System.Windows.Media.Color.FromRgb(200, 200, 200)),
                _ => new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 180, 180))
            };

            var b = new Building
            {
                X = gx,
                Y = gy,
                Width = bw,
                Depth = bd,
                Floors = bf,
                Type = btype,
                Form = form,
                Color = color
            };

            var cmd = new PlaceBuildingCommand(buildings, b);
            history.Execute(cmd);
            Redraw();
        }

        private void PlaceTile(int gx, int gy, string tool)
        {
            if (grid == null || gx < 0 || gx >= cols || gy < 0 || gy >= rows) return;

            TileType tt = tool switch
            {
                "Road" => TileType.Road,
                "Rail" => TileType.Rail,
                "Tunnel (Road)" => TileType.TunnelRoad,
                "Tunnel (Rail)" => TileType.TunnelRail,
                "Bridge (Road)" => TileType.BridgeRoad,
                "Bridge (Rail)" => TileType.BridgeRail,
                "River" => TileType.River,
                "Park" => TileType.Park,
                _ => TileType.Empty
            };

            var tile = grid[gx, gy];
            TileType oldBaseType = tile.BaseType;
            TileType? oldUpperType = tile.UpperType;

            // Handle stacking: tunnels can go on top of bridges/roads
            if (tt == TileType.TunnelRoad || tt == TileType.TunnelRail)
            {
                // Tunnels go to upper layer, preserve base
                tile.UpperType = tt;
            }
            else if (tt == TileType.BridgeRoad || tt == TileType.BridgeRail)
            {
                // Bridges replace base unless there's a tunnel
                tile.BaseType = tt;
                // Keep tunnel on upper layer if it exists
            }
            else
            {
                // Regular infrastructure replaces everything
                tile.BaseType = tt;
                tile.UpperType = null;
            }

            var cmd = new PlaceTileCommand(tile, oldBaseType, oldUpperType);
            history.Execute(cmd);
            roadNetwork.RecalculateConnectivity(grid, cols, rows);
            Redraw();
        }

        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            buildings.Clear();
            InitGrid();
            history.Clear();
            Redraw();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (grid == null) return;
            var dlg = new Microsoft.Win32.SaveFileDialog { Filter = "JSON Map Files (*.json)|*.json" };
            if (dlg.ShowDialog() == true)
            {
                var state = MapManager.SerializeMap(grid, buildings, cols, rows);
                MapManager.SaveToFile(dlg.FileName, state);
                Title = $"CtyPlan2 - {System.IO.Path.GetFileName(dlg.FileName)}";
            }
        }

        private void LoadBtn_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "JSON Map Files (*.json)|*.json" };
            if (dlg.ShowDialog() == true)
            {
                var state = MapManager.LoadFromFile(dlg.FileName);
                MapManager.DeserializeMap(state, out grid, out buildings);
                history.Clear();
                roadNetwork.RecalculateConnectivity(grid, cols, rows);
                Title = $"CtyPlan2 - {System.IO.Path.GetFileName(dlg.FileName)}";
                Redraw();
            }
        }

        private void UndoBtn_Click(object sender, RoutedEventArgs e)
        {
            if (grid == null) return;
            history.Undo();
            roadNetwork.RecalculateConnectivity(grid, cols, rows);
            Redraw();
        }

        private void RedoBtn_Click(object sender, RoutedEventArgs e)
        {
            if (grid == null) return;
            history.Redo();
            roadNetwork.RecalculateConnectivity(grid, cols, rows);
            Redraw();
        }

        private void NormalViewBtn_Click(object sender, RoutedEventArgs e)
        {
            currentViewMode = ViewMode.Normal;
            UpdateViewModeButtons();
            ViewInfoText.Text = "Normal: All elements visible";
            Redraw();
        }

        private void GroundViewBtn_Click(object sender, RoutedEventArgs e)
        {
            currentViewMode = ViewMode.Ground;
            UpdateViewModeButtons();
            ViewInfoText.Text = "Ground: Bridges semi-transparent, tunnels hidden";
            Redraw();
        }

        private void BridgeViewBtn_Click(object sender, RoutedEventArgs e)
        {
            currentViewMode = ViewMode.Bridge;
            UpdateViewModeButtons();
            ViewInfoText.Text = "Bridge: Bridges highlighted, others dim, tunnels hidden";
            Redraw();
        }

        private void TunnelViewBtn_Click(object sender, RoutedEventArgs e)
        {
            currentViewMode = ViewMode.Tunnel;
            UpdateViewModeButtons();
            ViewInfoText.Text = "Tunnel: Only tunnels visible";
            Redraw();
        }

        private void UpdateViewModeButtons()
        {
            NormalViewBtn.Background = currentViewMode == ViewMode.Normal ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 100, 100));
            GroundViewBtn.Background = currentViewMode == ViewMode.Ground ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 100, 100));
            BridgeViewBtn.Background = currentViewMode == ViewMode.Bridge ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 100, 100));
            TunnelViewBtn.Background = currentViewMode == ViewMode.Tunnel ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 100, 100));
        }
    }
}
