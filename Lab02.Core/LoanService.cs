namespace Lab02.Core
{
    public class LoanService
    {
        public bool CanGetLoan(int income, bool hasLoan)
        {
            if (income > 20000) return true;

            if (!hasLoan && income > 5000) return true;

            return false;
        }
    }
}
