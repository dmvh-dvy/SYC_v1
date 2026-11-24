using Moq;
using SYC.Data.Models;
using SYC.Data.Repositories;
using static SYC.Tests.MockData;

namespace SYC.Tests;

[TestClass]
public class TimeRepoTests
{
    // TEST -- GET ALL TIME ENTRIES
    [TestMethod]
    public void GetAllAsync_Returns_All_Time_Entries()
    {
        // ARRANGE
        var expectedResult = CreateTimeEntries();
        var timeRepo = new Mock<ITimeRepo>();
        timeRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(expectedResult);


        // ACT
        var result = timeRepo.Object.GetAllAsync().Result;


        // ASSERT

        Assert.IsNotNull(result);
        Assert.AreSequenceEqual(result, expectedResult);
    }

    [TestMethod]
    public void GetAllAsync_Returns_Null_And_Throws_Exception()
    {
        // ARRANGE
        var expectedResult = null as List<TimeEntry>;
        var timeRepo = new Mock<ITimeRepo>();
        timeRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(expectedResult!);


        // ACT
        var result = timeRepo.Object.GetAllAsync().Result;


        // ASSERT

        Assert.IsNull(result);
        
    }


    // TEST -- GET ONE TIME ENTRY BY ID

    // TEST -- ADD NEW TIME ENTRY

    // TEST -- UPDATE EXISTING TIME ENTRY

    // TEST -- SAVE ALL CHANGES
}
