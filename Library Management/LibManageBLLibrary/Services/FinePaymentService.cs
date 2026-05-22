using LibManageBLLibrary.Interfaces;
using LibManageDALLibrary.Interfaces;
using LibManageDALLibrary.Repositories;
using LibManageModelLibrary.Enums;
using LibManageModelLibrary.Models;
using LibManageBLLibrary.CustomExceptions;

namespace LibManageBLLibrary.Services
{
    public class FinePaymentService : IFinePaymentService
    {
        private readonly IFinePaymentRepository _finePaymentRepository;

        public FinePaymentService()
        {
            _finePaymentRepository = new FinePaymentRepository();
        }

        public FinePayment AddFine(FinePayment fine)
        {
            fine.PaidStatus = FinePaymentStatus.Pending;
            fine.CreatedDate = DateTime.UtcNow;
            return _finePaymentRepository.AddPayment(fine);
        }

        public FinePayment UpdateFine(FinePayment fine)
        {
            return _finePaymentRepository.UpdatePayment(fine);
        }

        public FinePayment GetFineById(int fineId)
        {
            return _finePaymentRepository.GetPaymentById(fineId);
        }

        public ICollection<FinePayment> GetPendingFines(int memberId)
        {
            return _finePaymentRepository.GetPendingFinesByMember(memberId);
        }

        public ICollection<FinePayment> GetFineHistory(int memberId)
        {
            return _finePaymentRepository.GetPaymentsByMemberId(memberId);
        }

        public decimal GetTotalPendingFine(int memberId)
        {
            var pendingFines = _finePaymentRepository.GetPendingFinesByMember(memberId);
            return pendingFines.Sum(f => f.AmountPaid);
        }

        public bool PayFine(int fineId, decimal amountPaid)
        {
            var fine = _finePaymentRepository.GetPaymentById(fineId);
            if (fine == null)
                return false;

            if (amountPaid > fine.AmountPaid)
                throw new InvalidPaymentAmountException();

            fine.AmountPaid = amountPaid;
            fine.PaidStatus = FinePaymentStatus.Paid;
            fine.PaidDate = DateTime.UtcNow;
            _finePaymentRepository.UpdatePayment(fine);
            return true;
        }

        public decimal CalculatePotentialFine(Borrowing borrowing)
        {
            int delayedDays = (DateTime.UtcNow - borrowing.DueDate).Days;
            if (delayedDays <= 0) return 0;
            return delayedDays * 10;
        }
    }
}
