using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT
{
    public class PayrollCalculator
    {
        public const double HourlyRate = 950.00;
        public const double UIFRate = 0.01;
        public const double MembershipRate = 0.13;

        public double CalculateGrossPay(double hoursWorked)
        {
            return hoursWorked * HourlyRate;
        }

        public double CalculateUIF(double grossPay)
        {
            return grossPay * UIFRate;
        }

        public double CalculatePAYE(double grossPay, int dependents)
        {
            return (grossPay - (grossPay * 0.0575 * dependents)) * 0.25;
        }

        public double CalculateMembership(double grossPay)
        {
            return grossPay * MembershipRate;
        }

        public double CalculateTotalDeductions(double uif,
                                               double paye,
                                               double membership)
        {
            return uif + paye + membership;
        }

        public double CalculateNetPay(double grossPay,
                                      double totalDeductions)
        {
            return grossPay - totalDeductions;
        }
    }
}
