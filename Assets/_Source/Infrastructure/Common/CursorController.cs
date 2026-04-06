using SingleHistory.Domain.Player;
using UnityEngine;

namespace SingleHistory.Infrastructure.Common
{
    public sealed class CursorController : ICursorLock
    {
        public void SetCursorActive(bool active)
        {
            Cursor.visible = active;
            Cursor.lockState = active ? CursorLockMode.None : CursorLockMode.Locked;
        }
    }
}