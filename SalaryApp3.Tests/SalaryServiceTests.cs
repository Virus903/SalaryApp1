using Microsoft.VisualStudio.TestTools.UnitTesting;
using SalaryApp3;
using System;

namespace SalaryApp3.Tests
{
    [TestClass]
    public class SalaryServiceTests
    {
        private SalaryService _salaryService = null!;

        [TestInitialize]
        public void Setup()
        {
            _salaryService = new SalaryService();
        }

        // 1. КОРРЕКТНЫЕ СЦЕНАРИИ (8 тестов)

        [TestMethod]
        public void Test1_CalculateSalary_NoOvertime_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 160, 0, 13);
            Assert.AreEqual(69590, result);
        }

        [TestMethod]
        public void Test2_CalculateSalary_WithOvertime_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 180, 0, 13);
            Assert.AreEqual(82640, result);
        }

        [TestMethod]
        public void Test3_CalculateSalary_NoBonus_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 160, 0, 13);
            Assert.AreEqual(69590, result);
        }

        [TestMethod]
        public void Test4_CalculateSalary_WithBonus_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 160, 10000, 13);
            Assert.AreEqual(78290, result);
        }

        [TestMethod]
        public void Test5_CalculateSalary_NoTax_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 160, 0, 0);
            Assert.AreEqual(79990, result);
        }

        [TestMethod]
        public void Test6_CalculateSalary_WithTax_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 160, 0, 13);
            Assert.AreEqual(69590, result);
        }

        [TestMethod]
        public void Test7_CalculateSalary_HoursExactly160_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 160, 0, 13);
            Assert.AreEqual(69590, result);
        }

        [TestMethod]
        public void Test8_CalculateSalary_HoursMoreThan160_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 170, 0, 13);
            Assert.AreEqual(76115, result);
        }

        // 2. ГРАНИЧНЫЕ ЗНАЧЕНИЯ (9 тестов)

        [TestMethod]
        public void Test9_CalculateSalary_HourlyRateZero_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(0, 160, 0, 13);
            Assert.AreEqual(-10, result);
        }

        [TestMethod]
        public void Test10_CalculateSalary_HoursWorkedZero_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 0, 0, 13);
            Assert.AreEqual(-10, result);
        }

        [TestMethod]
        public void Test11_CalculateSalary_BonusZero_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 160, 0, 13);
            Assert.AreEqual(69590, result);
        }

        [TestMethod]
        public void Test12_CalculateSalary_TaxZero_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 160, 0, 0);
            Assert.AreEqual(79990, result);
        }

        [TestMethod]
        public void Test13_CalculateSalary_TaxOneHundred_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 160, 0, 100);
            Assert.AreEqual(-10, result);
        }

        [TestMethod]
        public void Test14_CalculateSalary_HoursExactly160_Boundary_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 160, 0, 13);
            Assert.AreEqual(69590, result);
        }

        [TestMethod]
        public void Test15_CalculateSalary_HoursExactly161_Boundary_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 161, 0, 13);
            Assert.AreEqual(70242.5m, result);
        }

        [TestMethod]
        public void Test16_CalculateSalary_HoursExactly200_Boundary_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 200, 10000, 13);
            Assert.AreEqual(104390, result);
        }

        [TestMethod]
        public void Test17_CalculateSalary_HoursMoreThan200_Boundary_ReturnsCorrectSalary()
        {
            decimal result = _salaryService.CalculateSalary(500, 220, 10000, 13);
            Assert.AreEqual(108740, result);
        }

        // 3. ОШИБОЧНЫЕ СИТУАЦИИ (5 тестов)

        [TestMethod]
        public void Test18_CalculateSalary_NegativeHourlyRate_ThrowsArgumentException()
        {
            bool exceptionThrown = false;
            try
            {
                _salaryService.CalculateSalary(-500, 160, 0, 13);
            }
            catch (ArgumentException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown);
        }

        [TestMethod]
        public void Test19_CalculateSalary_NegativeHoursWorked_ThrowsArgumentException()
        {
            bool exceptionThrown = false;
            try
            {
                _salaryService.CalculateSalary(500, -10, 0, 13);
            }
            catch (ArgumentException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown);
        }

        [TestMethod]
        public void Test20_CalculateSalary_NegativeBonus_ThrowsArgumentException()
        {
            bool exceptionThrown = false;
            try
            {
                _salaryService.CalculateSalary(500, 160, -5000, 13);
            }
            catch (ArgumentException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown);
        }

        [TestMethod]
        public void Test21_CalculateSalary_NegativeTaxPercent_ThrowsArgumentException()
        {
            bool exceptionThrown = false;
            try
            {
                _salaryService.CalculateSalary(500, 160, 0, -13);
            }
            catch (ArgumentException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown);
        }

        [TestMethod]
        public void Test22_CalculateSalary_TaxPercentMoreThan100_ThrowsArgumentException()
        {
            bool exceptionThrown = false;
            try
            {
                _salaryService.CalculateSalary(500, 160, 0, 150);
            }
            catch (ArgumentException)
            {
                exceptionThrown = true;
            }
            Assert.IsTrue(exceptionThrown);
        }
    }
}