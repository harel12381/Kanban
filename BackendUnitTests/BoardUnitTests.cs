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
    private const int COLUMNS = BoardBL.DONE_COLUMN; // 2
    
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
        //serviceFactory.DeleteData();
        authFacade.DeleteData();
        userFacade.DeleteData();
        boardFacade.DeleteData();
    }

    #endregion

    [Test]
    public void GetColLimit_TestDefaultColLim()
    {
        int expectedColLimit = - 1;
        int actualColLimit;

        for (int i = 0; i <= COLUMNS; i++)
        {
            actualColLimit = board.GetColLimit(user.Id, i);

            if (actualColLimit != expectedColLimit)
                Assert.Fail();
        }
        Assert.Pass();
    }
    
    
}
