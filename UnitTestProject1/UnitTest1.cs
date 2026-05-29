using Microsoft.VisualStudio.TestTools.UnitTesting;
using PROJECT;
using System;

namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void GrossPay_ShouldReturn9500_WhenHoursWorkedIs10()
        {
            // Arrange
            PayrollCalculator calc = new PayrollCalculator();

            // Act
            double result = calc.CalculateGrossPay(10);

            // Assert
            Assert.AreEqual(9500, result);

            Console.WriteLine("Gross Pay: " + result);
        }

        [TestMethod]
        public void UIF_ShouldReturn95_WhenGrossPayIs9500()
        {
            PayrollCalculator calc = new PayrollCalculator();

            double result = calc.CalculateUIF(9500);

            Assert.AreEqual(95, result);

            Console.WriteLine("UIF: " + result);
        }

        [TestMethod]
        public void Membership_ShouldReturn1235_WhenGrossPayIs9500()
        {
            PayrollCalculator calc = new PayrollCalculator();

            double result = calc.CalculateMembership(9500);

            Assert.AreEqual(1235, result);

            Console.WriteLine("Membership Fee: " + result);
        }

        [TestMethod]
        public void PAYE_ShouldCalculateCorrectly()
        {
            PayrollCalculator calc = new PayrollCalculator();

            double result =
                calc.CalculatePAYE(9500, 2);

            Assert.AreEqual(2101.88,
                             result,
                             0.01);

            Console.WriteLine("PAYE: " + result);
        }

        [TestMethod]
        public void NetPay_ShouldReturn6068_WhenAllDeductionsApplied()
        {
            PayrollCalculator calc =
                new PayrollCalculator();

            double grossPay =
                calc.CalculateGrossPay(10);

            double uif =
                calc.CalculateUIF(grossPay);

            double paye =
                calc.CalculatePAYE(grossPay, 2);

            double membership =
                calc.CalculateMembership(grossPay);

            double total =
                calc.CalculateTotalDeductions(
                    uif,
                    paye,
                    membership);

            double netPay =
                calc.CalculateNetPay(
                    grossPay,
                    total);

            Assert.AreEqual(6068.12,
                             netPay,
                             0.01);

            Console.WriteLine("Net Pay: " + netPay);
        }
    }
}