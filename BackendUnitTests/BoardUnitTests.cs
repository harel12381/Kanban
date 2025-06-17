using System.Text.Json;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;
using IntroSE.Kanban.Backend.BusinessLayer.User;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.ServiceLayer;

namespace BackendUnitTests;

public class BoardUnitTests
{
    #region const valus for all tests

    private const string boardName = "TestBoard";
    private const string password = "ValidPass123";
    private const string email = "Valid@email.com";
    private const int NUMBER_OF_COLUMNS = BoardBL.NUMBER_OF_COLUMNS; // 3
    
    #endregion


    private AuthFacade authFacade;
    private UserFacade userFacade;
    private BoardFacade boardFacade;

    private UserBL user;
    private BoardBL board;
    


    #region one time setUp
    [OneTimeSetUp]
    public void GlobalSetUp()
    {
        authFacade = new AuthFacade();
        userFacade = new UserFacade(authFacade);
        boardFacade = new BoardFacade(authFacade);
    }

    #endregion


    #region SetUp & TearDown
    [SetUp]
    public void Setup()
    {
        // For extra safety
        authFacade.DeleteData();
        userFacade.DeleteData();
        boardFacade.DeleteData();

        user = userFacade.Register(email, password);
        board = boardFacade.AddBoard(user.Id, boardName);  
    }

    [TearDown]
    public void Teardown()
    {
        authFacade.DeleteData();
        userFacade.DeleteData();
        boardFacade.DeleteData();
    }

    #endregion

    /* ------------------------------------------------------------------
     * Gets the default col limit and verifies its -1 in all columns
   ------------------------------------------------------------------ */
    [Test]
    public void GetColLimit_TestDefaultColLim()
    {
        int expectedColLimit = - 1;
        int actualColLimit;

        for (int i = 0; i < NUMBER_OF_COLUMNS; i++)
        {
            actualColLimit = board.GetColLimit(user.Id, i);

            if (actualColLimit != expectedColLimit)
                Assert.Fail("GetColLimit() should return -1 in default but at least one column is not set by default to -1.");
        }
        Assert.Pass();
    }


    /* ------------------------------------------------------------------
     * Owner sets a valid limit (backlog -> 10) and it sticks
   ------------------------------------------------------------------ */
    [Test]
    public void SetColLimit_Owner_Succeeds()
    {
        int newLimit = 10;

        board.SetColLimit(user.Id, BoardBL.BACKLOG_COLUMN, newLimit);

        int actual = board.GetColLimit(user.Id, BoardBL.BACKLOG_COLUMN);
        Assert.That(actual, Is.EqualTo(newLimit));
    }

    /* ------------------------------------------------------------------
     * Non-owner attempts SetColLimit -> should throw
   ------------------------------------------------------------------ */
    [Test]
    public void SetColLimit_NonOwner_ThrowsInvalidOperation()
    {
        UserBL stranger = userFacade.Register("Stranger@mail.com", "ValidPass123");

        try
        {
            int newLimit = 2;
            board.SetColLimit(stranger.Id, BoardBL.BACKLOG_COLUMN, newLimit);
            Assert.Fail("Expected SetColLimit() will throw InvalidOperationException because only the board owner can change limit, but no exception was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
    }

    /* ------------------------------------------------------------------
     * Owner tries to shrink limit below existing task count -> throws
   ------------------------------------------------------------------ */
    [Test]
    public void SetColLimit_BelowCurrentTaskCount_ThrowsInvalidOperation()
    {
        board.AddTask(user.Id, "title1", "description1", DateTime.Now.AddDays(2));
        board.AddTask(user.Id, "title2", "description2", DateTime.Now.AddMonths(1));

        try
        {
            int newLimit = 1;
            board.SetColLimit(user.Id, BoardBL.BACKLOG_COLUMN, newLimit);
            Assert.Fail("Expected SetColLimit() will throw InvalidOperationException because new limit is less than the current number of tasks, but no exception was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
    }
}
