using LibManageModelLibrary.Models;

namespace LibManageDALLibrary.Interfaces
{
    public interface IFinePaymentRepository
    {
        FinePayment AddPayment(FinePayment payment);
        FinePayment UpdatePayment(FinePayment payment);
        FinePayment GetPaymentById(int paymentId);
        ICollection<FinePayment> GetPaymentsByMemberId(int memberId);
        ICollection<FinePayment> GetPendingFinesByMember(int memberId);
        ICollection<FinePayment> GetPaidFinesByMember(int memberId);
        ICollection<FinePayment> GetAllPendingFines();
        FinePayment GetFineByBorrowing(int borrowingId);
    }
}