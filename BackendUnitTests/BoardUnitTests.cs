using System.Text.Json;
using System.Threading.Tasks;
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

        Assert.That(actualCount, Is.EqualTo(expectedCount), $"ListBoards() - Expected {expectedCount} boards, but got {actualCount}");

        Assert.IsTrue(result.ContainsKey(board.Id), "ListBoards() - First board not found in ListBoards result.");

        Assert.IsTrue(result.ContainsKey(secondBoard.Id), "ListBoards() - Second board not found in ListBoards result.");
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
        UserBL user2 = userFacade.Register("user2@mail.com", "Pass123");
        try
        {
            boardFacade.ListBoards(user2.Id);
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

        Assert.IsNotNull(result, "GetBoard() - GetBoard returned null.");
        Assert.That(actualID, Is.EqualTo(expectedID), "GetBoard() - Returned board ID mismatch.");
        Assert.That(actualName, Is.EqualTo(expectedName), "GetBoard() - Returned board Name mismatch.");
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

        Assert.That(actualId, Is.EqualTo(expectedId) , $"GetBoardId() - GetBoardId returned {actualId}, expected {expectedId}");
    }

    /* ------------------------------------------------------------------
     * GetBoardId with a non-existing name -> throws InvalidOperationException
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
     Add task with valid inputs - Success case
   ------------------------------------------------------------------ */
    [Test]
    public void AddTask_ValidInput_TaskCreated()
    {
        string title = "AddTaskOK";
        string desc = "desc";
        DateTime due = DateTime.Now.AddDays(2);

        TaskBL task = boardFacade.AddTask(user.Id, board.Id, title, desc, due);
        string actualTitle = task.Title;
        string actualDesc = task.Description;
        DateTime actualDue = task.DueDate;


        Assert.IsNotNull(task, "AddTask() - Task is null");
        Assert.That(actualTitle, Is.EqualTo(title), "AddTask() - Title mismatch");
        Assert.That(actualDesc, Is.EqualTo(desc), "AddTask() - Description mismatch");
        Assert.That(actualDue, Is.EqualTo(due), "AddTask() - BoardID mismatch");
    }


    /* ------------------------------------------------------------------
     Add task with loggout user - should throw InvalidOperationException
   ------------------------------------------------------------------ */
    [Test]
    public void AddTask_UserNotMember_ThrowsInvalidOperation()
    {
        UserBL stranger = userFacade.Register("Stranger@mail.com", "ValidPass123");

        try
        {
            boardFacade.AddTask(stranger.Id, board.Id, "title", "desc", DateTime.Now.AddDays(1));
            Assert.Fail("AddTask() - Expected InvalidOperationException for non-member, but none was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"AddTask() - Expected InvalidOperationException, got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     Add task with invalid title (empty) - should throw ArgumentException
   ------------------------------------------------------------------ */
    [Test]
    public void AddTask_EmptyTitle_ThrowsArgumentException()
    {
        string invalidTitle = "";
        try
        {
            boardFacade.AddTask(user.Id, board.Id, invalidTitle, "validDescription", DateTime.Now.AddDays(1));

            Assert.Fail("AddTask() - Expected ArgumentException for empty title, but no exception was thrown.");
        }
        catch (ArgumentException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"AddTask() - Expected ArgumentException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     Add task with invalid description - should throw ArgumentException
   ------------------------------------------------------------------ */
    [Test]
    public void AddTask_TooLongDescription_ThrowsArgumentException()
    {
        string longDesc = new string('x', 301);   // 301 chars

        try
        {
            boardFacade.AddTask(user.Id, board.Id, "validTitle", longDesc, DateTime.Now.AddDays(1));

            Assert.Fail("AddTask() - Expected ArgumentException for long description, but no exception was thrown.");
        }
        catch (ArgumentException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"AddTask() - Expected ArgumentException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     Add task with invalid dueDate - should throw ArgumentException
   ------------------------------------------------------------------ */
    [Test]
    public void AddTask_PastDueDate_ThrowsArgumentException()
    {
        DateTime invalidDue = DateTime.Now.AddDays(-1);
        try
        {
            boardFacade.AddTask(user.Id, board.Id, "validTitle", "validDescription", invalidDue);

            Assert.Fail("AddTask() - Expected ArgumentException for past due date, but no exception was thrown.");
        }
        catch (ArgumentException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"AddTask() - Expected ArgumentException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     delete task - success case
   ------------------------------------------------------------------ */
    [Test]
    public void DelTask_Owner_Succeeds()
    {
        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "toDel", "d", DateTime.Now.AddDays(1));
        boardFacade.AssignTask(user.Id, user.Id, board.Id, task.Id);
        boardFacade.DelTask(user.Id, board.Id, task.Id);

        try
        {
            boardFacade.DelTask(user.Id, board.Id, task.Id);

            Assert.Fail("DelTask() - Expected InvalidOperationException because the task was already deleted, but no exception was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"DelTask() - Expected InvalidOperationException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     delete task for a task that not in the board - should throw InvalidOperationException
   ------------------------------------------------------------------ */
    [Test]
    public void DelTask_TaskMissing_ThrowsInvalidOperation()
    {
        long missingTaskid = 9999; // guaranteed absent because no task was added

        try
        {
            boardFacade.DelTask(user.Id, board.Id, missingTaskid);
            Assert.Fail("DelTask() - Expected InvalidOperationException for missing task, but none was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"DelTask() - Expected InvalidOperationException, got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     delete task for a user that not a board member - should throw InvalidOperationException
   ------------------------------------------------------------------ */
    [Test]
    public void DelTask_UserMissing_ThrowsInvalidOperation()
    {
        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "toDel", "d", DateTime.Now.AddDays(1));
        UserBL stranger = userFacade.Register("Stranger@mail.com", "ValidPass123");

        try
        {
            boardFacade.DelTask(stranger.Id, board.Id, task.Id);
            Assert.Fail("DelTask() - Expected InvalidOperationException for missing user, but none was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"DelTask() - Expected InvalidOperationException, got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     edit task - Success case
   ------------------------------------------------------------------ */
    [Test]
    public void EditTask_ValidChange()
    {
        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "validTitle", "validDesc", DateTime.Now.AddDays(1));

        string newTitle = "newTitle";
        string newDesc = "newDesc";
        DateTime newDue = DateTime.Now.AddDays(5);

        TaskBL edited = boardFacade.EditTask(user.Id, board.Id, task.Id, newDue, newTitle, newDesc);
        string actualTitle = edited.Title;
        string actualDesc = edited.Description;
        DateTime actualDue = edited.DueDate;

        Assert.That(actualTitle, Is.EqualTo(newTitle), "EditTask() - title mismatch");
        Assert.That(actualDesc, Is.EqualTo(newDesc), "EditTask() - description mismatch");
        Assert.That(actualDue, Is.EqualTo(newDue), "EditTask() - dueDate mismatch");
    }


    /* ------------------------------------------------------------------
     edit task on the DONE column - should throw ArgumentException
   ------------------------------------------------------------------ */
    [Test]
    public void EditTask_TaskInDone_ThrowsArgumentException()
    {
        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "done", "d", DateTime.Now.AddDays(1));
        boardFacade.AssignTask(user.Id, user.Id, board.Id, task.Id);

        board.ProgressTask(user.Id, task.Id); // Backlog -> In-Progress
        board.ProgressTask(user.Id, task.Id); // In-Progress -> Done

        try
        {
            boardFacade.EditTask(user.Id, board.Id, task.Id,DateTime.Now.AddDays(2), "validTitle", "validDesc");
            Assert.Fail("EditTask() - Expected ArgumentException for editing Done task, but none thrown.");
        }
        catch (ArgumentException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"EditTask() - Expected ArgumentException, got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
    Edit task with invalid title (empty) - should throw ArgumentException
  ------------------------------------------------------------------ */
    [Test]
    public void EditTask_EmptyTitle_ThrowsArgumentException()
    {
        string invalidTitle = "";
        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "validTitle", "validDescription", DateTime.Now.AddDays(1));
        try
        {
            boardFacade.EditTask(user.Id, board.Id, task.Id, DateTime.Now.AddDays(1), invalidTitle, "validDescription");

            Assert.Fail("EditTask() - Expected ArgumentException for empty title, but no exception was thrown.");
        }
        catch (ArgumentException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"EditTask() - Expected ArgumentException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     Edit task with invalid description - should throw ArgumentException
   ------------------------------------------------------------------ */
    [Test]
    public void EditTask_TooLongDescription_ThrowsArgumentException()
    {
        string longDesc = new string('x', 301);   // 301 chars
        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "validTitle", "validDesc", DateTime.Now.AddDays(1));
        try
        {
            boardFacade.EditTask(user.Id, board.Id, task.Id, DateTime.Now.AddDays(1), "validTitle", longDesc);

            Assert.Fail("EditTask() - Expected ArgumentException for long description, but no exception was thrown.");
        }
        catch (ArgumentException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"EditTask() - Expected ArgumentException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     Edit task with invalid dueDate - should throw ArgumentException
   ------------------------------------------------------------------ */
    [Test]
    public void EditTask_PastDueDate_ThrowsArgumentException()
    {
        DateTime invalidDue = DateTime.Now.AddDays(-1);
        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "validTitle", "validDescription", DateTime.Now.AddDays(1));
        try
        {
            boardFacade.EditTask(user.Id, board.Id, task.Id, invalidDue, "validTitle", "validDescription");

            Assert.Fail("EditTask() - Expected ArgumentException for past due date, but no exception was thrown.");
        }
        catch (ArgumentException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"EditTask() - Expected ArgumentException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }



    /* ------------------------------------------------------------------
     checks default assigneeId is -1
   ------------------------------------------------------------------ */
    [Test]
    public void AddTask_DefaultAssignee_IsMinusOne()
    {
        DateTime due = DateTime.Now.AddDays(1);
        string title = "Assignee test";
        string desc = "desc";

        TaskBL task = board.AddTask(user.Id, title, desc, due);
        long expectedAssigneeId = -1;
        long actualAssigneeId = task.AssigneeId;

        Assert.That(actualAssigneeId, Is.EqualTo(expectedAssigneeId), "AddTask() - Newly created tasks must have AssigneeID = -1 by default.");
    }


    /* ------------------------------------------------------------------
     Progress task - success case
   ------------------------------------------------------------------ */
    [Test]
    public void ProgressTask_ValidMove_Succeeds()
    {
        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "title", "desc", DateTime.Now.AddDays(1));
        boardFacade.AssignTask(user.Id, user.Id, board.Id, task.Id);

        boardFacade.ProgressTask(user.Id, board.Id, task.Id);

        Dictionary<long, TaskBL> inProgress = board.ListBoardCol(user.Id, BoardBL.INPROGRES_COLUMN);

        Assert.IsTrue(inProgress.ContainsKey(task.Id), $"ProgressTask() - Task {task.Id} not found in In-Progress after ProgressTask.");
    }


    /* ------------------------------------------------------------------
     Progress task on the DONE column - should throw ArgumentException
   ------------------------------------------------------------------ */
    [Test]
    public void ProgressTask_TaskInDone_ThrowsArgumentException()
    {
        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "title:_done-task", "desc", DateTime.Now.AddDays(1));
        boardFacade.AssignTask(user.Id, user.Id, board.Id, task.Id);

        boardFacade.ProgressTask(user.Id, board.Id, task.Id);   // Backlog -> In-Progress 
        boardFacade.ProgressTask(user.Id, board.Id, task.Id);   // In-Progress -> Done

        try
        {
            boardFacade.ProgressTask(user.Id, board.Id, task.Id);
            Assert.Fail("ProgressTask() - Expected ArgumentException because one cannot progress task in Done column.");
        }
        catch (ArgumentException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"ProgressTask() - Expected ArgumentException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     Get task - successfull case
   ------------------------------------------------------------------ */
    [Test]
    public void GetTask_ExistingId_ReturnsTask()
    {
        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "title:_successfull", "desc", DateTime.Now.AddDays(1));
        long expectedId = task.Id;

        TaskBL result = boardFacade.GetTask(user.Id, board.Id, task.Id);
        long actualId = result.Id;

        Assert.IsNotNull(result, "GetTask() - GetTask returned null.");
        Assert.That(actualId, Is.EqualTo(expectedId), "GetTask() - Task ID mismatch");
    }


    /* ------------------------------------------------------------------
     Get task - unuccessfull case - should throw InvalidOperationException
   ------------------------------------------------------------------ */
    [Test]
    public void GetTask_TaskMissing_ThrowsInvalidOperation()
    {
        long missingTid = 9999;   // guaranteed absent because no task was added

        try
        {
            boardFacade.GetTask(user.Id, board.Id, missingTid);
            Assert.Fail("GetTask() - Expected InvalidOperationException for missing task, but none was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"GetTask() - Expected InvalidOperationException, but got {ex.GetType().Name}: {ex.Message}");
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


    /* ------------------------------------------------------------------
     * GetAllInProgress – Success case
   ------------------------------------------------------------------ */
    [Test]
    public void GetAllInProgress_Success()
    {
        BoardBL board2 = boardFacade.AddBoard(user.Id, "board2");

        TaskBL t1 = boardFacade.AddTask(user.Id, board.Id, "t1", "desc", DateTime.Now.AddDays(2));
        TaskBL t2 = boardFacade.AddTask(user.Id, board2.Id, "t2", "desc", DateTime.Now.AddDays(2));
        TaskBL t3 = boardFacade.AddTask(user.Id, board.Id, "t3", "desc", DateTime.Now.AddDays(2));
        TaskBL t4 = boardFacade.AddTask(user.Id, board2.Id, "t4", "desc", DateTime.Now.AddDays(2));

        boardFacade.AssignTask(user.Id, user.Id, board.Id, t1.Id);
        boardFacade.AssignTask(user.Id, user.Id, board2.Id, t2.Id);
        boardFacade.AssignTask(user.Id, user.Id, board.Id, t3.Id);

        // Progress t1 and t2 to In-Progress
        boardFacade.ProgressTask(user.Id, board.Id, t1.Id);
        boardFacade.ProgressTask(user.Id, board2.Id, t2.Id);

        // Progress t3 twice so it lands in Done
        boardFacade.ProgressTask(user.Id, board.Id, t3.Id);
        boardFacade.ProgressTask(user.Id, board.Id, t3.Id);

        // t4 stays in Backlog

        LinkedList<TaskBL> result = boardFacade.GetAllInProgress(user.Id);

        bool hasT1 = false, hasT2 = false, hasT3 = false, hasT4 = false;

        foreach (TaskBL task in result)
        {
            if (task.Id == t1.Id) hasT1 = true;
            if (task.Id == t2.Id) hasT2 = true;
            if (task.Id == t3.Id) hasT3 = true;
            if (task.Id == t4.Id) hasT4 = true;
        }

        Assert.AreEqual(2, result.Count, "GetAllInProgress() - Expected exactly 2 tasks in progress");

        Assert.IsTrue(hasT1, "GetAllInProgress() - Task t1 (In-Progress) missing");
        Assert.IsTrue(hasT2, "GetAllInProgress() - Task t2 (In-Progress) missing");
        Assert.IsFalse(hasT3, "GetAllInProgress() - Task t3 (Done) should not be returned");
        Assert.IsFalse(hasT4, "GetAllInProgress() - Task t4 (Backlog) should not be returned");
    }

    /* ------------------------------------------------------------------
     * GetAllInProgress – User logged out -> must throw
   ------------------------------------------------------------------ */
    [Test]
    public void GetAllInProgress_UserNotLoggedIn_ThrowsInvalidOperation()
    {
        userFacade.Logout(email);

        try
        {
            boardFacade.GetAllInProgress(user.Id);
            Assert.Fail("GetAllInProgress() - Expected InvalidOperationException – user is not logged-in, but no exception was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"GetAllInProgress() - Expected InvalidOperationException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     * ListBoardCol – Success case
   ------------------------------------------------------------------ */
    [Test]
    public void ListBoardCol_Success()
    {
        TaskBL t1 = boardFacade.AddTask(user.Id, board.Id, "title1", "desc", DateTime.Now.AddDays(2));
        TaskBL t2 = boardFacade.AddTask(user.Id, board.Id, "title2", "desc", DateTime.Now.AddDays(2));
        TaskBL tProg = boardFacade.AddTask(user.Id, board.Id, "title-InProgress", "desc", DateTime.Now.AddDays(2));

        boardFacade.AssignTask(user.Id, user.Id, board.Id ,tProg.Id);
        boardFacade.ProgressTask(user.Id, board.Id, tProg.Id);

        Dictionary<long, TaskBL> backlog = boardFacade.ListBoardCol(user.Id, board.Id, BoardBL.BACKLOG_COLUMN);

        Assert.Multiple(() =>
        {
            Assert.That(backlog.Count, Is.EqualTo(2), "ListBoardCol() - Expected exactly 2 backlog tasks");
            Assert.That(backlog.ContainsKey(t1.Id), Is.True, "ListBoardCol() - tBack1 missing from backlog");
            Assert.That(backlog.ContainsKey(t2.Id), Is.True, "ListBoardCol() - tBack2 missing from backlog");
            Assert.That(backlog.ContainsKey(tProg.Id), Is.False, "ListBoardCol() - tProg should not be in backlog");
        });
    }


    /* ------------------------------------------------------------------
     * ListBoardCol – Not a board member -> must throw
   ------------------------------------------------------------------ */
    [Test]
    public void ListBoardCol_UserNotMember_ThrowsInvalidOperation()
    {
        UserBL stranger = userFacade.Register("Stranger@mail.com", "Pass123");
        boardFacade.AddTask(user.Id, board.Id, "title", "desc", DateTime.Now.AddDays(2));

        try
        {
            boardFacade.ListBoardCol(stranger.Id, board.Id, BoardBL.BACKLOG_COLUMN);
            Assert.Fail("ListBoardCol() - Expected InvalidOperationException for non-member, but none was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"ListBoardCol() - Expected InvalidOperationException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }

    /* ------------------------------------------------------------------
     * ListBoardCol – Not a valid column number -> must throw
   ------------------------------------------------------------------ */
    [Test]
    public void ListBoardCol_InvalidColumnNumber_ThrowsInvalidOperation()
    {
        int invalidCol = 3;
        boardFacade.AddTask(user.Id, board.Id, "title", "desc", DateTime.Now.AddDays(2));
        try
        {
            boardFacade.ListBoardCol(user.Id, board.Id, invalidCol);
            Assert.Fail("ListBoardCol() - Expected InvalidOperationException for invalid column number, but none was thrown.");
        }
        catch (InvalidOperationException)
        {
            Assert.Pass();
        }
        catch (Exception ex)
        {
            Assert.Fail($"ListBoardCol() - Expected InvalidOperationException, but got {ex.GetType().Name}: {ex.Message}");
        }
    }


    /* ------------------------------------------------------------------
     * JoinBoard – Success case
   ------------------------------------------------------------------ */
    [Test]
    public void JoinBoard_Succeeds()
    {
        UserBL secondUser = userFacade.Register("secondUser@mail.com", "Pass12345");

        boardFacade.JoinBoard(secondUser.Id, board.Id);

        var updatedBoard = boardFacade.GetBoard(board.Id);
        var joinerBoards = boardFacade.ListBoards(secondUser.Id);

        Assert.Multiple(() =>
        {
            Assert.That(updatedBoard.Members.Contains(secondUser.Id), "JoinBoard() - Second user's ID not found in board's member list.");

            Assert.That(joinerBoards.ContainsKey(board.Id), "JoinBoard() - Board ID not present in second User's board list.");

            Assert.That(updatedBoard.OwnerID, Is.EqualTo(user.Id), "JoinBoard() - Owner should remain unchanged after join.");
        });
    }



    /* ------------------------------------------------------------------
     * JoinBoard – every failure option throws InvalidOperationException
   ------------------------------------------------------------------ */
    [Test]
    public void JoinBoard_InvalidScenarios_ThrowInvalidOperation()
    {
        UserBL stranger = userFacade.Register("Stranger@mail.com", "Pass123");
        UserBL otherOwner = userFacade.Register("otherOwner@mail.com", "Pass123");

        BoardBL dupNameBoard = boardFacade.AddBoard(otherOwner.Id, board.Name);

        // helper local function to wrap a call and return true if correct exception was thrown
        bool ThrowsInvalidOp(Action act)
        {
            try { act(); return false; }
            catch (InvalidOperationException) { return true; }
            catch { return false; }
        }

        Assert.Multiple(() =>
        {
            // 1) Board does NOT exist
            long noBoardID = long.MinValue;
            bool case1 = ThrowsInvalidOp(() => boardFacade.JoinBoard(stranger.Id, bid: noBoardID));
            Assert.IsTrue(case1, "JoinBoard() - Case1: non-existent board should throw");

            // 2) User is the OWNER of the board
            bool case2 = ThrowsInvalidOp(() => boardFacade.JoinBoard(user.Id, board.Id));
            Assert.IsTrue(case2, "JoinBoard() - Case2: owner joining own board should throw");

            // 3) User is ALREADY a member
            boardFacade.JoinBoard(stranger.Id, board.Id);      // first join – succeeds
            bool case3 = ThrowsInvalidOp(() => boardFacade.JoinBoard(stranger.Id, board.Id)); // second join – should fail
            Assert.IsTrue(case3, "JoinBoard() - Case3: repeated join should throw");

            // 4) User already has a board with the SAME NAME
            bool case4 = ThrowsInvalidOp(() => boardFacade.JoinBoard(stranger.Id, dupNameBoard.Id));
            Assert.IsTrue(case4, "JoinBoard() - Case4: duplicate board-name for user should throw");
        });
    }


    /* ------------------------------------------------------------------
     * LeaveBoard – Success case
   ------------------------------------------------------------------ */
    [Test]
    public void LeaveBoard_Success()
    {
        UserBL member = userFacade.Register("member@mail.com", "Pass123");
        boardFacade.JoinBoard(member.Id, board.Id);

        boardFacade.LeaveBoard(member.Id, board.Id);

        BoardBL refreshedBoard = boardFacade.GetBoard(board.Id);
        Dictionary<long,BoardBL> memberBoards = boardFacade.ListBoards(member.Id);

        Assert.Multiple(() =>
        {
            Assert.That(refreshedBoard.Members.Contains(member.Id), Is.False, "LeaveBoard() - User ID still present in board's member list after LeaveBoard.");

            Assert.That(memberBoards.ContainsKey(board.Id), Is.False, "LeaveBoard() - Board ID still in user's board list after LeaveBoard.");
        });
    }

    /* ------------------------------------------------------------------
     * LeaveBoard – every failure option throws InvalidOperationException
   ------------------------------------------------------------------ */
    [Test]
    public void LeaveBoard_InvalidScenarios_ThrowInvalidOperation()
    {
        UserBL outsider = userFacade.Register("member@mail.com", "Pass123");
        UserBL otherOwner = userFacade.Register("otherOther@mail.com", "Pass1234");
        BoardBL otherBoard = boardFacade.AddBoard(otherOwner.Id, "otherBoard");

        // helper: run action and say whether it threw the correct exception
        bool ThrowsInvalidOp(Action act)
        {
            try { act(); return false; }
            catch (InvalidOperationException) { return true; }
            catch { return false; }
        }

        Assert.Multiple(() =>
        {
            // 1) board does NOT exist 
            long noBoardID = long.MinValue;
            bool c1 = ThrowsInvalidOp(() => boardFacade.LeaveBoard(outsider.Id, noBoardID));
            Assert.IsTrue(c1, "LeaveBoard() - Case1 (board not exist) did not throw");

            // 2) owner tries to leave own board
            bool c2 = ThrowsInvalidOp(() => boardFacade.LeaveBoard(user.Id, board.Id));
            Assert.IsTrue(c2, "LeaveBoard() - Case2 (owner leave) did not throw");

            // 3) user is NOT a member of the board
            bool c3 = ThrowsInvalidOp(() => boardFacade.LeaveBoard(outsider.Id, board.Id));
            Assert.IsTrue(c3, "LeaveBoard() - Case3 (non-member leave) did not throw");
        });
    }


    /* ------------------------------------------------------------------
     * GetUserBoardsIds - Success case
   ------------------------------------------------------------------ */
    [Test]
    public void GetUserBoardsIds_Success()
    {
        BoardBL secondBoard = boardFacade.AddBoard(user.Id, "secondBoardName");
        BoardBL thirdBoard = boardFacade.AddBoard(user.Id, "thirdBoardName");

        long[] expected = { board.Id, secondBoard.Id, thirdBoard.Id };

        long[] result = boardFacade.GetUserBoardsIds(user.Id);

        Array.Sort(expected);
        Array.Sort(result);

        Assert.Multiple(() =>
        {
            Assert.That(result.Length, Is.EqualTo(expected.Length), "GetUserBoardsIds() - Board ID array length mismatch");
            Assert.That(result, Is.EquivalentTo(expected), "GetUserBoardsIds() - Returned board IDs differ from expected array");
        });
    }

    /* ------------------------------------------------------------------
     * GetUserBoardsIds – user with NO boards gets empty array
       ------------------------------------------------------------------ */
    [Test]
    public void GetUserBoardsIds_UserWithoutBoards_ReturnsEmptyArray()
    {
        UserBL freshUser = userFacade.Register("freshUser@mail.com", "Pass123");

        long[] result = boardFacade.GetUserBoardsIds(freshUser.Id);

        Assert.That(result.Length, Is.EqualTo(0), "GetUserBoardsIds() - Expected empty array for user with no boards");
    }


    /* ------------------------------------------------------------------
     * TransferBoard – SUCCESS: owner transfers to a board member
   ------------------------------------------------------------------ */
    [Test]
    public void TransferBoard_Success()
    {
        UserBL newOwner = userFacade.Register("newOwner@mail.com", "Pass12");
        boardFacade.JoinBoard(newOwner.Id, board.Id);

        boardFacade.TransferBoard(user.Id, newOwner.Id, board.Id);

        BoardBL refreshed = boardFacade.GetBoard(board.Id);
        Assert.That(refreshed.OwnerID, Is.EqualTo(newOwner.Id), "TransferBoard() - Ownership was not transferred to the new member.");
    }

    /* ------------------------------------------------------------------
     * TransferBoard – FAILURE scenarios (all must throw InvalidOperation
       ------------------------------------------------------------------ */
    [Test]
    public void TransferBoard_InvalidScenarios_ThrowInvalidOperation()
    {
        UserBL outsiderNoBoards = userFacade.Register("outsiderNoBoards@mail.com", "Pass1234");
        UserBL outsiderWithBoard = userFacade.Register("outsiderWithBoard@mail.com", "Pass123456");

        // give outsiderWithBoard **a different** board so 'userBoards' will contain his ID
        boardFacade.AddBoard(outsiderWithBoard.Id, "outsiderBoardName");

        long nonexistentBid = long.MaxValue;

        // helper delegate tester
        bool ThrowsInvalidOp(Action act)
        {
            try { act(); return false; }
            catch (InvalidOperationException) { return true; }
            catch { return false; }
        }

        Assert.Multiple(() =>
        {
            // 1) board ID does NOT exist
            bool c1 = ThrowsInvalidOp(() => boardFacade.TransferBoard(user.Id, outsiderWithBoard.Id, nonexistentBid));
            Assert.IsTrue(c1, "TransferBoard() - Case1 (board does not exist) did not throw");

            // 2) receiver has boards but is NOT a member of this board
            bool c2 = ThrowsInvalidOp(() => boardFacade.TransferBoard(user.Id, outsiderWithBoard.Id, board.Id));
            Assert.IsTrue(c2, "TransferBoard() - Case2 (receiver not a member) did not throw");

            // 3) receiver has NO boards at all ('userBoards' lacks its key)
            bool c3 = ThrowsInvalidOp(() => boardFacade.TransferBoard(user.Id, outsiderNoBoards.Id, board.Id));
            Assert.IsTrue(c3, "TransferBoard() - Case3 (receiver has no boards) did not throw");
        });
    }


    /* ------------------------------------------------------------------
     * AssignTask – SUCCESS case
   ------------------------------------------------------------------ */
    [Test]
    public void AssignTask_Success()
    {
        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "Assignable", "desc", DateTime.Now.AddDays(2));

        UserBL assignee = userFacade.Register("assignee@mail.com", "Pass123456");
        boardFacade.JoinBoard(assignee.Id, board.Id);

        boardFacade.AssignTask(user.Id, assignee.Id, board.Id, task.Id);

        TaskBL refreshed = boardFacade.GetTask(user.Id, board.Id, task.Id);
        Assert.That(refreshed.AssigneeId, Is.EqualTo(assignee.Id), "AssignTask() - should update Task.AssigneeID to the assignee’s ID.");
    }

    /* ------------------------------------------------------------------
       AssignTask – FAILURE scenarios (all should throw InvalidOperation)
       ------------------------------------------------------------------ */
    [Test]
    public void AssignTask_InvalidScenarios_ThrowInvalidOperation()
    {
        bool ThrowsInvalidOp(Action act)
        {
            try { act(); return false; }
            catch (InvalidOperationException) { return true; }
            catch { return false; }
        }

        TaskBL task = boardFacade.AddTask(user.Id, board.Id, "title_fail", "desc", DateTime.Now.AddDays(1));

        UserBL outsider1 = userFacade.Register("outsider1@mail.com", "Password123");
        UserBL outsider2 = userFacade.Register("outsider2@mail.com", "Password789");

        Assert.Multiple(() =>
        {
            // 1) assignee not a member
            bool c1 = ThrowsInvalidOp(() => boardFacade.AssignTask(user.Id, outsider1.Id, board.Id, task.Id));
            Assert.IsTrue(c1, "AssignTask() - Case1 (assignee not member) did not throw");

            // 2) assigner not a member
            bool c2 = ThrowsInvalidOp(() => boardFacade.AssignTask(outsider1.Id, user.Id, board.Id, task.Id));
            Assert.IsTrue(c2, "AssignTask() - Case2 (assigner not member) did not throw");

            // 3) task ID does NOT exist
            long invalidTaskId = long.MinValue;
            bool c3 = ThrowsInvalidOp(() => boardFacade.AssignTask(user.Id, user.Id, board.Id, invalidTaskId));
            Assert.IsTrue(c3, "AssignTask() - Case3 (task missing) did not throw");
        });
    }
}
