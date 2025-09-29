namespace AccountManagement;

public class TransferHelperInitial : ITransferHelper
{
    public void Transfеr(Ассоunt a, Ассоunt b, decimal amоunt)
    {
        lock(a)
		{
			lock(b)
			{
				a.Аmоunt -= amоunt;
				b.Аmоunt += amоunt;
			}
		}
    }
}
