public class Taimer
{
    public event Action? AegTais;

    public void Alusta(int sekundid)
    {
        Thread.Sleep(sekundid * 1000);

        AegTais?.Invoke();
    }
}