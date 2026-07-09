using Bongo.Core.Services.IServices;
using Bongo.Web.Controllers;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bongo.Models.Model;
using Microsoft.AspNetCore.Mvc;
using Bongo.Models.Model.VM;

namespace Bongo.Web.Tests
{
    [TestFixture]
    public class RoomBookingControllerTests
    {
        private Mock<IStudyRoomBookingService> _mockStudyRoomBookingService;
        private RoomBookingController _roomBookingController;

        [SetUp]
        public void Setup()
        {
            _mockStudyRoomBookingService = new Mock<IStudyRoomBookingService>();
            _roomBookingController = new RoomBookingController(_mockStudyRoomBookingService.Object);
        }

        [Test]
        public void Index_WhenInvoke_VerifyGetAllBookingMethodCalled()
        {
            // Act
            _roomBookingController.Index();
            // Assert
            _mockStudyRoomBookingService.Verify(service => service.GetAllBooking(), Times.Once);
        }

        [Test]
        public void Book_WhenModelStateIsNotValid_ReturnBookView()
        {
            // Act
            _roomBookingController.ModelState.AddModelError("test", "test");
            var result = _roomBookingController.Book(new StudyRoomBooking());
            ViewResult viewResult = result as ViewResult;
            // Assert
            Assert.That("Book", Is.EqualTo(viewResult.ViewName));

        }

        [Test]
        public void Book_NotSuccessfull_NoRoomCode()
        {
            _mockStudyRoomBookingService.Setup(x => x.BookStudyRoom(It.IsAny<StudyRoomBooking>()))
                .Returns(new StudyRoomBookingResult() { Code = StudyRoomBookingCode.NoRoomAvailable });

            var result = _roomBookingController.Book(new StudyRoomBooking());
            ViewResult viewResult = result as ViewResult;
            // Assert
            Assert.That("No Study Room available for selected date", Is.EqualTo(viewResult.ViewData["Error"]));
        }

        [Test]
        public void Book_Successfull_SuccessCodeAndRedirect()
        {
            _mockStudyRoomBookingService.Setup(x => x.BookStudyRoom(It.IsAny<StudyRoomBooking>()))
                .Returns((StudyRoomBooking booking) =>
                new StudyRoomBookingResult()
                {
                    Code = StudyRoomBookingCode.Success,
                    FirstName = booking.FirstName,
                    LastName = booking.LastName,
                    Email = booking.Email,
                    Date = booking.Date
                });

            var result = _roomBookingController.Book(new StudyRoomBooking()
            {
                Date = DateTime.Now,
                FirstName = "John",
                LastName = "Doe",
                Email = "John.Die@test.com"
            });
            RedirectToActionResult viewResult = result as RedirectToActionResult;
            // Assert
            Assert.That("John", Is.EqualTo(viewResult.RouteValues["FirstName"]));
            Assert.That(StudyRoomBookingCode.Success, Is.EqualTo(viewResult.RouteValues["Code"]));
        }


    }
}
