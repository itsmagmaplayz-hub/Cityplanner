using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace CtyPlan2
{
    public class IsometricRenderer
    {
        private const int TileSize = 32; // base tile size in pixels
        private Canvas canvas;
        private List<Building>? buildings;

        public IsometricRenderer(Canvas canvas)
        {
            this.canvas = canvas;
        }

        // Check if a specific grid tile is occupied by a building
        public bool IsTileOccupiedByBuilding(int gx, int gy, List<Building> buildings)
        {
            foreach (var b in buildings)
            {
                if (gx >= b.X && gx < b.X + b.Width && gy >= b.Y && gy < b.Y + b.Depth)
                    return true;
            }
            return false;
        }

        // Convert grid coordinates (x, y) to isometric screen coordinates
        public Point GridToIso(int gx, int gy)
        {
            double x = (gx - gy) * (TileSize / 2.0);
            double y = (gx + gy) * (TileSize / 4.0);
            return new Point(x + 500, y + 100); // Offset for centering
        }

        // Convert isometric screen coordinates back to grid coordinates
        public (int gx, int gy) IsoToGrid(double sx, double sy)
        {
            // Reverse the offset
            double px = sx - 500;
            double py = sy - 100;

            // Inverse of the isometric transformation
            double gx = (px / (TileSize / 2.0) + py / (TileSize / 4.0)) / 2.0;
            double gy = (py / (TileSize / 4.0) - px / (TileSize / 2.0)) / 2.0;

            return ((int)Math.Round(gx), (int)Math.Round(gy));
        }

        public void DrawGrid(Tile[,] grid, int rows, int cols, ViewMode mode, List<Building> buildings)
        {
            canvas.Children.Clear();
            this.buildings = buildings;

            // Draw regular tiles (ground level) - skip tiles covered by buildings
            for (int x = 0; x < cols; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    if (IsTileOccupiedByBuilding(x, y, buildings))
                        continue; // Skip tiles occupied by buildings

                    if (grid[x, y].BaseType != TileType.BridgeRoad && grid[x, y].BaseType != TileType.BridgeRail)
                        DrawTile(grid[x, y], mode);
                }
            }

            // Draw bridges with elevation indicators
            for (int x = 0; x < cols; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    if (grid[x, y].BaseType == TileType.BridgeRoad || grid[x, y].BaseType == TileType.BridgeRail)
                        DrawBridge(x, y, grid[x, y].BaseType, mode);
                }
            }
        }

        private void DrawTile(Tile tile, ViewMode mode)
        {
            var pos = GridToIso(tile.X, tile.Y);
            int tw = TileSize;
            int th = TileSize / 2;

            // Always draw base layer (ground), even if empty
            var basePoly = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(pos.X + tw / 2, pos.Y),           // top
                    new Point(pos.X + tw, pos.Y + th / 2),     // right
                    new Point(pos.X + tw / 2, pos.Y + th),     // bottom
                    new Point(pos.X, pos.Y + th / 2)           // left
                },
                Stroke = new SolidColorBrush(Color.FromArgb(100, 100, 100, 100)),
                Fill = GetTileColor(tile.BaseType, mode),
                StrokeThickness = 1
            };

            basePoly.Opacity = GetTileOpacity(tile.BaseType, mode);
            if (!ShouldHideTile(tile.BaseType, mode))
                canvas.Children.Add(basePoly);

            // Draw upper layer (tunnels) on top
            if (tile.UpperType.HasValue)
            {
                var upperPoly = new Polygon
                {
                    Points = new PointCollection
                    {
                        new Point(pos.X + tw / 2, pos.Y - 8),           // top (elevated)
                        new Point(pos.X + tw, pos.Y + th / 2 - 8),
                        new Point(pos.X + tw / 2, pos.Y + th - 8),
                        new Point(pos.X, pos.Y + th / 2 - 8)
                    },
                    Stroke = new SolidColorBrush(Color.FromArgb(100, 200, 100, 100)),
                    Fill = GetTileColor(tile.UpperType.Value, mode),
                    StrokeThickness = 1.5
                };

                upperPoly.Opacity = GetTileOpacity(tile.UpperType.Value, mode);
                if (!ShouldHideTile(tile.UpperType.Value, mode))
                    canvas.Children.Add(upperPoly);
            }
        }

        private void DrawBridge(int gx, int gy, TileType type, ViewMode mode)
        {
            var pos = GridToIso(gx, gy);
            int tw = TileSize;
            int th = TileSize / 2;

            // Calculate bridge elevation (higher than ground)
            double elevationOffset = 20;

            // Get tile color
            var color = type == TileType.BridgeRoad
                ? new SolidColorBrush(Color.FromRgb(192, 192, 192))
                : new SolidColorBrush(Color.FromRgb(170, 85, 57));

            double opacity = GetTileOpacity(type, mode);

            // Draw support poles at two corners
            // Pole 1 - bottom left
            var pole1 = new Rectangle
            {
                Width = 4,
                Height = elevationOffset,
                Fill = new SolidColorBrush(Color.FromRgb(80, 80, 80)),
                Opacity = opacity
            };
            Canvas.SetLeft(pole1, pos.X + 2);
            Canvas.SetTop(pole1, pos.Y + th / 2);
            canvas.Children.Add(pole1);

            // Pole 2 - bottom right
            var pole2 = new Rectangle
            {
                Width = 4,
                Height = elevationOffset,
                Fill = new SolidColorBrush(Color.FromRgb(80, 80, 80)),
                Opacity = opacity
            };
            Canvas.SetLeft(pole2, pos.X + tw - 6);
            Canvas.SetTop(pole2, pos.Y + th / 2);
            canvas.Children.Add(pole2);

            // Draw bridge deck (elevated diamond)
            var bridge = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(pos.X + tw / 2, pos.Y - elevationOffset),              // top
                    new Point(pos.X + tw, pos.Y + th / 2 - elevationOffset),        // right
                    new Point(pos.X + tw / 2, pos.Y + th - elevationOffset),        // bottom
                    new Point(pos.X, pos.Y + th / 2 - elevationOffset)              // left
                },
                Stroke = Brushes.Black,
                StrokeThickness = 1.5,
                Fill = color,
                Opacity = opacity
            };
            canvas.Children.Add(bridge);

            // Draw bridge indicator text if in bridge view
            if (mode == ViewMode.Bridge)
            {
                var label = new TextBlock
                {
                    Text = "BRG",
                    Foreground = Brushes.Yellow,
                    FontSize = 7,
                    FontWeight = System.Windows.FontWeights.Bold,
                    TextAlignment = TextAlignment.Center,
                    Width = tw - 4,
                    Opacity = 1.0
                };
                Canvas.SetLeft(label, pos.X + 2);
                Canvas.SetTop(label, pos.Y + th / 2 - elevationOffset - 6);
                canvas.Children.Add(label);
            }
        }

        private SolidColorBrush GetTileColor(TileType type, ViewMode mode)
        {
            var color = type switch
            {
                TileType.Empty => new SolidColorBrush(Color.FromRgb(76, 153, 76)),      // Grass green
                TileType.Road => new SolidColorBrush(Color.FromRgb(150, 150, 150)),
                TileType.Rail => new SolidColorBrush(Color.FromRgb(139, 69, 19)),
                TileType.River => new SolidColorBrush(Color.FromRgb(64, 164, 223)),
                TileType.Park => new SolidColorBrush(Color.FromRgb(144, 238, 144)),
                TileType.TunnelRoad => new SolidColorBrush(Color.FromRgb(60, 60, 60)),
                TileType.TunnelRail => new SolidColorBrush(Color.FromRgb(40, 20, 10)),
                TileType.BridgeRoad => new SolidColorBrush(Color.FromRgb(192, 192, 192)),
                TileType.BridgeRail => new SolidColorBrush(Color.FromRgb(170, 85, 57)),
                _ => new SolidColorBrush(Color.FromRgb(76, 153, 76))
            };
            return color;
        }

        private double GetTileOpacity(TileType type, ViewMode mode)
        {
            return mode switch
            {
                ViewMode.Ground => (type == TileType.BridgeRoad || type == TileType.BridgeRail) ? 0.5 : 1.0,
                ViewMode.Bridge => (type == TileType.BridgeRoad || type == TileType.BridgeRail) ? 1.0 : 0.3,
                ViewMode.Tunnel => 1.0,
                _ => 1.0
            };
        }

        private bool ShouldHideTile(TileType type, ViewMode mode)
        {
            return mode switch
            {
                ViewMode.Ground => type == TileType.TunnelRoad || type == TileType.TunnelRail,
                ViewMode.Bridge => type == TileType.TunnelRoad || type == TileType.TunnelRail,
                ViewMode.Tunnel => type != TileType.TunnelRoad && type != TileType.TunnelRail,
                _ => false
            };
        }

        public void DrawBuildings(List<Building> buildings, ViewMode mode)
        {
            // Sort buildings by y then x for proper z-order (back to front, left to right)
            var sorted = new List<Building>(buildings);
            sorted.Sort((a, b) =>
            {
                int cmpY = a.Y.CompareTo(b.Y);
                return cmpY != 0 ? cmpY : a.X.CompareTo(b.X);
            });

            // Draw ground level buildings first (Living, Commercial)
            if (mode != ViewMode.Tunnel)
            {
                foreach (var b in sorted)
                {
                    if (b.Type != BuildingType.Industry)
                    {
                        DrawBuilding(b, mode);
                    }
                }
            }

            // Draw tunnels in tunnel view
            if (mode == ViewMode.Tunnel || mode == ViewMode.Normal)
            {
                foreach (var b in sorted)
                {
                    if (b.Type == BuildingType.Industry)
                        DrawTunnel(b);
                }
            }
        }

        private void DrawBuilding(Building b, ViewMode mode)
        {
            var pos = GridToIso(b.X, b.Y);
            var posBottomRight = GridToIso(b.X + b.Width, b.Y + b.Depth);

            double x = pos.X;
            double y = pos.Y;
            double width = (posBottomRight.X - pos.X);
            double height = (posBottomRight.Y - pos.Y) + (TileSize / 2);
            double extrusion = b.Floors * 8;

            // Determine opacity based on view mode
            double opacity = GetBuildingOpacity(b, mode);
            if (opacity <= 0) return;

            // Draw side face (darker)
            var side = new Polygon
            {
                Fill = Darken(b.Color, 0.5),
                Stroke = Brushes.Black,
                StrokeThickness = 0.5,
                Opacity = opacity
            };
            side.Points = new PointCollection
            {
                new Point(x + width, y + height / 2),
                new Point(x + width + extrusion / 2.5, y + height / 2 - extrusion / 2.5),
                new Point(x + width + extrusion / 2.5, y + height / 2 - extrusion / 2.5 + height),
                new Point(x + width, y + height / 2 + height)
            };
            canvas.Children.Add(side);

            // Draw top face (brightened)
            var top = new Polygon
            {
                Fill = Brighten(b.Color, 1.15),
                Stroke = Brushes.Black,
                StrokeThickness = 0.5,
                Opacity = opacity
            };
            top.Points = new PointCollection
            {
                new Point(x, y + height / 2),
                new Point(x + width, y + height / 2),
                new Point(x + width + extrusion / 2.5, y + height / 2 - extrusion / 2.5),
                new Point(x + extrusion / 2.5, y + height / 2 - extrusion / 2.5)
            };
            canvas.Children.Add(top);

            // Draw front face (main color)
            var face = new Polygon
            {
                Fill = b.Color,
                Stroke = b.IsSelected ? Brushes.Yellow : Brushes.Black,
                StrokeThickness = b.IsSelected ? 3 : 1,
                Opacity = opacity
            };
            face.Points = new PointCollection
            {
                new Point(x, y),
                new Point(x + width, y),
                new Point(x + width, y + height / 2 + height),
                new Point(x, y + height / 2 + height)
            };
            canvas.Children.Add(face);

            // Draw windows if building is large enough
            if (width > 20 && height > 20)
            {
                DrawWindows(x, y, width, height / 2 + height, opacity);
            }

            // Draw label
            var label = new TextBlock
            {
                Text = $"{b.Type}\n{b.Width}×{b.Depth}",
                Foreground = Brushes.White,
                FontSize = 8,
                TextAlignment = TextAlignment.Center,
                Width = Math.Max(width - 4, 30),
                Opacity = opacity
            };
            Canvas.SetLeft(label, x + 2);
            Canvas.SetTop(label, y + height / 4);
            canvas.Children.Add(label);
        }

        private void DrawWindows(double x, double y, double width, double height, double opacity)
        {
            // Simple window grid pattern
            int cols = Math.Max(1, (int)(width / 15));
            int rows = Math.Max(1, (int)(height / 20));

            for (int i = 0; i < cols; i++)
            {
                for (int j = 0; j < rows; j++)
                {
                    double wx = x + 4 + i * (width / (cols + 1));
                    double wy = y + 4 + j * (height / (rows + 1));
                    var window = new Rectangle
                    {
                        Width = Math.Max(3, (width / (cols + 2)) - 1),
                        Height = Math.Max(2, (height / (rows + 2)) - 1),
                        Fill = new SolidColorBrush(Color.FromArgb((byte)(255 * opacity), 200, 220, 255)),
                        Opacity = opacity * 0.7
                    };
                    Canvas.SetLeft(window, wx);
                    Canvas.SetTop(window, wy);
                    canvas.Children.Add(window);
                }
            }
        }

        private void DrawTunnel(Building b)
        {
            var pos = GridToIso(b.X, b.Y);
            var posBottomRight = GridToIso(b.X + b.Width, b.Y + b.Depth);

            double x = pos.X;
            double y = pos.Y;
            double width = (posBottomRight.X - pos.X);
            double height = (posBottomRight.Y - pos.Y) + (TileSize / 2);

            // Draw tunnel entrance as dark chamber
            var entrance = new Polygon
            {
                Fill = new SolidColorBrush(Color.FromRgb(20, 20, 30)),
                Stroke = new SolidColorBrush(Color.FromRgb(100, 100, 100)),
                StrokeThickness = 2
            };
            entrance.Points = new PointCollection
            {
                new Point(x, y),
                new Point(x + width, y),
                new Point(x + width, y + height / 2 + height),
                new Point(x, y + height / 2 + height)
            };
            canvas.Children.Add(entrance);

            // Draw tunnel indicator (grid pattern)
            for (int i = 1; i < 3; i++)
            {
                var line = new Line
                {
                    X1 = x + (width / 3) * i,
                    Y1 = y,
                    X2 = x + (width / 3) * i,
                    Y2 = y + height / 2 + height,
                    Stroke = new SolidColorBrush(Color.FromArgb(80, 255, 150, 0)),
                    StrokeThickness = 1
                };
                canvas.Children.Add(line);
            }

            for (int i = 1; i < 4; i++)
            {
                var line = new Line
                {
                    X1 = x,
                    Y1 = y + (height / 2 + height) * i / 4,
                    X2 = x + width,
                    Y2 = y + (height / 2 + height) * i / 4,
                    Stroke = new SolidColorBrush(Color.FromArgb(80, 255, 150, 0)),
                    StrokeThickness = 1
                };
                canvas.Children.Add(line);
            }

            // Label
            var label = new TextBlock
            {
                Text = "TUNNEL",
                Foreground = new SolidColorBrush(Color.FromArgb(200, 255, 150, 0)),
                FontSize = 10,
                FontWeight = System.Windows.FontWeights.Bold,
                TextAlignment = TextAlignment.Center,
                Width = width,
                Opacity = 0.8
            };
            Canvas.SetLeft(label, x);
            Canvas.SetTop(label, y + height / 4);
            canvas.Children.Add(label);
        }

        private double GetBuildingOpacity(Building b, ViewMode mode)
        {
            return mode switch
            {
                ViewMode.Bridge => 0.3,
                ViewMode.Ground => 1.0,
                ViewMode.Tunnel => 0.0,
                _ => 1.0
            };
        }

        private SolidColorBrush Darken(SolidColorBrush b, double factor)
        {
            var c = b.Color;
            return new SolidColorBrush(Color.FromRgb(
                (byte)(c.R * factor), (byte)(c.G * factor), (byte)(c.B * factor)));
        }

        private SolidColorBrush Brighten(SolidColorBrush b, double factor)
        {
            var c = b.Color;
            byte clamp(int v) => (byte)Math.Min(255, v);
            return new SolidColorBrush(Color.FromRgb(
                clamp((int)(c.R * factor + 15)),
                clamp((int)(c.G * factor + 15)),
                clamp((int)(c.B * factor + 15))));
        }

        public void DrawTilePreview(int gx, int gy, bool canPlace)
        {
            var pos = GridToIso(gx, gy);
            int tw = TileSize;
            int th = TileSize / 2;

            var previewPoly = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(pos.X + tw / 2, pos.Y),           // top
                    new Point(pos.X + tw, pos.Y + th / 2),     // right
                    new Point(pos.X + tw / 2, pos.Y + th),     // bottom
                    new Point(pos.X, pos.Y + th / 2)           // left
                },
                Stroke = canPlace ? Brushes.Blue : Brushes.Red,
                Fill = canPlace 
                    ? new SolidColorBrush(Color.FromArgb(40, 100, 150, 255))
                    : new SolidColorBrush(Color.FromArgb(40, 255, 100, 100)),
                StrokeThickness = 2,
                Opacity = 0.6
            };
            
            canvas.Children.Add(previewPoly);
        }

        public void DrawBuildingPreview(int gx, int gy, int width, int depth, bool canPlace)
        {
            var pos = GridToIso(gx, gy);
            var posBottomRight = GridToIso(gx + width, gy + depth);

            double x = pos.X;
            double y = pos.Y;
            double buildWidth = (posBottomRight.X - pos.X);
            double buildHeight = (posBottomRight.Y - pos.Y) + (TileSize / 2);

            var strokeColor = canPlace ? Brushes.Blue : Brushes.Red;
            var fillColor = canPlace 
                ? new SolidColorBrush(Color.FromArgb(30, 100, 150, 255))
                : new SolidColorBrush(Color.FromArgb(30, 255, 100, 100));

            // Draw front face preview
            var preview = new Polygon
            {
                Fill = fillColor,
                Stroke = strokeColor,
                StrokeThickness = 2,
                Opacity = 0.5
            };
            preview.Points = new PointCollection
            {
                new Point(x, y),
                new Point(x + buildWidth, y),
                new Point(x + buildWidth, y + buildHeight / 2 + buildHeight),
                new Point(x, y + buildHeight / 2 + buildHeight)
            };
            canvas.Children.Add(preview);

            // Draw outline of footprint
            for (int ix = gx; ix < gx + width; ix++)
            {
                for (int iy = gy; iy < gy + depth; iy++)
                {
                    var tilePos = GridToIso(ix, iy);
                    int tw = TileSize;
                    int th = TileSize / 2;

                    var tilePoly = new Polygon
                    {
                        Points = new PointCollection
                        {
                            new Point(tilePos.X + tw / 2, tilePos.Y),
                            new Point(tilePos.X + tw, tilePos.Y + th / 2),
                            new Point(tilePos.X + tw / 2, tilePos.Y + th),
                            new Point(tilePos.X, tilePos.Y + th / 2)
                        },
                        Stroke = strokeColor,
                        Fill = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0)),
                        StrokeThickness = 1,
                        Opacity = 0.4
                    };
                    canvas.Children.Add(tilePoly);
                }
            }
        }
    }
}
