using System.Collections.Generic;
using System.Linq;
using EternalReturn.Skills;
using UnityEngine;

namespace EternalReturn.Stats
{
    public class Stat
    {
        public float Value { get; private set; }
        private readonly float _baseValue;
        private readonly float _maxValue;
        private readonly float _minValue;

        public Dictionary<string, StatMod> Mods { get; } = new();
        
        public Stat(float baseValue, float maxValue, float minValue)
        {
            _baseValue = baseValue;
            _maxValue = maxValue;
            _minValue = minValue;
        }

        public void Recalculate()
        {
            var modValues = Mods.Values.ToList();
            
            var flatMods = modValues.Where(x => x.Type == ModType.Flat);
            var flatSum =  flatMods.Sum(x => x.Value);
            
            var increaseMods = modValues.Where(x => x.Type == ModType.Increase);
            var increaseSum = increaseMods.Sum(x => x.Value);
            
            var value = (_baseValue + flatSum) * (1 + increaseSum);
            
            var maxRestrictionMods = modValues.Where(x => x.Type == ModType.MaxRestriction);
            var min = maxRestrictionMods.Select(x => x.Value).Min(); // Ограничение сверху
            
            var minRestrictionMods = modValues.Where(x => x.Type == ModType.MinRestriction);
            var max = minRestrictionMods.Select(x => x.Value).Max(); // Ограничение снизу
            
            value = Mathf.Clamp(value, min, max);
            
            Value = Mathf.Clamp(value, _minValue, _maxValue);
        }
    }
}