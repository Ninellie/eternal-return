using System.Collections.Generic;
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

        private readonly Dictionary<string, StatMod> _mods = new();
        
        public Stat(float baseValue, float maxValue, float minValue)
        {
            _baseValue = baseValue;
            _maxValue = maxValue;
            _minValue = minValue;
            Value = Mathf.Clamp(baseValue, _minValue, _maxValue);
        }

        private void Recalculate()
        {
            var flatSum = 0f;
            var increaseSum = 0f;
            var upper = _maxValue;
            var lower = _minValue;

            foreach (var mod in _mods.Values)
            {
                switch (mod.Type)
                {
                    case ModType.Flat:
                        flatSum += mod.Value;
                        break;
                    case ModType.Increase:
                        increaseSum += mod.Value;
                        break;
                    case ModType.MaxRestriction:
                        upper = Mathf.Min(upper, mod.Value);
                        break;
                    case ModType.MinRestriction:
                        lower = Mathf.Max(lower, mod.Value);
                        break;
                }
            }

            var value = (_baseValue + flatSum) * (1f + increaseSum);

            // если ограничения конфликтуют, побеждает нижнее
            value = Mathf.Max(Mathf.Min(value, upper), lower);

            // жёсткие границы стата важнее модов
            Value = Mathf.Clamp(value, _minValue, _maxValue);
        }

        public void AddMod(StatModConfig config)
        {
            var mod = new StatMod(config.Type, config.Value);
            _mods.Add(config.Id, mod);
            Recalculate();
        }

        public void RemoveMod(string key)
        {
            _mods.Remove(key);
            Recalculate();
        }
    }
}