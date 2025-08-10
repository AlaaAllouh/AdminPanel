namespace _adminPanel.Modules.souq.Order.Enums;


    public enum OrderStatus
    {
        [Description("تمت مراجعة الطلب")]
        Reviewed = 1,

        [Description("تم شحن الطلب")]
        Shipped = 2,

        [Description("تم تأكيد الطلب")]
        Confirmed = 3,

        [Description("تم إلغاء الطلب")]
        Cancelled = 4
    }

