namespace Strategy;
abstract class PaymentStrategy { public abstract void ProcessPayment(decimal amount); }
class CardPayment : PaymentStrategy { public override void ProcessPayment(decimal amount)=>Console.WriteLine($"Карта: {amount} руб."); }
class PayPalPayment : PaymentStrategy { public override void ProcessPayment(decimal amount)=>Console.WriteLine($"PayPal: {amount} руб."); }
class CashPayment : PaymentStrategy { public override void ProcessPayment(decimal amount)=>Console.WriteLine($"Наличные при получении: {amount} руб."); }
class TransferPayment : PaymentStrategy { public override void ProcessPayment(decimal amount)=>Console.WriteLine($"Перевод при получении: {amount} руб."); }
interface ISberbankApi { void Register(decimal amount); }
class DemoSberbankApi : ISberbankApi { public void Register(decimal amount)=>Console.WriteLine($"Сбербанк Онлайн: тестовая регистрация {amount} руб. (без списания)"); }
class SberbankPayment(ISberbankApi api) : PaymentStrategy { public override void ProcessPayment(decimal amount)=>api.Register(amount); }
class Order(decimal amount, PaymentStrategy strategy) { private PaymentStrategy current=strategy; public void SetStrategy(PaymentStrategy value)=>current=value; public void Pay()=>current.ProcessPayment(amount); }
static class Demo { public static void Run(){ var o=new Order(1500,new CardPayment()); o.Pay(); foreach(var s in new PaymentStrategy[]{new PayPalPayment(),new CashPayment(),new TransferPayment(),new SberbankPayment(new DemoSberbankApi())}){o.SetStrategy(s);o.Pay();} } }
