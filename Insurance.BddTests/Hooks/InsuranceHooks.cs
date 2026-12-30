
using Reqnroll;

namespace Insurance.BddTests.Hooks;

[Binding]
public class InsuranceHooks
{
    private readonly ScenarioContext _scenarioContext;

    public InsuranceHooks(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

   [BeforeScenario("@premium")]
    public void InitializeScenario()
    {
        _scenarioContext["PolicyTerm"] = 1;
        _scenarioContext["SmokingStatus"] = "non-smoker";
        _scenarioContext["HasDiabetes"] = false;
        _scenarioContext["HasHeartDisease"] = false;
    }

    [AfterScenario]
    public void CleanupScenario()
    {
        Console.WriteLine(
            $"Finished scenario: {_scenarioContext.ScenarioInfo.Title}");
    }
}
