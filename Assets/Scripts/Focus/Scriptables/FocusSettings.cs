using UnityEngine;

namespace Game.Focus
{
    [CreateAssetMenu(menuName = "ScriptableObject/Game/FocusSettings", fileName = "FocusSettings")]
    public class FocusSettings : ScriptableObject
    {
        public float MaxDistance => _maxDistance;

        [SerializeField] private float _maxDistance;
    }
}