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
    private const int COLUMNS = 2;
    
    #endregion

    private ServiceFactory serviceFactory;
    private UserService us;
    private BoardService bs;
    private TaskService ts;

    private UserSL user;
    private BoardSL board;

    


    #region one time setUp
    [OneTimeSetUp]
    public void GlobalSetUp()
    {
        serviceFactory = new ServiceFactory();
        us = serviceFactory.UserService;
        bs = serviceFactory.BoardService;
        ts = serviceFactory.TaskService;
    }
    #endregion



    #region SetUp & TearDown
    [SetUp]
    public void Setup()
    {
        // For extra safety
        serviceFactory.DeleteData();

        string registerJson = us.Register(email, password);
        Response<UserSL> registerRes = JsonSerializer.Deserialize<Response<UserSL>>(registerJson);
        if (registerRes.ErrorMessage != null)
            throw new Exception($"SetUp Failed in Registration with error message: {registerRes.ErrorMessage}.");
        user = registerRes.ReturnValue;


        string AddBoardJson = bs.AddBoard(user.Id, boardName);
        Response<BoardSL> AddBoardRes = JsonSerializer.Deserialize<Response<BoardSL>>(AddBoardJson);
        if (AddBoardRes.ErrorMessage != null)
            throw new Exception($"SetUp Failed in AddBoard with error message: {AddBoardRes.ErrorMessage}.");
        board = AddBoardRes.ReturnValue;   
    }

    [TearDown]
    public void Teardown()
    {
        serviceFactory.DeleteData();
    }

    #endregion

    [Test]
    public void GetColLimit_TestDefaultColLim()
    {
        int expectedColLimit = - 1;
        int actualColLimit;
        string json;
        Response<int> response;
        try
        {
            for (int i = 0; i <= COLUMNS; i++)
            {
                json = bs.GetLimitCol(user.Id, board.Id, i);
                response = JsonSerializer.Deserialize<Response<int>>(json);
                actualColLimit = response.ReturnValue;

                Assert.That(actualColLimit, Is.EqualTo(expectedColLimit));
            }
            
        }
        catch (Exception ex)
        {
            Assert.Fail($"GetColLimit_TestDefaultColLim Failed with error message: {ex.Message}");
        }
    }
    
    
}
