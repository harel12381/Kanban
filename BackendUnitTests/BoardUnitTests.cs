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
     * AddBoard with a fresh name -> should succeed and return a BoardBL
   ------------------------------------------------------------------ */
    [Test]
    public void AddBoard_ValidInput_BoardCreated()
    {
        string uniqueName = "uniqueBoardName";
        BoardBL newBoard = boardFacade.AddBoard(user.Id, uniqueName);
        string actualName = newBoard.Name;
        long actualID = newBoard.OwnerID;


        Assert.IsNotNull(newBoard, "AddBoard() - Returned board is null.");
        Assert.That(actualName, Is.EqualTo(uniqueName), "AddBoard() - Name mismatch.");
        Assert.That(actualID, Is.EqualTo(user.Id), "AddBoard() - Owner ID mismatch.");
    }


    /* ------------------------------------------------------------------
     * AddBoard with a duplicate name for the same user -> should throw
   ------------------------------------------------------------------ */
    [Test]
    public void AddBoard_DuplicateName_ThrowsInvalidOperation()
    {
        try
        {
            boardFacade.AddBoard(user.Id, board.Name);

            Assert.Fail("AddBoard() - Expected ArgumentException because user cannot have 2 board with the same name," +
                " but no exception was thrown.");
        }
        catch (ArgumentException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"AddBoard() - Expected ArgumentException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     * Owner deletes his board -> board is gone
   ------------------------------------------------------------------ */
    [Test]
    public void DelBoard_Owner_Succeeds()
    {
        boardFacade.DelBoard(user.Id, board.Id);

        try
        {
            boardFacade.DelBoard(user.Id, board.Id);
            Assert.Fail("DelBoard() - Expected InvalidOperationException because the board was already deleted, but no exception was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"DelBoard() - Expected InvalidOperationException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     * Non-owner attempts deletion -> must throw InvalidOperationException
   ------------------------------------------------------------------ */
    [Test]
    public void DelBoard_NonOwner_ThrowsInvalidOperation()
    {
        UserBL stranger = userFacade.Register("Stranger@mail.com", "ValidPass123");

        try
        {
            boardFacade.DelBoard(stranger.Id, board.Id);
            Assert.Fail("DelBoard() - Expected InvalidOperationException because only the boardOwner can delete a board," +
                " but no exception was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"DelBoard() - Expected InvalidOperationException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     * User is not logged in and attempts deletion -> must throw InvalidOperationException
   ------------------------------------------------------------------ */
    [Test]
    public void DelBoard_NotLoggedIn_ThrowsInvalidOperation()
    {
        userFacade.Logout(email);

        try
        {
            boardFacade.DelBoard(user.Id, board.Id);
            Assert.Fail("DelBoard() - Expected InvalidOperationException because the user is not logged in," +
                " but no exception was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"DelBoard() - Expected InvalidOperationException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     * List user Boards
   ------------------------------------------------------------------ */
    [Test]
    public void ListBoards_UserLoggedIn_ReturnsAllBoards()
    {
        string uniqueName = "uniqueBoardName";
        BoardBL secondBoard = boardFacade.AddBoard(user.Id, uniqueName);

        int expectedCount = 2;

        Dictionary<long, BoardBL> result = boardFacade.ListBoards(user.Id);
        int actualCount = result.Count;

        Assert.That(actualCount, Is.EqualTo(expectedCount), $"Expected {expectedCount} boards, but got {actualCount}");

        Assert.IsTrue(result.ContainsKey(board.Id),
            "First board not found in ListBoards result.");

        Assert.IsTrue(result.ContainsKey(secondBoard.Id),
            "Second board not found in ListBoards result.");
    }

    /* ------------------------------------------------------------------
     * Tries to List user boards while user is logout -> must throw InvalidOperationException
   ------------------------------------------------------------------ */
    [Test]
    public void ListBoards_UserNotLoggedIn_ThrowsInvalidOperation()
    {
        userFacade.Logout(email);

        try
        {
            boardFacade.ListBoards(user.Id);
            Assert.Fail("ListBoards() - Expected InvalidOperationException because the user is not logged-in," +
                " but no exception was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"ListBoards() - Expected InvalidOperationException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     * Tries to List user boards while user has no boards -> must throw KeyNotFoundException
   ------------------------------------------------------------------ */
    [Test]
    public void ListBoards_UserGotNoBoards_ThrowsInvalidOperation()
    {
        boardFacade.DelBoard(user.Id,board.Id);

        try
        {
            boardFacade.ListBoards(user.Id);
            Assert.Fail("ListBoards() - Expected KeyNotFoundException because the user got no boards," +
                " but no exception was thrown.");
        }
        catch (KeyNotFoundException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"ListBoards() - Expected KeyNotFoundException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     * GetBoard with a valid ID -> returns the exact BoardBL instance
   ------------------------------------------------------------------ */
    [Test]
    public void GetBoard_ExistingId_ReturnsBoard()
    {
        long expectedID = board.Id;
        string expectedName = board.Name;

        BoardBL result = boardFacade.GetBoard(expectedID);
        long actualID = result.Id;
        string actualName = result.Name;

        Assert.IsNotNull(result, "GetBoard returned null.");
        Assert.That(actualID, Is.EqualTo(expectedID), "Returned board ID mismatch.");
        Assert.That(actualName, Is.EqualTo(expectedName), "Returned board Name mismatch.");
    }

    /* ------------------------------------------------------------------
     * GetBoard with a non-existing ID -> should throw InvalidOperationException
   ------------------------------------------------------------------ */
    [Test]
    public void GetBoard_NonExistingId_ThrowsInvalidOperation()
    {
        long missingId = board.Id + 9999;

        try
        {
            boardFacade.GetBoard(missingId);
            Assert.Fail("GetBoard() - Expected InvalidOperationException because the board does not exist," +
                " but no exception was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"GetBoard() - Expected InvalidOperationException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     * GetBoardId with an existing board name -> returns correct ID
   ------------------------------------------------------------------ */
    [Test]
    public void GetBoardId_ExistingName_ReturnsId()
    {
        string existingName = board.Name;

        long expectedId = board.Id;
        long actualId = boardFacade.GetBoardId(existingName);

        Assert.That(actualId, Is.EqualTo(expectedId) , $"GetBoardId returned {actualId}, expected {expectedId}");
    }

    /* ------------------------------------------------------------------
     * GetBoardId with a non-existing name → throws InvalidOperationException
   ------------------------------------------------------------------ */
    [Test]
    public void GetBoardId_NonExistingName_ThrowsInvalidOperation()
    {
        string missingName = "missingName";

        try
        {
            boardFacade.GetBoardId(missingName);
            Assert.Fail("GetBoardId() - Expected InvalidOperationException because the board name does not exist," +
                " but no exception was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"GetBoardId() - Expected InvalidOperationException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }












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
            Assert.Fail("SetColLimit() - Expected InvalidOperationException because only the board owner can change limit," +
                " but no exception was thrown.");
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
            Assert.Fail("SetColLimit() - Expected InvalidOperationException because new limit is less than the current number of tasks," +
                " but no exception was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
    }
}
