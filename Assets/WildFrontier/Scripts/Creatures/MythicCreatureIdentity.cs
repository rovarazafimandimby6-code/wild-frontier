using System.Collections.Generic;
using UnityEngine;

namespace WildFrontier.Creatures
{
    public enum CreatureOrigin { MalagasyLegend, ForeignFolklore }
    public enum MythicCreatureKind
    {
        Bibiolona, Kelibetratra, Rapeto,
        Kalanoro, Werewolf, ForestWraith, Gargoyle
    }

    /// <summary>Bestiary identity and encounter metadata for folklore-inspired enemies.</summary>
    [DisallowMultipleComponent]
    public sealed class MythicCreatureIdentity : MonoBehaviour
    {
        private static readonly List<MythicCreatureIdentity> Active = new List<MythicCreatureIdentity>();
        [SerializeField] private MythicCreatureKind kind;
        [SerializeField] private CreatureOrigin origin;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string fieldNote;
        [SerializeField] private string tacticalHint;
        [SerializeField, Range(1, 5)] private int threatRank = 2;

        public MythicCreatureKind Kind => kind;
        public CreatureOrigin Origin => origin;
        public string DisplayName => displayName;
        public string FieldNote => fieldNote;
        public string TacticalHint => tacticalHint;
        public int ThreatRank => threatRank;
        public static IReadOnlyList<MythicCreatureIdentity> ActiveCreatures => Active;

        public void Configure(MythicCreatureKind creatureKind, CreatureOrigin creatureOrigin,
            string name, string note, string hint, int rank)
        {
            kind = creatureKind;
            origin = creatureOrigin;
            displayName = string.IsNullOrWhiteSpace(name) ? creatureKind.ToString() : name;
            fieldNote = note ?? string.Empty;
            tacticalHint = hint ?? string.Empty;
            threatRank = Mathf.Clamp(rank, 1, 5);
        }

        private void OnEnable()
        {
            if (!Active.Contains(this)) Active.Add(this);
        }

        private void OnDisable() { Active.Remove(this); }
        private void OnDestroy() { Active.Remove(this); }
    }
}
