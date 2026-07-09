using Bongo.DataAccess.Repository;
using Bongo.Models.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Bongo.DataAccess.Tests
{
    [TestFixture]
    public class StudyRoomRepositoryTests
    {

        private DbContextOptionsBuilder<ApplicationDbContext> optionsBuilder;
        private StudyRoom studyRoom_one;
        private StudyRoom studyRoom_two;
        private StudyRoom studyRoom_three;

        public StudyRoomRepositoryTests()
        {
            studyRoom_one = new StudyRoom
            {
                Id = 1,
                RoomName = "Everest",
                RoomNumber = "A101"
            };

            studyRoom_two = new StudyRoom
            {
                Id = 2,
                RoomName = "Superior",
                RoomNumber = "A201"
            };
            studyRoom_three = new StudyRoom
            {
                Id = 3,
                RoomName = "Victoria",
                RoomNumber = "A301"
            };
        }
        [SetUp]
        public void Setup()
        {
            optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "temp_mongoDb");
        }

        [Test]
        public void GetAllStudyRoom_AddStudyRooms_ReturnAllStudyRoomFromDb()
        {
            var expectedResult = new List<StudyRoom>() { studyRoom_one,studyRoom_two,studyRoom_three };
            //Arrange
            using (var context = new ApplicationDbContext(optionsBuilder.Options))
            {
                context.StudyRooms.Add(studyRoom_one);
                context.StudyRooms.Add(studyRoom_two);
                context.StudyRooms.Add(studyRoom_three);
                context.SaveChanges();

            }
            var actualList = new List<StudyRoom>();
            //Act
            using (var context = new ApplicationDbContext(optionsBuilder.Options))
            {
                var repo = new StudyRoomRepository(context);
                actualList = repo.GetAll().ToList();
            }

            CollectionAssert.AreEqual(expectedResult, actualList , new StudyRoomCompare());
        }

        private class StudyRoomCompare : IComparer
        {
            public int Compare(object? x, object? y)
            {
                var booking1 = (StudyRoom)x;
                var booking2 = (StudyRoom)y;
                if (booking1.Id == booking2.Id)
                {
                    return 0;
                }
                return 1;

            }

        }
    }
}
