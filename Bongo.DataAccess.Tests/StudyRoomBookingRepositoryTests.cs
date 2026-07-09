using Bongo.DataAccess.Repository;
using Bongo.Models.Model;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bongo.DataAccess.Tests
{
    [TestFixture]
    public class StudyRoomBookingRepositoryTests
    {
        private StudyRoomBooking studyRoomBooking_One;
        private StudyRoomBooking studyRoomBooking_Two;
        private DbContextOptionsBuilder<ApplicationDbContext> optionsBuilder;

        public StudyRoomBookingRepositoryTests()
        {
            studyRoomBooking_One = new StudyRoomBooking
            {
                BookingId = 11,
                StudyRoomId = 1,
                Date = new DateTime(2024, 6, 15),
                FirstName = "John",
                LastName = "Doe",
                Email = "John.Doe@test.com"
            };

            studyRoomBooking_Two = new StudyRoomBooking
            {
                BookingId = 22,
                StudyRoomId = 2,
                Date = new DateTime(2024, 6, 16),
                FirstName = "Jane",
                LastName = "Smith",
                Email = "Jane.Smith@test.com"
            };
        }

        [SetUp]
        public void Setup()
        {
            optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "temp_mongoDb");
        }

        [Test]
        public void SaveBooking_studyRoomBookingOne_CheckTheValuesFromDataBase()
        {


            //Act
            using (var context = new ApplicationDbContext(optionsBuilder.Options))
            {
                context.Database.EnsureDeleted();
                var repository = new StudyRoomBookingRepository(context);
                repository.Book(studyRoomBooking_One);

            }
            //Assert
            using (var context = new ApplicationDbContext(optionsBuilder.Options))
            {
                var savedBookingFromDb = context.StudyRoomBookings.
                   FirstOrDefault(x => x.BookingId == studyRoomBooking_One.BookingId);

                Assert.That(savedBookingFromDb, Is.Not.Null);
                Assert.That(studyRoomBooking_One.BookingId, Is.EqualTo(savedBookingFromDb.BookingId));
                Assert.That(studyRoomBooking_One.StudyRoomId, Is.EqualTo(savedBookingFromDb.StudyRoomId));
                Assert.That(studyRoomBooking_One.Date, Is.EqualTo(savedBookingFromDb.Date));
                Assert.That(studyRoomBooking_One.FirstName, Is.EqualTo(savedBookingFromDb.FirstName));
                Assert.That(studyRoomBooking_One.LastName, Is.EqualTo(savedBookingFromDb.LastName));
                Assert.That(studyRoomBooking_One.Email, Is.EqualTo(savedBookingFromDb.Email));

            }
        }

        [Test]
        public void GetAllBooking_studyRomeBookingOneAndTwo_CheckBothTheBookingValuesFromDataBase()
        {
            var expectedResult = new List<StudyRoomBooking> { studyRoomBooking_One, studyRoomBooking_Two };

            using (var context = new ApplicationDbContext(optionsBuilder.Options))
            {
                context.Database.EnsureDeleted();
                var repository = new StudyRoomBookingRepository(context);
                repository.Book(studyRoomBooking_One);
                repository.Book(studyRoomBooking_Two);

            }
            //Act
            List<StudyRoomBooking> studyRoomBookingsList = null;
            using (var context = new ApplicationDbContext(optionsBuilder.Options))
            {
                var repository = new StudyRoomBookingRepository(context);
                studyRoomBookingsList = repository.GetAll(null).ToList();
            }


            //Assert
            CollectionAssert.AreEqual(expectedResult, studyRoomBookingsList,new BookingCompare());
        }




        private class BookingCompare : IComparer
        {
            public int Compare(object? x, object? y)
            {
                var booking1 = (StudyRoomBooking)x;
                var booking2 = (StudyRoomBooking)y;
                if (booking1.BookingId == booking2.BookingId)
                {
                    return 0;
                }
                return 1;

            }

        }


    }


}
