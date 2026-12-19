namespace Template;
abstract class OrderProcessing { public void ProcessOrder(){SelectProduct();Checkout();Pay();Deliver();} protected virtual void SelectProduct()=>Console.WriteLine("Выбор товара"); protected virtual void Checkout()=>Console.WriteLine("Оформление"); protected virtual void Pay()=>Console.WriteLine("Оплата"); protected abstract void Deliver(); }
class StandardOrderProcessing:OrderProcessing { protected override void Deliver()=>Console.WriteLine("Стандартная доставка"); }
class ExpressOrderProcessing:OrderProcessing { protected override void Deliver()=>Console.WriteLine("Экспресс-доставка"); }
class PrepaidOrderProcessing:OrderProcessing { protected override void Pay()=>Console.WriteLine("Проверка предоплаты (демо)"); protected override void Deliver()=>Console.WriteLine("Доставка предоплаченного заказа"); }
class Order(OrderProcessing processing){public void Process()=>processing.ProcessOrder();}
static class Demo { public static void Run(){foreach(var p in new OrderProcessing[]{new StandardOrderProcessing(),new ExpressOrderProcessing(),new PrepaidOrderProcessing()})new Order(p).Process();} }
