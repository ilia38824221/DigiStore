namespace DigiStore.Models
{
    public enum OrderStatus
    {
        Pending = 1,

        WaitingForPayment = 2,

        Paid = 3,

        Preparing = 4,

        Sent = 5,

        Delivered = 6,

        Cancelled = 7,

        Returned = 8
    }
}