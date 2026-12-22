namespace DS.Domain.Enums
{
    public enum OrderStatus
    {
        Pending = 1,     // yaratildi, to'lov kutilmoqda
        Paid = 2,        // to'landi (admin tasdiqladi yoki Payme/Click)
        Cancelled = 3,   // foydalanuvchi yoki admin bekor qildi
        Failed = 4       // to'lov muvaffaqiyatsiz (Payme/Click bosqichida)
    }
}