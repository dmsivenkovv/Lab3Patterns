namespace Mediators;
abstract class Mediator {public abstract void Notify(Component sender,string message);}
abstract class Component(Mediator mediator){public void Send(string message)=>mediator.Notify(this,message);public virtual void Receive(string message)=>Console.WriteLine(GetType().Name+": "+message);}
class Client(Mediator m):Component(m){}
class Manager(Mediator m):Component(m){}
class Warehouse(Mediator m):Component(m){}
class OrderMediator:Mediator {public Client Client{get;} public Manager Manager{get;} public Warehouse Warehouse{get;} public OrderMediator(){Client=new(this);Manager=new(this);Warehouse=new(this);} public override void Notify(Component sender,string message){if(string.IsNullOrWhiteSpace(message)||message.Length>500)throw new ArgumentException("Некорректное сообщение");if(ReferenceEquals(sender,Client))Manager.Receive(message);else if(ReferenceEquals(sender,Manager))Warehouse.Receive(message);else if(ReferenceEquals(sender,Warehouse)){Manager.Receive(message);Client.Receive(message);}else throw new UnauthorizedAccessException();}}
static class Demo {public static void Run(){var m=new OrderMediator();m.Client.Send("Новый заказ");m.Manager.Send("Собрать заказ");m.Warehouse.Send("Заказ собран");}}
