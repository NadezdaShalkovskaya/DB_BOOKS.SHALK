using System;
using System.Collections.Generic;

namespace DB_BOOKS.SHALK.Model;

public partial class Purchase
{
    public int CodePurchase { get; set; }

    public int? CodeBook { get; set; }

    public DateTime? DateOrder { get; set; }

    public int? CodeDelivery { get; set; }

    public bool? TypePurchase { get; set; }

    public double? Cost { get; set; }

    public int? Amount { get; set; }

    public virtual Book? CodeBookNavigation { get; set; }

    public virtual Delivery? CodeDeliveryNavigation { get; set; }
}
