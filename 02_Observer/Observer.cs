namespace Observer;
interface IObserver { void Update(string status); }
class ClientNotification:IObserver { public void Update(string s)=>Console.WriteLine("Клиент: "+s); }
class ManagerNotification:IObserver { public void Update(string s)=>Console.WriteLine("Менеджер: "+s); }
class AnalyticsSystem:IObserver { public void Update(string s)=>Console.WriteLine("Аналитика: "+s); }
class Order { private readonly List<IObserver> observers=new(); public string Status{get;private set;}="Новый"; public void AddObserver(IObserver o){if(!observers.Contains(o))observers.Add(o);} public void RemoveObserver(IObserver o)=>observers.Remove(o); public void NotifyObservers(){foreach(var o in observers.ToArray())o.Update(Status);} public void SetStatus(string s){if(s==Status)return;Status=s;NotifyObservers();} }
static class Demo { public static void Run(){var o=new Order();var c=new ClientNotification();o.AddObserver(c);o.AddObserver(new ManagerNotification());o.AddObserver(new AnalyticsSystem());foreach(var s in new[]{"Оформлен","Проверен","В обработке","Отправлен","Доставлен"})o.SetStatus(s);o.RemoveObserver(c);} }
