namespace Iterators;
record Product(string Name,string Category,decimal Price,int Popularity);
interface CatalogIterator { bool HasNext(); Product Next(); IReadOnlyList<Product> Next(int count); void Reset(); IReadOnlyList<Product> GetNext(int count); }
abstract class BaseIterator(IEnumerable<Product> items):CatalogIterator { private readonly Product[] data=items.ToArray(); private int index; public bool HasNext()=>index<data.Length; public Product Next()=>HasNext()?data[index++]:throw new InvalidOperationException("Нет товаров"); public IReadOnlyList<Product> Next(int count)=>GetNext(count); public IReadOnlyList<Product> GetNext(int count){if(count<0)throw new ArgumentOutOfRangeException(nameof(count));var result=new List<Product>();while(count-->0&&HasNext())result.Add(Next());return result;} public void Reset()=>index=0; }
class CategoryIterator(IEnumerable<Product> p,string category):BaseIterator(p.Where(x=>x.Category==category)){}
class PriceIterator(IEnumerable<Product> p):BaseIterator(p.OrderBy(x=>x.Price)){}
class PopularityIterator(IEnumerable<Product> p):BaseIterator(p.OrderByDescending(x=>x.Popularity)){}
class Catalog(CatalogIterator iterator){public void SetIterator(CatalogIterator i)=>iterator=i;public void Print(){if(!iterator.HasNext())Console.WriteLine("Товары не найдены");while(iterator.HasNext())Console.WriteLine(iterator.Next());}}
static class Demo { public static void Run(){Product[] p={new("ТВ","Техника",30000,10),new("Книга","Книги",500,20)};var c=new Catalog(new CategoryIterator(p,"Техника"));c.Print();c.SetIterator(new PriceIterator(p));c.Print();c.SetIterator(new PopularityIterator(p));c.Print();} }
