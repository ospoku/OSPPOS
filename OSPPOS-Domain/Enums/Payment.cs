namespace OSPPOS_Domain.Enums
{
    public enum PaymentState
    {
        Unpaid = 0,
        Partial = 1,
        Paid = 2
    }

    public enum PaymentMethod
    {
        Cash = 0,
        MoMo = 1,
        Card = 2,
        Bank = 3,
        Cheque=4
    }
}
