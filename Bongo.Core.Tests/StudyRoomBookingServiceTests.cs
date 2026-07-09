using Bongo.Core.Services;
using Bongo.DataAccess.Repository.IRepository;
using Bongo.Models.Model;
using Bongo.Models.Model.VM;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bongo.Core.Tests
{
    [TestFixture]
    public class StudyRoomBookingServiceTests
    {
        private Mock<IStudyRoomBookingRepository> mockStudyRoomBookingRepo;
        private Mock<IStudyRoomRepository> mockStudyRoomRepo;
        private StudyRoomBookingService studyRoomBookingService;
        private StudyRoomBooking _request;
        public List<StudyRoom> _availableStudyRooms;

        [SetUp]
        public void SetUp()
        {
            _request = new StudyRoomBooking()
            {
                FirstName = "Praveen",
                LastName = "Fuloria",
                Email = "praveenfuloria@test.com",
                Date = new DateTime(2022, 1, 1)
            };
            _availableStudyRooms = new List<StudyRoom>(){
                new StudyRoom
            {
                Id = 1,
                RoomName = "Everest",
                RoomNumber = "A101"
            },
            };
            mockStudyRoomBookingRepo = new Mock<IStudyRoomBookingRepository>();
            mockStudyRoomRepo = new Mock<IStudyRoomRepository>();

            mockStudyRoomRepo.Setup(u => u.GetAll()).Returns(_availableStudyRooms);
            studyRoomBookingService = new(mockStudyRoomBookingRepo.Object, mockStudyRoomRepo.Object);

        }

        [Test]
        public void GetAllBooking_InvokeMethod_CheckIfRepoIsCalled()
        {
            studyRoomBookingService.GetAllBooking();
            mockStudyRoomBookingRepo.Verify(x => x.GetAll(null), Times.Once);

        }

        [Test]
        public void BookStudyRoom_NullStudyRoomBookingRequest_ThrowsArgumentNullException()
        {
            _request = null;
            var exception = Assert.Throws<ArgumentNullException>
                (() => studyRoomBookingService.BookStudyRoom(_request));
            Assert.That("Value cannot be null. (Parameter 'request')", Is.EqualTo(exception.Message));

        }

        [Test]
        public void BookStudyRoom_StudyRoomBookingRequestIsNotNull_BookAvailableStudyRoom()
        {
            StudyRoomBooking studyRoomBooking = null;
            mockStudyRoomBookingRepo.Setup(x=>x.Book(It.IsAny<StudyRoomBooking>()))
                .Callback<StudyRoomBooking>( booking => studyRoomBooking= booking);

            studyRoomBookingService.BookStudyRoom(_request);

            mockStudyRoomBookingRepo.Verify(x=>x.Book(It.IsAny<StudyRoomBooking>()) , Times.Once);
            Assert.That(studyRoomBooking, Is.Not.Null);

            Assert.That(_request.FirstName, Is.EqualTo(studyRoomBooking.FirstName));
            Assert.That(_availableStudyRooms.First().Id, Is.EqualTo(studyRoomBooking.StudyRoomId));
        }

        [Test]
        public void BookStudyRoom_StudyRoomBookingRequestIsNotNull_VerifyStudyRoomBookingResult()
        {
            StudyRoomBookingResult studyRoomBookingResult = new();
            studyRoomBookingResult= studyRoomBookingService.BookStudyRoom(_request);
            Assert.That(studyRoomBookingResult, Is.Not.Null);                               
            Assert.That(_request.FirstName, Is.EqualTo(studyRoomBookingResult.FirstName));
        }

        [TestCase(true, ExpectedResult = StudyRoomBookingCode.Success)]
        [TestCase(false, ExpectedResult = StudyRoomBookingCode.NoRoomAvailable)]
        public StudyRoomBookingCode BookStudyRoom_AvailableRoom_ReturnSuccessCodeResult(bool roomAvailability)
        {
            if(!roomAvailability)
            {
                _availableStudyRooms.Clear();
            }
            return studyRoomBookingService.BookStudyRoom(_request).Code;
            
        }

    }
}
