using System;
using UnityEngine;

namespace WildFrontier.Companions
{
    public sealed class SquadCommandController : MonoBehaviour
    {
        public enum SquadCommand { Follow, Hold, Defend, Attack }
        public static SquadCommand CurrentCommand { get; private set; } = SquadCommand.Follow;
        public static Vector3 RallyPosition { get; private set; }
        public static Transform RallyOwner { get; private set; }
        public static event Action<SquadCommand> CommandChanged;

        private void Awake()
        {
            RallyPosition = transform.position;
            RallyOwner = transform;
        }

        public void OrderFollow() => SetCommand(SquadCommand.Follow);
        public void OrderHold() => SetRallyCommand(SquadCommand.Hold);
        public void OrderDefend() => SetRallyCommand(SquadCommand.Defend);
        public void OrderAttack() => SetRallyCommand(SquadCommand.Attack);

        private void SetRallyCommand(SquadCommand command)
        {
            RallyPosition = transform.position;
            RallyOwner = transform;
            SetCommand(command);
        }

        private static void SetCommand(SquadCommand command)
        {
            CurrentCommand = command;
            CommandChanged?.Invoke(command);
            Debug.Log("Squad order: " + command);
        }

        private void OnDestroy()
        {
            // Only the controller that owns the rally point may reset the global order.
            if (RallyOwner != transform) return;
            RallyOwner = null;
            if (CurrentCommand != SquadCommand.Follow)
            {
                CurrentCommand = SquadCommand.Follow;
                CommandChanged?.Invoke(CurrentCommand);
            }
        }
    }
}