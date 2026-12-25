using System;
using EternalReturn.Skills;
using UnityEngine;

namespace EternalReturn.Stats
{
    [Serializable]
    public class StatConfig
    {
        [SerializeField] private StatId id;
        [SerializeField] private float baseValue;
        [SerializeField] private float maxValue;
        [SerializeField] private float minValue;

        public StatId Id => id;
        public float BaseValue => baseValue;
        public float MaxValue => maxValue;
        public float MinValue => minValue;
    }
}