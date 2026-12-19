namespace Chain;
record ReturnRequest(decimal Amount,string Reason);
abstract class Handler {private Handler? next;public Handler SetNext(Handler h){next=h;return h;}protected abstract bool CanHandle(ReturnRequest r);public void HandleRequest(ReturnRequest r){if(r.Amount<=0||string.IsNullOrWhiteSpace(r.Reason))throw new ArgumentException("Некорректный запрос");if(CanHandle(r))Console.WriteLine(GetType().Name+": возврат принят");else if(next!=null)next.HandleRequest(r);else Console.WriteLine("Запрос не обработан: передан на ручное рассмотрение (демо)");}}
class ManagerHandler:Handler {protected override bool CanHandle(ReturnRequest r)=>r.Amount<=5000;}
class SupervisorHandler:Handler {protected override bool CanHandle(ReturnRequest r)=>r.Amount<=20000;}
class SupportHandler:Handler {protected override bool CanHandle(ReturnRequest r)=>r.Amount<=100000;}
static class Demo {public static void Run(){var h=new ManagerHandler();h.SetNext(new SupervisorHandler()).SetNext(new SupportHandler());foreach(var a in new decimal[]{1000,10000,50000,200000})h.HandleRequest(new(a,"Не подошел"));}}
