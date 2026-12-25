namespace EternalReturn.Skills
{
    public class StatMod
    {
        public ModType Type { get; private set; }
        public float Value { get; private set; }

        public StatMod(ModType type, float value)
        {
            Type = type;
            Value = value;
        }
    }
}