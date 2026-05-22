using LibManageModelLibrary.Models;

namespace LibManageBLLibrary.Interfaces
{
    public interface IFinePaymentService
    {
        FinePayment AddFine(FinePayment fine);
        FinePayment UpdateFine(FinePayment fine);
        FinePayment GetFineById(int fineId);
        ICollection<FinePayment> GetPendingFines(int memberId);
        ICollection<FinePayment> GetFineHistory(int memberId);
        decimal GetTotalPendingFine(int memberId);
        bool PayFine(int fineId, decimal amountPaid);
        decimal CalculatePotentialFine(Borrowing borrowing);
    }
}
