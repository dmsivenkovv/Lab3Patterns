namespace Visitors;
interface IElement { decimal Accept(Visitor v); }
record Product(decimal Price,decimal Weight):IElement {public decimal Accept(Visitor v)=>v.VisitProduct(this);}
record Box(IReadOnlyList<IElement> Items):IElement {public decimal Accept(Visitor v)=>v.VisitBox(this);}
record Discount(decimal Amount):IElement {public decimal Accept(Visitor v)=>v.VisitDiscount(this);}
record Tax(decimal Amount):IElement {public decimal Accept(Visitor v)=>v.VisitTax(this);}
abstract class Visitor {public abstract decimal VisitProduct(Product p);public virtual decimal VisitBox(Box b)=>b.Items.Sum(x=>x.Accept(this));public abstract decimal VisitDiscount(Discount d);public abstract decimal VisitTax(Tax t);}
class DeliveryCostCalculator:Visitor {public override decimal VisitProduct(Product p)=>p.Weight*100;public override decimal VisitDiscount(Discount d)=>0;public override decimal VisitTax(Tax t)=>0;}
class TaxCalculator:Visitor {public override decimal VisitProduct(Product p)=>p.Price*0.2m;public override decimal VisitDiscount(Discount d)=>-d.Amount*0.2m;public override decimal VisitTax(Tax t)=>t.Amount;}
class DiscountCalculator:Visitor {public override decimal VisitProduct(Product p)=>0;public override decimal VisitDiscount(Discount d)=>d.Amount;public override decimal VisitTax(Tax t)=>0;}
static class Demo {public static void Run(){var b=new Box(new IElement[]{new Product(1000,2),new Box(new IElement[]{new Product(500,1)}),new Discount(100)});Console.WriteLine($"Доставка: {b.Accept(new DeliveryCostCalculator())}; налог: {b.Accept(new TaxCalculator())}; скидка: {b.Accept(new DiscountCalculator())}");}}
