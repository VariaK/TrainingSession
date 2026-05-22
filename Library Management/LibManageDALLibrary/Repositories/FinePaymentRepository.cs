using LibManageDALLibrary.Contexts;
using LibManageDALLibrary.Interfaces;
using LibManageModelLibrary.Enums;
using LibManageModelLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace LibManageDALLibrary.Repositories
{
    public class FinePaymentRepository : IFinePaymentRepository
    {
        private readonly LibraryContext _context;

        public FinePaymentRepository()
        {
            _context = new LibraryContext();
        }

        public FinePayment AddPayment(FinePayment payment)
        {
            _context.FinePayments.Add(payment);
            _context.SaveChanges();
            return payment;
        }

        public FinePayment UpdatePayment(FinePayment payment)
        {
            _context.FinePayments.Update(payment);
            _context.SaveChanges();
            return payment;
        }

        public FinePayment GetPaymentById(int paymentId)
        {
            return _context.FinePayments
                           .Include(fp => fp.Member)
                           .Include(fp => fp.Borrowing)
                           .FirstOrDefault(fp => fp.PaymentId == paymentId);
        }

        public ICollection<FinePayment> GetPaymentsByMemberId(int memberId)
        {
            return _context.FinePayments
                           .Include(fp => fp.Borrowing)
                           .Where(fp => fp.MemberId == memberId)
                           .ToList();
        }

        public ICollection<FinePayment> GetPendingFinesByMember(int memberId)
        {
            return _context.FinePayments
                           .Include(fp => fp.Borrowing)
                           .Where(fp => fp.MemberId == memberId && fp.PaidStatus == FinePaymentStatus.Pending)
                           .ToList();
        }

        public ICollection<FinePayment> GetPaidFinesByMember(int memberId)
        {
            return _context.FinePayments
                           .Include(fp => fp.Borrowing)
                           .Where(fp => fp.MemberId == memberId && fp.PaidStatus == FinePaymentStatus.Paid)
                           .ToList();
        }

        public ICollection<FinePayment> GetAllPendingFines()
        {
            return _context.FinePayments
                           .Include(fp => fp.Member)
                           .Where(fp => fp.PaidStatus == FinePaymentStatus.Pending)
                           .ToList();
        }

        public FinePayment GetFineByBorrowing(int borrowingId)
        {
            return _context.FinePayments
                           .Include(fp => fp.Member)
                           .FirstOrDefault(fp => fp.BorrowingId == borrowingId);
        }
    }
}