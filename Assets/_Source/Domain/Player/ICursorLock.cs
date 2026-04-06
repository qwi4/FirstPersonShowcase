namespace SingleHistory.Domain.Player
{
    public interface ICursorLock
    {
        void SetCursorActive(bool locked);
    }
}