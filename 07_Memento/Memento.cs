namespace Mementos;
class Memento(IEnumerable<string> items){private readonly string[] snapshot=items.ToArray();public string[] Restore()=>snapshot.ToArray();}
class ShoppingCart { private List<string> items=new(); public void Add(string p)=>items.Add(p); public void Remove(string p)=>items.Remove(p); public Memento Save()=>new(items); public void Restore(Memento m)=>items=m.Restore().ToList(); public void Print()=>Console.WriteLine(string.Join(", ",items)); }
class Caretaker { private readonly Stack<Memento> history=new(); public void Save(ShoppingCart c)=>history.Push(c.Save()); public bool Undo(ShoppingCart c){if(!history.TryPop(out var m))return false;c.Restore(m);return true;} }
static class Demo { public static void Run(){var c=new ShoppingCart();var h=new Caretaker();c.Add("Телевизор");h.Save(c);c.Add("Книга");c.Print();h.Undo(c);c.Print();} }
