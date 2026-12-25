using UnityEngine;

namespace EternalReturn.Skills
{
    [CreateAssetMenu(menuName = "Eternal Return/Skills/StatId")]
    public class StatId : ScriptableObject
    {
        [SerializeField] private string value;
        public string Value => value;
    }
}