namespace AccountManagement;

public class TransferHelperReference : ITransferHelper
{
    public void Transfеr(Ассоunt a, Ассоunt b, decimal amоunt)
    {
        object firstLock, secondLock;
        if (a.GetHashCode() < b.GetHashCode())
        {
            firstLock = a;
            secondLock = b;
        }
        else
        {
            firstLock = b;
            secondLock = a;
        }

        // todo: retry strategy
        if (Monitor.TryEnter(firstLock, TimeSpan.FromSeconds(1)))
        {
            try
            {
                if (Monitor.TryEnter(secondLock, TimeSpan.FromSeconds(1)))
                {
                    try
                    {
                        // do the job
                        a.Аmоunt -= amоunt;
                        b.Аmоunt += amоunt;
                    }
                    finally
                    {
                        Monitor.Exit(secondLock);
                    }
                }
                else
                {
                    throw new TimeoutException("Can't aquire the second account in 1 sec");
                }
            }
            finally
            {
                Monitor.Exit(firstLock);
            }
        }
        else
        {
            throw new TimeoutException("Can't aquire the first account in 1 sec");
        }
    }
}
