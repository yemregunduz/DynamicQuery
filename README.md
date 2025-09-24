# DynamicQuery

`DynamicQuery` projesi, LINQ sorgularýna **dinamik filtreleme, global arama ve çoklu sýralama** eklemek için hazýrlanmýþ bir C# kütüphanesidir.  
Bu kütüphane, özellikle **IQueryable** üzerinde esnek ve runtime tabanlý filtreler uygulamak isteyen projeler için uygundur.

---

## Özellikler

- Kolon bazlý filtreleme (field-level filtering)  
- Global string arama (tüm string kolonlarda)  
- Farklý MatchMode türleri: `StartsWith`, `Contains`, `Equals`, `NotEquals`, `DateAfter`, `DateBefore`, vb.  
- Ayný kolon içindeki filtreler için AND / OR mantýðý  
- Farklý kolonlar arasýnda filtreler her zaman AND ile baðlanýr  
- Çoklu kolon sýralama (MultiSort)  
- Dynamic LINQ kullanýmý sayesinde esnek ve runtime tabanlý sorgular  

---

## Kurulum

NuGet üzerinden ekleyebilirsiniz veya projeye direkt dahil edebilirsiniz:

```bash
dotnet add package DynamicQuery
```

---

## Kullaným Örneði

```csharp
using DynamicQuery.Application;
using DynamicQuery.Models;
using System.Linq;

var query = context.TestEntities.AsQueryable();

var dynamic = new Dynamic
{
    GlobalFilter = "test",
    Filters = new Dictionary<string, List<Filter>>
    {
        { "Name", new List<Filter> { new Filter("Emre", MatchMode.StartsWith, FilterOperator.Or) } },
        { "Age", new List<Filter> { new Filter(25, MatchMode.Gte, FilterOperator.And) } }
    },
    MultiSortMeta = new List<Sort>
    {
        new Sort("CreatedDate", 1),
        new Sort("Name", -1)
    }
};

var result = query.ToDynamic(dynamic).ToList();
```

---

## Modeller

### Dynamic

- SortOrder: Varsayýlan sýralama sýrasý (opsiyonel)  
- Filters: Kolon bazlý filtreler (Dictionary<string, List<Filter>>)  
- MultiSortMeta: Çoklu sýralama talimatlarý (List<Sort>)  
- GlobalFilter: Tüm string kolonlarda global arama

### Filter

- Value: Filtreleme deðeri  
- MatchMode: Filtreleme tipi (örn. StartsWith, Contains)  
- Operator: Ayný kolon içindeki filtreleri birleþtirme mantýðý (AND veya OR). Farklý kolonlar arasýnda filtreler her zaman AND ile baðlanýr.

### Sort

- Field: Sýralama yapýlacak kolon adý  
- Order: 1 = Artan, -1 = Azalan

### MatchMode

Filtreleme türleri:  
- StartsWith: Deðerle baþlayanlarý eþleþtir  
- EndsWith: Deðerle bitenleri eþleþtir  
- Contains: Deðer içerenleri eþleþtir  
- NotContains: Deðer içermeyenleri eþleþtir  
- Equals: Deðerle eþit olanlar  
- NotEquals: Deðerle eþit olmayanlar  
- Lt / Lte: Küçük / Küçük veya eþit  
- Gt / Gte: Büyük / Büyük veya eþit  
- DateIs / DateIsNot: Tarih eþit / eþit deðil  
- DateAfter / DateBefore: Tarihten sonra / önce  
- IsNull / IsNotNull: Null / Null deðil

### FilterOperator

- And: Ayný kolon içindeki filtreleri AND ile birleþtirir
- Or: Ayný kolon içindeki filtreleri OR ile birleþtirir

---

## Lisans

MIT License © 2025