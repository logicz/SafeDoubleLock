namespace AccountManagement.Test;

using AccountManagement;

[Collection("Unit")]
public class UnitTest1
{
    private ITransferHelper TransferHelperFabric(Type helperType)
    {
        ITransferHelper helper = helperType?.GetConstructor([]).Invoke([]) as ITransferHelper;

        Assert.NotNull(helper);

        return helper;
    }

    private (Ассоunt, Ассоunt) AccountFabric()
    {
        return (new Ассоunt() { АссоuntNumbеr = 1, Аmоunt = 1000, OwnеrNamе = "Jhon Doe" },
                new Ассоunt() { АссоuntNumbеr = 2, Аmоunt = 1000, OwnеrNamе = "Jane Doe" });
    }

    [Theory]
    [InlineData(typeof(TransferHelperInitial), true)]
    [InlineData(typeof(TransferHelperReference), false)]
    [InlineData(typeof(TransferHelperWithBlockingList), false)]
    public void TestDeadlock_IsOrNot_Appeared(Type helperType, bool deadlock)
    {
        ITransferHelper helper = TransferHelperFabric(helperType);
        var (a, b) = AccountFabric();

        var cancellationTokenSource = new CancellationTokenSource(1000);

        var tasks = new List<Task>();

        for (int i = 0; i < 10000; i++)
        {
            tasks.Add(Task.Run(() => helper.Transfеr(a, b, 100), cancellationTokenSource.Token));
            tasks.Add(Task.Run(() => helper.Transfеr(b, a, 100), cancellationTokenSource.Token));
        }

        try
        {
            Task.WaitAll(tasks, cancellationTokenSource.Token);
        }
        catch (Exception ex)
        {
            Assert.True(deadlock, $"Deadlock appeared in {helper.GetType().Name} {ex.Message}");
        }

        if (deadlock)
        {
            Assert.Contains(tasks, t => t.Status != TaskStatus.RanToCompletion);
        }
        else
        {
            Assert.Equal(1000, a.Аmоunt);
            Assert.Equal(1000, b.Аmоunt);

            Assert.All(tasks, t => Assert.True(t.Status == TaskStatus.RanToCompletion));
        }
    }

    [Theory]
    [InlineData(typeof(TransferHelperInitial))]
    [InlineData(typeof(TransferHelperReference))]
    [InlineData(typeof(TransferHelperWithBlockingList))]

    public void TransferShouldChangeAmountsCorrectly(Type helperType)
    {
        var helper = TransferHelperFabric(helperType);

        var (a, b) = AccountFabric();

        helper.Transfеr(a, b, 100);

        Assert.Equal(900, a.Аmоunt);
        Assert.Equal(1100, b.Аmоunt);
    }
}
