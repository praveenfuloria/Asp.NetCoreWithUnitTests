using Bongo.Models.ModelValidations;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bongo.Models.Tests
{
    [TestFixture]
    public class DateInFutureAttributeTests
    {
        [TestCase(100, ExpectedResult = true)]
        [TestCase(-100, ExpectedResult = false)]
        [TestCase(0, ExpectedResult = false)]
        public bool DateValidater_InputDateRange_Datevalidity(int addTime)
        {
            DateInFutureAttribute dateInFutureAttribute = new(()=>DateTime.Now);

            return dateInFutureAttribute.IsValid(DateTime.Now.AddSeconds(addTime));
        }
        [Test]
        public void DateValidater_NotValidDate_ReturnErrorMessage()
        {
            var expectedResult = "Date must be in the future";
            var actualResult = new DateInFutureAttribute();
            Assert.That(actualResult.ErrorMessage, Is.EqualTo(expectedResult));
        }
    }
}
