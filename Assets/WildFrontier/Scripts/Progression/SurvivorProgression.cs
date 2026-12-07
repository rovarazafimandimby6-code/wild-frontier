using System;
using UnityEngine;

namespace WildFrontier.Progression
{
    /// <summary>Persistent survivor progression for the offline-first game loop.</summary>
    public sealed class SurvivorProgression : MonoBehaviour
    {
        public const int MaximumLevel = 50;
        [SerializeField, Min(1)] private int startingLevel = 1;
        [SerializeField, Min(0)] private int startingSkillPoints = 0;

        public int Level { get; private set; }
        public int Experience { get; private set; }
        public int SkillPoints { get; private set; }
        public int Strength { get; private set; }
        public int Endurance { get; private set; }
        public int Survival { get; private set; }
        public int Combat { get; private set; }

        public event Action<int, int> LevelChanged;
        public event Action ProgressionChanged;

        private string SaveKey => "WF_SURVIVOR_PROGRESS_V1";

        private void Awake() { Load(); }

        public int ExperienceForNextLevel(int level)
        {
            int safeLevel = Mathf.Clamp(level, 1, MaximumLevel);
            return 100 + (safeLevel - 1) * 65 + (safeLevel - 1) * (safeLevel - 1) * 8;
        }

        public float LevelProgress
        {
            get
            {
                if (Level >= MaximumLevel) return 1f;
                return Mathf.Clamp01((float)Experience / ExperienceForNextLevel(Level));
            }
        }

        public void AddExperience(int amount, string reason = null)
        {
            if (amount <= 0 || Level >= MaximumLevel) return;
            Experience += Mathf.Min(amount, 1000000);
            while (Level < MaximumLevel && Experience >= ExperienceForNextLevel(Level))
            {
                Experience -= ExperienceForNextLevel(Level);
                int previous = Level;
                Level++;
                SkillPoints += 2;
                LevelChanged?.Invoke(previous, Level);
            }
            if (Level >= MaximumLevel) Experience = 0;
            Save();
            ProgressionChanged?.Invoke();
        }

        public bool SpendSkillPoint(string skill)
        {
            if (SkillPoints <= 0) return false;
            switch ((skill ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "strength": Strength++; break;
                case "endurance": Endurance++; break;
                case "survival": Survival++; break;
                case "combat": Combat++; break;
                default: return false;
            }
            SkillPoints--;
            Save();
            ProgressionChanged?.Invoke();
            return true;
        }

        public float DamageMultiplier => 1f + Combat * 0.025f + Strength * 0.01f;
        public float MaxHealthBonus => Endurance * 4f;
        public float NeedsDrainMultiplier => Mathf.Clamp(1f - Survival * 0.015f, 0.65f, 1f);
        public float StaminaEfficiency => Mathf.Clamp(1f - Endurance * 0.0125f, 0.65f, 1f);

        public void Save()
        {
            string data = string.Join("|", Level, Experience, SkillPoints, Strength, Endurance, Survival, Combat);
            PlayerPrefs.SetString(SaveKey, data);
            PlayerPrefs.Save();
        }

        public void Load()
        {
            Level = Mathf.Clamp(startingLevel, 1, MaximumLevel);
            Experience = 0;
            SkillPoints = Mathf.Max(0, startingSkillPoints);
            Strength = Endurance = Survival = Combat = 0;
            string data = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (!string.IsNullOrEmpty(data))
            {
                string[] values = data.Split('|');
                if (values.Length == 7)
                {
                    int parsed;
                    if (int.TryParse(values[0], out parsed)) Level = Mathf.Clamp(parsed, 1, MaximumLevel);
                    if (int.TryParse(values[1], out parsed)) Experience = Mathf.Max(0, parsed);
                    if (int.TryParse(values[2], out parsed)) SkillPoints = Mathf.Max(0, parsed);
                    if (int.TryParse(values[3], out parsed)) Strength = Mathf.Max(0, parsed);
                    if (int.TryParse(values[4], out parsed)) Endurance = Mathf.Max(0, parsed);
                    if (int.TryParse(values[5], out parsed)) Survival = Mathf.Max(0, parsed);
                    if (int.TryParse(values[6], out parsed)) Combat = Mathf.Max(0, parsed);
                }
            }
            ProgressionChanged?.Invoke();
        }
    }
}