using UnityEngine;

namespace EternalReturn.Skills
{
    [CreateAssetMenu(menuName = "Eternal Return/Skills/StatModConfig")]
    public class StatModConfig : ScriptableObject
    {
        [SerializeField] private string id; 
        [SerializeField] private StatId statId;
        [SerializeField] private ModType type;
        [SerializeField] private float value;
        [SerializeField] private bool isStackable;
        
        public string Id => id;
        public StatId StatId => statId;
        public ModType Type => type;
        public float Value => value;
        public bool IsStackable => isStackable;
    }
}