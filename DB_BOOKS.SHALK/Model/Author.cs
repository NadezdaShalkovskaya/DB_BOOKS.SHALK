using System;
using System.Collections.Generic;

namespace DB_BOOKS.SHALK.Model;

public partial class Author
{
    public int CodeAuthor { get; set; }

    public string? NameAuthor { get; set; }

    public DateTime? Birthday { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
