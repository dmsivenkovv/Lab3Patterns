namespace Commands;
class Lift { public int Floor{get;private set;}=1; public bool DoorOpen{get;private set;} public void Move(int delta){if(DoorOpen||Floor+delta<1||Floor+delta>10)throw new InvalidOperationException("Движение запрещено");Floor+=delta;} public void Door(bool open)=>DoorOpen=open; public void Restore(int floor,bool open){Floor=floor;DoorOpen=open;} }
abstract class Command(Lift lift) { protected Lift Lift=lift; private int floor; private bool open; public void Execute(){floor=Lift.Floor;open=Lift.DoorOpen;Apply();} protected abstract void Apply(); public void Undo()=>Lift.Restore(floor,open); }
class MoveUpCommand(Lift l):Command(l){protected override void Apply()=>Lift.Move(1);}
class MoveDownCommand(Lift l):Command(l){protected override void Apply()=>Lift.Move(-1);}
class OpenDoorCommand(Lift l):Command(l){protected override void Apply()=>Lift.Door(true);}
class CloseDoorCommand(Lift l):Command(l){protected override void Apply()=>Lift.Door(false);}
class CommandHistory { private readonly List<Command> history=new(); public void SaveCommand(Command command)=>history.Add(command); public Command GetCommand(int index)=>history[index]; public void ClearHistory()=>history.Clear(); public bool Undo(){if(history.Count==0)return false;history[^1].Undo();history.RemoveAt(history.Count-1);return true;} }
class LiftControl { public CommandHistory History{get;}=new(); public void Execute(Command c){c.Execute();History.SaveCommand(c);} public void Undo()=>History.Undo(); }
static class Demo { public static void Run(){var l=new Lift();var c=new LiftControl();c.Execute(new MoveUpCommand(l));c.Execute(new OpenDoorCommand(l));Console.WriteLine($"Этаж {l.Floor}, дверь {l.DoorOpen}");c.Undo();c.Undo();Console.WriteLine($"После отмены: {l.Floor}, {l.DoorOpen}");} }
