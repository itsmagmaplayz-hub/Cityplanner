namespace CtyPlan2
{
    public abstract class Command
    {
        public abstract void Execute();
        public abstract void Undo();
    }

    public class PlaceBuildingCommand : Command
    {
        private List<Building> buildings;
        private Building building;

        public PlaceBuildingCommand(List<Building> buildings, Building building)
        {
            this.buildings = buildings;
            this.building = building;
        }

        public override void Execute() => buildings.Add(building);
        public override void Undo() => buildings.Remove(building);
    }

    public class RemoveBuildingCommand : Command
    {
        private List<Building> buildings;
        private Building building;
        private int index;

        public RemoveBuildingCommand(List<Building> buildings, Building building)
        {
            this.buildings = buildings;
            this.building = building;
            this.index = buildings.IndexOf(building);
        }

        public override void Execute() => buildings.Remove(building);
        public override void Undo() => buildings.Insert(index, building);
    }

    public class PlaceTileCommand : Command
    {
        private Tile tile;
        private TileType oldBaseType;
        private TileType? oldUpperType;
        private TileType newBaseType;
        private TileType? newUpperType;

        public PlaceTileCommand(Tile tile, TileType oldBaseType, TileType? oldUpperType)
        {
            this.tile = tile;
            this.oldBaseType = oldBaseType;
            this.oldUpperType = oldUpperType;
            this.newBaseType = tile.BaseType;
            this.newUpperType = tile.UpperType;
        }

        public override void Execute()
        {
            tile.BaseType = newBaseType;
            tile.UpperType = newUpperType;
        }

        public override void Undo()
        {
            tile.BaseType = oldBaseType;
            tile.UpperType = oldUpperType;
        }
    }

    public class CommandHistory
    {
        private Stack<Command> undoStack = new();
        private Stack<Command> redoStack = new();

        public void Execute(Command command)
        {
            command.Execute();
            undoStack.Push(command);
            redoStack.Clear();
        }

        public void Undo()
        {
            if (undoStack.Count > 0)
            {
                var cmd = undoStack.Pop();
                cmd.Undo();
                redoStack.Push(cmd);
            }
        }

        public void Redo()
        {
            if (redoStack.Count > 0)
            {
                var cmd = redoStack.Pop();
                cmd.Execute();
                undoStack.Push(cmd);
            }
        }

        public void Clear()
        {
            undoStack.Clear();
            redoStack.Clear();
        }

        public bool CanUndo => undoStack.Count > 0;
        public bool CanRedo => redoStack.Count > 0;
    }
}
