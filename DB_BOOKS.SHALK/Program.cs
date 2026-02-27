using DB_BOOKS.SHALK.Model;
using Microsoft.EntityFrameworkCore;
using static System.Reflection.Metadata.BlobBuilder;
//Задание 10
//using (var context = new DbBooksContext())
//{
//    if (!context.Authors.Any())
//    {
//        var authors = new[]
//        {
//            new Author { CodeAuthor = 1, NameAuthor = "Лев Толстой", Birthday = new DateTime(1828, 9, 9) },
//            new Author { CodeAuthor = 2, NameAuthor = "Анна Ахматова", Birthday = new DateTime(1889, 6, 23) },
//            new Author { CodeAuthor = 3, NameAuthor = "Дмитрий Лихачев", Birthday = new DateTime(1906, 11, 28) }
//        };
//        context.Authors.AddRange(authors);
//        context.SaveChanges();

//        var books = new[]
//        {
//            new Book { CodeBook = 1, TitleBook = "Мемуары. Том 1", Pages = 350, CodeAuthor = 2 },
//            new Book { CodeBook = 2, TitleBook = "Мемуары о войне", Pages = 420, CodeAuthor = 3 },
//            new Book { CodeBook = 3, TitleBook = "Война и мир", Pages = 1200, CodeAuthor = 1 },
//            new Book { CodeBook = 4, TitleBook = "Мемуары писателя", Pages = 280, CodeAuthor = 2 }
//        };
//        context.Books.AddRange(books);
//        context.SaveChanges();
//    }

//    var booksWithAuthors = context.Books
//        .Include(b => b.CodeAuthorNavigation)
//        .Where(b => b.TitleBook.StartsWith("Мемуары"))
//        .Select(b => new
//        {
//            b.TitleBook,
//            b.Pages,
//            AuthorName = b.CodeAuthorNavigation.NameAuthor
//        })
//        .ToList();

//    foreach (var item in booksWithAuthors)
//    {
//        Console.WriteLine($"Название: {item.TitleBook}, Страниц: {item.Pages}, Автор: {item.AuthorName}");
//    }
//}

//Задание 15
//using (var context = new DbBooksContext())
//{
//    context.Database.EnsureDeleted();
//    context.Database.EnsureCreated();
//} 
//using (var context = new DbBooksContext())
//{
//    if (!context.Authors.Any())
//    {
//        var authors = new[]
//        {
//            new Author { CodeAuthor = 1, NameAuthor = "Лев Толстой", Birthday = new DateTime(1828, 9, 9) },
//            new Author { CodeAuthor = 2, NameAuthor = "Анна Ахматова", Birthday = new DateTime(1889, 6, 23) },
//            new Author { CodeAuthor = 3, NameAuthor = "Дмитрий Лихачев", Birthday = new DateTime(1906, 11, 28) }
//        };
//        context.Authors.AddRange(authors);
//        context.SaveChanges();

//        var books = new[]
//        {
//            new Book { CodeBook = 1, TitleBook = "Мемуары. Том 1", Pages = 350, CodeAuthor = 2 },
//            new Book { CodeBook = 2, TitleBook = "Мемуары о войне", Pages = 420, CodeAuthor = 3 },
//            new Book { CodeBook = 3, TitleBook = "Война и мир", Pages = 1200, CodeAuthor = 1 },
//            new Book { CodeBook = 4, TitleBook = "Мемуары писателя", Pages = 280, CodeAuthor = 2 },
//            new Book { CodeBook = 5, TitleBook = "Преступление и наказание", Pages = 670, CodeAuthor = 1 }
//        };
//        context.Books.AddRange(books);
//        context.SaveChanges();

//        var deliveries = new[]
//        {
//            new Delivery { CodeDelivery = 1, NameDelivery = "Почта России", NameCompany = "ООО Доставка", Address = "Москва", Inn = "1234567890123" }
//        };
//        context.Deliveries.AddRange(deliveries);
//        context.SaveChanges();

//        var purchases = new[]
//        {
//            new Purchase { CodePurchase = 1, CodeBook = 1, DateOrder = new DateTime(2003, 4, 15), Amount = 50, Cost = 500, CodeDelivery = 1, TypePurchase = true },
//            new Purchase { CodePurchase = 2, CodeBook = 2, DateOrder = new DateTime(2003, 5, 20), Amount = 30, Cost = 450, CodeDelivery = 1, TypePurchase = true },
//            new Purchase { CodePurchase = 3, CodeBook = 3, DateOrder = new DateTime(2003, 2, 10), Amount = 20, Cost = 1200, CodeDelivery = 1, TypePurchase = true },
//            new Purchase { CodePurchase = 4, CodeBook = 1, DateOrder = new DateTime(2003, 6, 10), Amount = 25, Cost = 500, CodeDelivery = 1, TypePurchase = true },
//            new Purchase { CodePurchase = 5, CodeBook = 4, DateOrder = new DateTime(2003, 3, 25), Amount = 40, Cost = 350, CodeDelivery = 1, TypePurchase = true },
//            new Purchase { CodePurchase = 6, CodeBook = 5, DateOrder = new DateTime(2003, 7, 5), Amount = 15, Cost = 800, CodeDelivery = 1, TypePurchase = true }
//        };
//        context.Purchases.AddRange(purchases);
//        context.SaveChanges();
//    }

//    var startDate = new DateTime(2003, 3, 12);
//    var endDate = new DateTime(2003, 6, 15);

//    var booksPurchases = context.Purchases
//        .Include(p => p.CodeBookNavigation)
//        .Where(p => p.DateOrder >= startDate && p.DateOrder <= endDate)
//        .Select(p => new
//        {
//            BookTitle = p.CodeBookNavigation.TitleBook,
//            p.Amount
//        })
//        .ToList();

//    foreach (var item in booksPurchases)
//    {
//        Console.WriteLine($"Название: {item.BookTitle}, Количество экземпляров: {item.Amount}");
//    }
//}
//Задание 20
//using (var context = new DbBooksContext())
//{
//    context.Database.EnsureDeleted();
//    context.Database.EnsureCreated();
//}
//using (var context = new DbBooksContext())
//{
//    if (!context.Authors.Any())
//    {
//        var authors = new[]
//        {
//            new Author { CodeAuthor = 1, NameAuthor = "Толстой Л.Н.", Birthday = new DateTime(1828, 9, 9) },
//            new Author { CodeAuthor = 2, NameAuthor = "Достоевский Ф.М.", Birthday = new DateTime(1821, 11, 11) },
//            new Author { CodeAuthor = 3, NameAuthor = "Пушкин А.С.", Birthday = new DateTime(1799, 6, 6) },
//            new Author { CodeAuthor = 4, NameAuthor = "Булгаков М.А.", Birthday = new DateTime(1891, 5, 15) }
//        };
//        context.Authors.AddRange(authors);
//        context.SaveChanges();

//        var books = new[]
//        {
//            new Book { CodeBook = 1, TitleBook = "Война и мир", Pages = 1200, CodeAuthor = 1 },
//            new Book { CodeBook = 2, TitleBook = "Анна Каренина", Pages = 850, CodeAuthor = 1 },
//            new Book { CodeBook = 3, TitleBook = "Преступление и наказание", Pages = 670, CodeAuthor = 2 },
//            new Book { CodeBook = 4, TitleBook = "Идиот", Pages = 640, CodeAuthor = 2 },
//            new Book { CodeBook = 5, TitleBook = "Евгений Онегин", Pages = 380, CodeAuthor = 3 },
//            new Book { CodeBook = 6, TitleBook = "Капитанская дочка", Pages = 320, CodeAuthor = 3 },
//            new Book { CodeBook = 7, TitleBook = "Мастер и Маргарита", Pages = 480, CodeAuthor = 4 }
//        };
//        context.Books.AddRange(books);
//        context.SaveChanges();
//    }

//    var authorsList = new[] { "Толстой Л.Н.", "Достоевский Ф.М.", "Пушкин А.С." };

//    var booksTitles = context.Books
//        .Include(b => b.CodeAuthorNavigation)
//        .Where(b => b.CodeAuthorNavigation != null &&
//                    authorsList.Contains(b.CodeAuthorNavigation.NameAuthor))
//        .Select(b => b.TitleBook)
//        .ToList();

//    foreach (var title in booksTitles)
//    {
//        Console.WriteLine(title);
//    }
//}
//Задание25
//using (var context = new DbBooksContext())
//{
//    context.Database.EnsureDeleted();
//    context.Database.EnsureCreated();
//}
//using (var context = new DbBooksContext())
//{
//    if (!context.Authors.Any())
//    {
//        var authors = new[]
//        {
//            new Author { CodeAuthor = 1, NameAuthor = "Толстой Л.Н.", Birthday = new DateTime(1828, 9, 9) },
//            new Author { CodeAuthor = 2, NameAuthor = "Достоевский Ф.М.", Birthday = new DateTime(1821, 11, 11) },
//            new Author { CodeAuthor = 3, NameAuthor = "Пушкин А.С.", Birthday = new DateTime(1799, 6, 6) }
//        };
//        context.Authors.AddRange(authors);
//        context.SaveChanges();

//        var publishers = new[]
//        {
//            new PublishingHouse { CodePublish = 12, Publish = "Эксмо", City = "Москва" },
//            new PublishingHouse { CodePublish = 18, Publish = "АСТ", City = "Санкт-Петербург" },
//            new PublishingHouse { CodePublish = 25, Publish = "Просвещение", City = "Москва" },
//            new PublishingHouse { CodePublish = 30, Publish = "Наука", City = "Новосибирск" }
//        };
//        context.PublishingHouses.AddRange(publishers);
//        context.SaveChanges();

//        var books = new[]
//        {
//            new Book { CodeBook = 1, TitleBook = "Война и мир", Pages = 1200, CodeAuthor = 1, CodePublish = 12 },
//            new Book { CodeBook = 2, TitleBook = "Анна Каренина", Pages = 850, CodeAuthor = 1, CodePublish = 18 },
//            new Book { CodeBook = 3, TitleBook = "Детство", Pages = 150, CodeAuthor = 1, CodePublish = 25 },
//            new Book { CodeBook = 4, TitleBook = "Преступление и наказание", Pages = 670, CodeAuthor = 2, CodePublish = 12 },
//            new Book { CodeBook = 5, TitleBook = "Идиот", Pages = 640, CodeAuthor = 2, CodePublish = 30 },
//            new Book { CodeBook = 6, TitleBook = "Бедные люди", Pages = 200, CodeAuthor = 2, CodePublish = 18 },
//            new Book { CodeBook = 7, TitleBook = "Евгений Онегин", Pages = 380, CodeAuthor = 3, CodePublish = 12 },
//            new Book { CodeBook = 8, TitleBook = "Дубровский", Pages = 250, CodeAuthor = 3, CodePublish = 8 },
//            new Book { CodeBook = 9, TitleBook = "Пиковая дама", Pages = 100, CodeAuthor = 3, CodePublish = 15 }
//        };

//    }

//    var result = context.Books
//        .Where(b => b.CodePublish >= 10 && b.CodePublish <= 25 && b.Pages > 120)
//        .Select(b => new
//        {
//            b.CodeAuthor,
//            b.CodeAuthorNavigation.NameAuthor,
//            b.TitleBook
//        })
//        .ToList();

//    foreach (var item in result)
//    {
//        Console.WriteLine($"{item.CodeAuthor} {item.NameAuthor} {item.TitleBook}");
//    }
//    context.SaveChanges();
//}
//Задание30
//using (var context = new DbBooksContext())
//{
// context.Database.EnsureDeleted();
//   context.Database.EnsureCreated();
//}
//using (var context = new DbBooksContext())
//{
//    if (!context.Authors.Any())
//    {
//        var authors = new[]
//        {
//            new Author { CodeAuthor = 1, NameAuthor = "Толстой Л.Н." },
//            new Author { CodeAuthor = 2, NameAuthor = "Достоевский Ф.М." }
//        };
//        context.Authors.AddRange(authors);

//        var books = new[]
//        {
//            new Book { CodeBook = 1, TitleBook = "Война и мир", CodeAuthor = 1 },
//            new Book { CodeBook = 2, TitleBook = "Анна Каренина", CodeAuthor = 1 },
//            new Book { CodeBook = 3, TitleBook = "Преступление и наказание", CodeAuthor = 2 }
//        };
//        context.Books.AddRange(books);

//        var deliveries = new[]
//        {
//            new Delivery { CodeDelivery = 1, NameCompany = "ОАО Книготорг" },
//            new Delivery { CodeDelivery = 2, NameCompany = "ООО Книжный мир" }
//        };
//        context.Deliveries.AddRange(deliveries);

//        var purchases = new[]
//        {
//            new Purchase { CodePurchase = 1, CodeBook = 1, CodeDelivery = 1 },
//            new Purchase { CodePurchase = 2, CodeBook = 2, CodeDelivery = 1 },
//            new Purchase { CodePurchase = 3, CodeBook = 3, CodeDelivery = 2 }
//        };
//        context.Purchases.AddRange(purchases);

//        context.SaveChanges();
//    }

//    var result = context.Purchases
//        .Where(p => p.CodeDeliveryNavigation.NameCompany == "ОАО Книготорг")
//        .Select(p => new
//        {
//            p.CodeBookNavigation.CodeAuthorNavigation.NameAuthor,
//            p.CodeBookNavigation.TitleBook
//        })
//        .Distinct()
//        .ToList();

//    foreach (var item in result)
//    {
//        Console.WriteLine($"{item.NameAuthor} - {item.TitleBook}");
//    }
//}
//Задание35

//using (var context = new DbBooksContext())
//{
//    context.Database.EnsureDeleted();
//    context.Database.EnsureCreated();
//}
//using (var context = new DbBooksContext())
//{
//    if (!context.Purchases.Any())
//    {
//        var authors = new[]
//        {
//            new Author { CodeAuthor = 1, NameAuthor = "Толстой Л.Н." },
//            new Author { CodeAuthor = 2, NameAuthor = "Достоевский Ф.М." }
//        };
//        context.Authors.AddRange(authors);

//        var books = new[]
//        {
//            new Book { CodeBook = 1, TitleBook = "Война и мир", CodeAuthor = 1 },
//            new Book { CodeBook = 2, TitleBook = "Анна Каренина", CodeAuthor = 1 },
//            new Book { CodeBook = 3, TitleBook = "Преступление и наказание", CodeAuthor = 2 }
//        };
//        context.Books.AddRange(books);

//        var deliveries = new[]
//        {
//            new Delivery { CodeDelivery = 1, NameCompany = "ОАО Книготорг" }
//        };
//        context.Deliveries.AddRange(deliveries);

//        var purchases = new[]
//        {
//            new Purchase { CodePurchase = 1, CodeBook = 1, CodeDelivery = 1, DateOrder = new DateTime(2003, 1, 15) },
//            new Purchase { CodePurchase = 2, CodeBook = 2, CodeDelivery = 1, DateOrder = new DateTime(2003, 1, 20) },
//            new Purchase { CodePurchase = 3, CodeBook = 3, CodeDelivery = 1, DateOrder = new DateTime(2003, 1, 25) },
//            new Purchase { CodePurchase = 4, CodeBook = 1, CodeDelivery = 1, DateOrder = new DateTime(2003, 2, 5) },
//            new Purchase { CodePurchase = 5, CodeBook = 2, CodeDelivery = 1, DateOrder = new DateTime(2003, 3, 10) }
//        };
//        context.Purchases.AddRange(purchases);

//        context.SaveChanges();
//    }

//    var startDate = new DateTime(2003, 1, 1);
//    var endDate = new DateTime(2003, 2, 1);

//    var count = context.Purchases
//        .Count(p => p.DateOrder >= startDate && p.DateOrder <= endDate);

//    Console.WriteLine($"Общее количество поставок за период: {count}");
//}
//Задание 40
//using (var context = new DbBooksContext())
//{
//    context.Database.EnsureDeleted();
//    context.Database.EnsureCreated();
//}

//using (var context = new DbBooksContext())
//{
//    if (!context.Purchases.Any())
//    {
//        var authors = new[]
//        {
//            new Author { CodeAuthor = 1, NameAuthor = "Толстой Л.Н." },
//            new Author { CodeAuthor = 2, NameAuthor = "Достоевский Ф.М." }
//        };
//        context.Authors.AddRange(authors);

//        var books = new[]
//        {
//            new Book { CodeBook = 1, TitleBook = "Война и мир", Pages = 1200, CodeAuthor = 1 },
//            new Book { CodeBook = 2, TitleBook = "Анна Каренина", Pages = 850, CodeAuthor = 1 },
//            new Book { CodeBook = 3, TitleBook = "Преступление и наказание", Pages = 670, CodeAuthor = 2 }
//        };
//        context.Books.AddRange(books);

//        var deliveries = new[]
//        {
//            new Delivery { CodeDelivery = 1, NameCompany = "ОАО Книготорг" }
//        };
//        context.Deliveries.AddRange(deliveries);

//        var purchases = new[]
//        {
//            new Purchase { CodePurchase = 1, CodeBook = 1, Cost = 600, CodeDelivery = 1 },
//            new Purchase { CodePurchase = 2, CodeBook = 2, Cost = 425, CodeDelivery = 1 },
//            new Purchase { CodePurchase = 3, CodeBook = 3, Cost = 335, CodeDelivery = 1 }
//        };
//        context.Purchases.AddRange(purchases);

//        context.SaveChanges();
//    }

//    var result = context.Purchases
//        .Where(p => p.CodeBookNavigation.Pages > 0 && p.Cost > 0)
//        .Select(p => new
//        {
//            p.CodeBookNavigation.TitleBook,
//            One_page = p.Cost / p.CodeBookNavigation.Pages
//        })
//        .ToList();

//    foreach (var item in result)
//    {
//        Console.WriteLine($"Книга: {item.TitleBook}, Стоимость страницы: {item.One_page:F2}");
//    }
//}
//Задание45
//using (var context = new DbBooksContext())
//{
//    context.Database.EnsureDeleted();
//    context.Database.EnsureCreated();
//}
//using (var context = new DbBooksContext())
//{
//    if (!context.Purchases.Any())
//    {
//        var authors = new[]
//        {
//            new Author { CodeAuthor = 1, NameAuthor = "Толстой Л.Н." },
//            new Author { CodeAuthor = 2, NameAuthor = "Достоевский Ф.М." }
//        };
//        context.Authors.AddRange(authors);

//        var books = new[]
//        {
//            new Book { CodeBook = 1, TitleBook = "Война и мир", CodeAuthor = 1 },
//            new Book { CodeBook = 2, TitleBook = "Анна Каренина", CodeAuthor = 1 },
//            new Book { CodeBook = 3, TitleBook = "Преступление и наказание", CodeAuthor = 2 }
//        };
//        context.Books.AddRange(books);

//        var deliveries = new[]
//        {
//            new Delivery { CodeDelivery = 1, NameCompany = "ОАО Книготорг" },
//            new Delivery { CodeDelivery = 2, NameCompany = "ООО Книжный мир" },
//            new Delivery { CodeDelivery = 3, NameCompany = "ЗАО Учебник" }
//        };
//        context.Deliveries.AddRange(deliveries);

//        var purchases = new[]
//        {
//            new Purchase { CodePurchase = 1, CodeBook = 1, CodeDelivery = 1 },
//            new Purchase { CodePurchase = 2, CodeBook = 2, CodeDelivery = 1 },
//            new Purchase { CodePurchase = 3, CodeBook = 1, CodeDelivery = 2 },
//            new Purchase { CodePurchase = 4, CodeBook = 3, CodeDelivery = 2 },
//            new Purchase { CodePurchase = 5, CodeBook = 2, CodeDelivery = 3 }
//        };
//        context.Purchases.AddRange(purchases);

//        context.SaveChanges();
//    }

//    var result = context.Purchases
//        .Select(p => new
//        {
//            p.CodeDeliveryNavigation.NameCompany,
//            p.CodeBookNavigation.TitleBook
//        })
//        .Distinct()
//        .OrderBy(x => x.NameCompany)
//        .ToList();

//    foreach (var item in result)
//    {
//        Console.WriteLine($"{item.NameCompany} - {item.TitleBook}");
//    }
//}
//Задание50
//using (var context = new DbBooksContext())
//{
//    context.Database.EnsureDeleted();
//    context.Database.EnsureCreated();
//}
//using (var context = new DbBooksContext())
//{
//    if (!context.Authors.Any())
//    {
//        var authors = new[]
//        {
//            new Author { CodeAuthor = 1, NameAuthor = "Толстой Л.Н." },
//            new Author { CodeAuthor = 2, NameAuthor = "Достоевский Ф.М." },
//            new Author { CodeAuthor = 3, NameAuthor = "Пушкин А.С." }
//        };
//        context.Authors.AddRange(authors);
//        context.SaveChanges();
//    }

//    var Temp3 = context.Authors
//        .Select(a => a.NameAuthor)
//        .ToList();

//    foreach (var author in Temp3)
//    {
//        Console.WriteLine(author);
//    }
//}
//Задание55
//using (var context = new DbBooksContext())
//{
//    context.Database.EnsureDeleted();
//    context.Database.EnsureCreated();
//}
//using (var context = new DbBooksContext())
//{
//    if (!context.Authors.Any())
//    {
//        var authors = new[]
//        {
//            new Author { CodeAuthor = 1, NameAuthor = "Толстой Л.Н." },
//            new Author { CodeAuthor = 2, NameAuthor = "Достоевский Ф.М." },
//            new Author { CodeAuthor = 3, NameAuthor = "Пушкин А.С." },
//            new Author { CodeAuthor = 4, NameAuthor = "Лермонтов М.Ю." },
//            new Author { CodeAuthor = 5, NameAuthor = "Гоголь Н.В." }
//        };
//        context.Authors.AddRange(authors);

//        var books = new[]
//        {
//            new Book { CodeBook = 1, TitleBook = "Война и мир", CodeAuthor = 1 },
//            new Book { CodeBook = 2, TitleBook = "Анна Каренина", CodeAuthor = 1 },
//            new Book { CodeBook = 3, TitleBook = "Преступление и наказание", CodeAuthor = 2 }
//        };
//        context.Books.AddRange(books);

//        context.SaveChanges();
//    }

//    var authorsWithNoBooks = context.Authors
//        .Where(a => !context.Books.Any(b => b.CodeAuthor == a.CodeAuthor))
//        .Select(a => a.NameAuthor)
//        .ToList();

//    foreach (var author in authorsWithNoBooks)
//    {
//        Console.WriteLine(author);
//    }
//}
//Задание60
//using (var context = new DbBooksContext())
//{
//    context.Database.EnsureDeleted();
//    context.Database.EnsureCreated();
//}
//using (var context = new DbBooksContext())
//{
//    if (!context.Purchases.Any())
//    {
//        var authors = new[]
//        {
//            new Author { CodeAuthor = 1, NameAuthor = "Толстой Л.Н." }
//        };
//        context.Authors.AddRange(authors);

//        var books = new[]
//        {
//            new Book { CodeBook = 1, TitleBook = "Война и мир", CodeAuthor = 1 }
//        };
//        context.Books.AddRange(books);

//        var deliveries = new[]
//        {
//            new Delivery { CodeDelivery = 1, NameCompany = "ОАО Книготорг" }
//        };
//        context.Deliveries.AddRange(deliveries);

//        context.SaveChanges();
//    }

//    var maxCode = context.Purchases.Any() ? context.Purchases.Max(p => p.CodePurchase) : 0;

//    var newPurchase = new Purchase
//    {
//        CodePurchase = maxCode + 1,
//        CodeBook = 1,
//        CodeDelivery = 1,
//        DateOrder = DateTime.Now,
//        TypePurchase = true,
//        Cost = 500,
//        Amount = 100
//    };

//    context.Purchases.Add(newPurchase);
//    context.SaveChanges();

//    Console.WriteLine($"Добавлена новая запись с кодом: {newPurchase.CodePurchase}");
//}
//Задание65
//using (var context = new DbBooksContext())
//{
//    context.Database.EnsureDeleted();
//    context.Database.EnsureCreated();
//}
//using (var context = new DbBooksContext())
//{
//    if (!context.Deliveries.Any())
//    {
//        var deliveries = new[]
//        {
//            new Delivery { CodeDelivery = 1, NameCompany = "ОАО Книготорг", Inn = "1234567890123" },
//            new Delivery { CodeDelivery = 2, NameCompany = "ООО Книжный мир", Inn = null },
//            new Delivery { CodeDelivery = 3, NameCompany = "ЗАО Учебник", Inn = "" },
//            new Delivery { CodeDelivery = 4, NameCompany = "ИП Петров", Inn = "9876543210987" },
//            new Delivery { CodeDelivery = 5, NameCompany = "ООО Литера", Inn = null }
//        };
//        context.Deliveries.AddRange(deliveries);
//        context.SaveChanges();
//    }

//    var deliveriesToDelete = context.Deliveries
//        .Where(d => string.IsNullOrEmpty(d.Inn))
//        .ToList();

//    Console.WriteLine($"Найдено записей с пустым ИНН: {deliveriesToDelete.Count}");

//    context.Deliveries.RemoveRange(deliveriesToDelete);
//    context.SaveChanges();

//    Console.WriteLine("Записи успешно удалены");
//}
//Задание5
//using (var context = new DbBooksContext())
//{
//    context.Database.EnsureDeleted();
//    context.Database.EnsureCreated();
//}
//using (var context = new DbBooksContext())
//{
//    if (!context.PublishingHouses.Any())
//    {
//        var publishers = new[]
//        {
//            new PublishingHouse { CodePublish = 1, Publish = "Эксмо", City = "Москва" },
//            new PublishingHouse { CodePublish = 2, Publish = "АСТ", City = "Санкт-Петербург" },
//            new PublishingHouse { CodePublish = 3, Publish = "Просвещение", City = "Москва" }
//        };
//        context.PublishingHouses.AddRange(publishers);
//        context.SaveChanges();
//    }

//    var result = context.PublishingHouses
//        .Select(p => new
//        {
//            p.Publish,
//            p.City,
//            p.CodePublish
//        })
//        .ToList();

//    foreach (var item in result)
//    {
//        Console.WriteLine($"{item.Publish} | {item.City} | {item.CodePublish}");
//    }
//}