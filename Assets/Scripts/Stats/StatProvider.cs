using System.Collections.Generic;
using EternalReturn.Skills;

namespace EternalReturn.Stats
{
    public class StatProvider
    {
        private readonly Dictionary<string, Stat> _stats = new();
        
        public float GetStatValue(string key)
        {
            return _stats[key].Value;
        }

        public Stat AddStat(StatConfig config)
        {
            var stat = new Stat(config.BaseValue, config.MaxValue, config.MinValue);
            _stats.Add(config.Id.Value, stat);
            return stat;
        }
        
        public void RemoveStat(string key)
        {
            _stats.Remove(key);
        }

        public void AddStatMod(StatModConfig config)
        {
            var statKey = config.StatId.Value;
            var mod = new StatMod(config.Type, config.Value);
            var stat = _stats[statKey];
            stat.Mods.Add(config.Id, mod);
            stat.Recalculate();
        }
    }
}