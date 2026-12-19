namespace States;
abstract class OrderState { public abstract OrderState ProcessOrder(); public abstract string GetStatus(); public virtual OrderState Cancel()=>throw new InvalidOperationException("Отмена запрещена"); }
class NewState:OrderState { public override OrderState ProcessOrder()=>new ProcessingState(); public override string GetStatus()=>"Новый"; public override OrderState Cancel()=>new CancelledState(); }
class ProcessingState:OrderState { public override OrderState ProcessOrder()=>new ShippedState(); public override string GetStatus()=>"В обработке"; public override OrderState Cancel()=>new CancelledState(); }
class ShippedState:OrderState { public override OrderState ProcessOrder()=>new DeliveredState(); public override string GetStatus()=>"Отправлен"; }
class DeliveredState:OrderState { public override OrderState ProcessOrder()=>this; public override string GetStatus()=>"Доставлен"; }
class CancelledState:OrderState { public override OrderState ProcessOrder()=>this; public override string GetStatus()=>"Отменен"; }
class Order { private OrderState state=new NewState(); public void ProcessOrder()=>state=state.ProcessOrder(); public void Cancel()=>state=state.Cancel(); public string GetStatus()=>state.GetStatus(); }
static class Demo { public static void Run(){var o=new Order();for(int i=0;i<5;i++){Console.WriteLine(o.GetStatus());o.ProcessOrder();}var c=new Order();c.Cancel();Console.WriteLine(c.GetStatus());} }
