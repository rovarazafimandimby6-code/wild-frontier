using UnityEngine;
using UnityEngine.UI;
using WildFrontier.Companions;

namespace WildFrontier.UI
{
    /// <summary>Highlights the currently active squad order without polling every frame.</summary>
    [RequireComponent(typeof(Image))]
    public sealed class SquadCommandButtonVisual : MonoBehaviour
    {
        [SerializeField] private SquadCommandController.SquadCommand command;
        [SerializeField] private Image targetImage;
        [SerializeField] private Color activeColor = new Color(0.78f, 0.72f, 0.38f, 1f);
        [SerializeField] private Color inactiveColor = new Color(0.22f, 0.25f, 0.23f, 0.88f);

        public void Configure(SquadCommandController.SquadCommand assignedCommand, Image image)
        {
            command = assignedCommand;
            targetImage = image;
            Refresh(SquadCommandController.CurrentCommand);
        }

        private void OnEnable()
        {
            SquadCommandController.CommandChanged += Refresh;
            Refresh(SquadCommandController.CurrentCommand);
        }

        private void OnDisable()
        {
            SquadCommandController.CommandChanged -= Refresh;
        }

        private void Refresh(SquadCommandController.SquadCommand current)
        {
            if (targetImage == null) targetImage = GetComponent<Image>();
            if (targetImage == null) return;
            targetImage.color = current == command ? activeColor : inactiveColor;
        }
    }
}