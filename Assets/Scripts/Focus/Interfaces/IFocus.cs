using System;
using UnityEngine;

namespace Game.Focus
{
    public interface IFocus
    {
        event Action<Collider> OnFocusChange;
        Collider Current { get; }
    }
}