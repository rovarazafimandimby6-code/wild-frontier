using UnityEngine;

namespace WildFrontier.Companions
{
    public sealed class SquadCommandController : MonoBehaviour
    {
        public enum SquadCommand { Follow, Defend, Attack }
        public static SquadCommand CurrentCommand { get; private set; } = SquadCommand.Follow;

        public void OrderFollow() => SetCommand(SquadCommand.Follow);
        public void OrderDefend() => SetCommand(SquadCommand.Defend);
        public void OrderAttack() => SetCommand(SquadCommand.Attack);

        private static void SetCommand(SquadCommand command)
        {
            CurrentCommand = command;
            Debug.Log("Squad order: " + command);
        }

        private void OnDestroy()
        {
            if (CurrentCommand != SquadCommand.Follow)
                CurrentCommand = SquadCommand.Follow;
        }
    }
}