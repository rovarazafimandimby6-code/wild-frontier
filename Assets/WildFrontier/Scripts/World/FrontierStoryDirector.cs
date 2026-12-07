using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace WildFrontier.World
{
    /// <summary>
    /// Offline RPG narrative: persistent story clues, exploration objectives and restrained thriller feedback.
    /// </summary>
    public sealed class FrontierStoryDirector : MonoBehaviour
    {
        private sealed class StoryClue
        {
            public string id;
            public string title;
            public string body;
            public Vector3 position;
            public float radius;
            public StoryClue(string clueId, string clueTitle, string clueBody, Vector3 cluePosition, float triggerRadius)
            {
                id = clueId;
                title = clueTitle;
                body = clueBody;
                position = cluePosition;
                radius = triggerRadius;
            }
        }

        private readonly List<StoryClue> clues = new List<StoryClue>();
        private readonly List<string> journalEntries = new List<string>();
        private Transform player;
        private Text objectiveText;
        private Text eventText;
        private Text journalText;
        private GameObject eventPanel;
        private GameObject journalPanel;
        private Image tensionOverlay;
        private Button protectSecretButton;
        private Button revealTruthButton;
        private bool awaitingDecision;
        private float scanTimer;
        private float eventTimer;
        private float tensionTimer;
        private int discoveredCount;
        private bool journalOpen;
        private const string SavePrefix = "WildFrontier.V1.Story.";

        public void Initialize(Transform hudParent, Transform playerTransform)
        {
            player = playerTransform;
            BuildStory();
            LoadJournal();
            BuildInterface(hudParent);
            RefreshObjective();
            FrontierFactionReputation reputation = player.GetComponent<FrontierFactionReputation>();
            if (discoveredCount == clues.Count && reputation != null && !reputation.HasChosenChapterOne)
                ShowFinalDecision();
        }

        private void BuildStory()
        {
            clues.Clear();
            clues.Add(new StoryClue("forest_radio", "Le signal dans la forêt",
                "Le vieux poste grésille alors que personne ne le touche. Une voix murmure : « Si vous entendez trois coups, ne répondez pas. » Le journal du refuge mentionne une fréquence interdite : 17.04.",
                new Vector3(-224f, 0f, 214f), 11f));
            clues.Add(new StoryClue("airport_manifest", "Le vol sans passagers",
                "Le registre de l'aéroport indique une évacuation complète. Pourtant, aucun nom n'est inscrit sur la liste des passagers. Une annotation récente dit : « Ils sont revenus par la piste. »",
                new Vector3(220f, 0f, 228f), 12f));
            clues.Add(new StoryClue("hamlet_ledger", "Le registre du village",
                "Toutes les maisons ont été abandonnées le même soir. La dernière page porte une phrase écrite à la hâte : « La cloche sonne même quand on l'a retirée. »",
                new Vector3(166f, 0f, 104f), 10f));
            clues.Add(new StoryClue("cave_echo", "Les trois coups",
                "Dans la grotte, trois coups résonnent derrière la roche. Tu en comptes trois. Puis un quatrième, juste derrière toi. Le carnet trouvé au sol porte le symbole du refuge.",
                new Vector3(-159f, 0f, -144f), 10f));
            clues.Add(new StoryClue("waterfall_signal", "La balise sous la cascade",
                "Le signal radio devient net près de la cascade. Une voix calme prononce ton nom, puis annonce une position au bord du lac. Tu n'as jamais communiqué ton identité à cette fréquence.",
                new Vector3(70f, 0f, 48f), 10f));
            clues.Add(new StoryClue("lake_coordinates", "Le dernier relevé",
                "Sous les débris du pont, tu trouves une carte annotée. Les coordonnées pointent vers le refuge central. Au dos : « Le danger n'est pas arrivé ici. Il était déjà parmi nous. »",
                new Vector3(-220f, 0f, -225f), 12f));
            clues.Add(new StoryClue("refuge_source", "La voix du refuge",
                "Le poste du refuge s'allume sans alimentation. L'enregistrement démarre avec ta propre voix : « Si tu écoutes ceci, ne laisse personne ouvrir la porte du sous-sol. » Tu n'as jamais enregistré ce message. Le dossier suivant est verrouillé.",
                Vector3.zero, 9f));
        }

        private void LoadJournal()
        {
            discoveredCount = 0;
            journalEntries.Clear();
            for (int i = 0; i < clues.Count; i++)
            {
                if (PlayerPrefs.GetInt(SavePrefix + clues[i].id, 0) == 1)
                {
                    discoveredCount++;
                    journalEntries.Add(clues[i].title + "\n" + clues[i].body);
                }
            }

            FrontierFactionReputation reputation = player != null
                ? player.GetComponent<FrontierFactionReputation>() : null;
            if (reputation != null && reputation.HasChosenChapterOne)
                journalEntries.Add(reputation.LastDecision == "secret"
                    ? "DÉCISION : L'enregistrement a été gardé secret pour protéger le refuge."
                    : "DÉCISION : L'enregistrement a été révélé aux survivants.");
        }

        private void BuildInterface(Transform parent)
        {
            Button journalButton = CreateButton(parent, "JOURNAL", new Vector2(0.91f, 0.75f),
                new Vector2(164f, 58f), new Color(0.10f, 0.14f, 0.16f, 0.92f));
            journalButton.onClick.AddListener(ToggleJournal);

            objectiveText = CreateText(parent, "Story Objective", 19, new Vector2(0.5f, 0.79f),
                new Vector2(700f, 54f), TextAnchor.MiddleCenter, new Color(0.91f, 0.84f, 0.63f));

            eventPanel = CreatePanel(parent, "Story Event Panel", new Vector2(0.5f, 0.36f),
                new Vector2(960f, 290f), new Color(0.018f, 0.025f, 0.03f, 0.97f));
            eventText = CreateText(eventPanel.transform, "Story Event Text", 22, new Vector2(0.5f, 0.63f),
                new Vector2(900f, 180f), TextAnchor.MiddleCenter, new Color(0.91f, 0.89f, 0.81f));
            protectSecretButton = CreateButton(eventPanel.transform, "GARDER LE SECRET",
                new Vector2(0.28f, 0.13f), new Vector2(350f, 54f), new Color(0.20f, 0.25f, 0.20f, 1f));
            revealTruthButton = CreateButton(eventPanel.transform, "RÉVÉLER LA VÉRITÉ",
                new Vector2(0.72f, 0.13f), new Vector2(350f, 54f), new Color(0.34f, 0.17f, 0.13f, 1f));
            protectSecretButton.onClick.AddListener(() => ResolveChapterOneDecision(true));
            revealTruthButton.onClick.AddListener(() => ResolveChapterOneDecision(false));
            protectSecretButton.gameObject.SetActive(false);
            revealTruthButton.gameObject.SetActive(false);
            eventPanel.SetActive(false);

            journalPanel = CreatePanel(parent, "Field Journal Panel", new Vector2(0.5f, 0.5f),
                new Vector2(1120f, 760f), new Color(0.025f, 0.035f, 0.035f, 0.98f));
            CreateText(journalPanel.transform, "Journal Header", 30, new Vector2(0.5f, 0.92f),
                new Vector2(1000f, 60f), TextAnchor.MiddleCenter, new Color(0.83f, 0.72f, 0.49f)).text =
                "CARNET DE TERRAIN  •  DOSSIER 17.04";
            journalText = CreateText(journalPanel.transform, "Journal Entries", 21, new Vector2(0.5f, 0.48f),
                new Vector2(1000f, 590f), TextAnchor.UpperLeft, new Color(0.83f, 0.85f, 0.80f));
            Button close = CreateButton(journalPanel.transform, "FERMER", new Vector2(0.5f, 0.08f),
                new Vector2(190f, 58f), new Color(0.32f, 0.13f, 0.11f, 1f));
            close.onClick.AddListener(ToggleJournal);
            journalPanel.SetActive(false);

            GameObject overlay = new GameObject("Thriller Tension Overlay",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            overlay.transform.SetParent(parent, false);
            RectTransform overlayRect = overlay.GetComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = Vector2.zero;
            overlayRect.offsetMax = Vector2.zero;
            tensionOverlay = overlay.GetComponent<Image>();
            tensionOverlay.color = new Color(0.015f, 0.008f, 0.012f, 0f);
            tensionOverlay.raycastTarget = false;
        }

        private void Update()
        {
            if (player == null || journalOpen || eventPanel == null)
                return;

            scanTimer -= Time.deltaTime;
            if (scanTimer <= 0f)
            {
                scanTimer = 0.35f;
                ScanForClues();
            }

            if (!awaitingDecision && eventTimer > 0f)
            {
                eventTimer -= Time.unscaledDeltaTime;
                if (eventTimer <= 0f && eventPanel.activeSelf)
                    eventPanel.SetActive(false);
            }

            if (tensionTimer > 0f)
            {
                tensionTimer -= Time.unscaledDeltaTime;
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4.2f);
                float fade = Mathf.Clamp01(tensionTimer / 5f);
                Color tint = tensionOverlay.color;
                tint.a = (0.025f + pulse * 0.035f) * fade;
                tensionOverlay.color = tint;
            }
            else if (tensionOverlay.color.a > 0.001f)
            {
                Color tint = tensionOverlay.color;
                tint.a = Mathf.MoveTowards(tint.a, 0f, Time.unscaledDeltaTime * 0.08f);
                tensionOverlay.color = tint;
            }
        }

        private void ScanForClues()
        {
            Vector2 playerPosition = new Vector2(player.position.x, player.position.z);
            for (int i = 0; i < clues.Count; i++)
            {
                StoryClue clue = clues[i];
                if (i == clues.Count - 1 && discoveredCount < clues.Count - 1)
                    continue;
                string key = SavePrefix + clue.id;
                if (PlayerPrefs.GetInt(key, 0) == 1)
                    continue;

                Vector2 cluePosition = new Vector2(clue.position.x, clue.position.z);
                FrontierCharacterProgression progression = player.GetComponent<FrontierCharacterProgression>();
                float radiusBonus = progression != null ? progression.ExplorationRadiusBonus : 0f;
                float effectiveRadius = clue.radius + radiusBonus;
                if ((playerPosition - cluePosition).sqrMagnitude > effectiveRadius * effectiveRadius)
                    continue;

                PlayerPrefs.SetInt(key, 1);
                PlayerPrefs.Save();
                discoveredCount++;
                journalEntries.Add(clue.title + "\n" + clue.body);
                if (progression != null)
                    progression.AddExperience(65);
                ShowStoryEvent(clue);
                RefreshObjective();
                return;
            }
        }

        private void ShowStoryEvent(StoryClue clue)
        {
            if (eventText == null || eventPanel == null)
                return;
            eventText.text = "DOSSIER DÉCOUVERT  •  " + clue.title.ToUpperInvariant()
                + "\n\n" + clue.body + "\n\n[ Le carnet a été mis à jour ]";
            eventPanel.SetActive(true);
            awaitingDecision = clue.id == "refuge_source";
            if (protectSecretButton != null) protectSecretButton.gameObject.SetActive(awaitingDecision);
            if (revealTruthButton != null) revealTruthButton.gameObject.SetActive(awaitingDecision);
            eventTimer = awaitingDecision ? 0f : 9f;
            tensionTimer = 6f;
        }

        private void ShowFinalDecision()
        {
            if (eventPanel == null || eventText == null)
                return;
            eventText.text = "DOSSIER FINAL  •  LE REFUGE\n\n"
                + "Tu détiens une preuve qui peut protéger la garnison, mais condamner les survivants au silence. "
                + "La révéler pourrait sauver d'autres personnes, mais déstabiliser le refuge. "
                + "Cette décision modifiera durablement tes relations avec les factions.";
            awaitingDecision = true;
            eventTimer = 0f;
            protectSecretButton.gameObject.SetActive(true);
            revealTruthButton.gameObject.SetActive(true);
            eventPanel.SetActive(true);
            tensionTimer = 7f;
        }

        private void ResolveChapterOneDecision(bool protectRefuge)
        {
            FrontierFactionReputation reputation = player != null
                ? player.GetComponent<FrontierFactionReputation>() : null;
            if (reputation == null || !reputation.ApplyChapterOneDecision(protectRefuge))
                return;

            awaitingDecision = false;
            protectSecretButton.gameObject.SetActive(false);
            revealTruthButton.gameObject.SetActive(false);
            string decision = protectRefuge
                ? "Tu gardes l'enregistrement secret. Le refuge te fait davantage confiance, mais les survivants ignorent la vérité."
                : "Tu transmets l'enregistrement. Les survivants te soutiennent, mais la garnison doute de toi.";
            eventText.text = "CHOIX ENREGISTRÉ\n\n" + decision
                + "\n\n" + reputation.GetSummary()
                + "\n\nLa suite de l'histoire dépendra de cette décision.";
            journalEntries.Add("DÉCISION : " + decision);
            eventTimer = 14f;
            RefreshObjective();
            RefreshJournalText();
        }

        private void RefreshJournalText()
        {
            if (journalText == null)
                return;
            FrontierFactionReputation reputation = player != null
                ? player.GetComponent<FrontierFactionReputation>() : null;
            journalText.text = "INDICES : " + discoveredCount + " / " + clues.Count + "\n";
            if (reputation != null)
                journalText.text += reputation.GetSummary() + "\n";
            journalText.text += "\n";
            for (int i = 0; i < journalEntries.Count; i++)
                journalText.text += "────────────────────────\n" + journalEntries[i] + "\n\n";
        }

        private void RefreshObjective()
        {
            if (objectiveText == null)
                return;
            if (discoveredCount == 0)
                objectiveText.text = "OBJECTIF  •  Enquête sur les signaux radio près du refuge";
            else if (discoveredCount < clues.Count - 1)
                objectiveText.text = "ENQUÊTE  •  " + discoveredCount + " / " + clues.Count
                    + " indices retrouvés  •  Consulte le carnet";
            else if (discoveredCount < clues.Count)
                objectiveText.text = "RETOUR AU REFUGE  •  La dernière fréquence attend sous le poste radio";
            else
            {
                FrontierFactionReputation reputation = player != null
                    ? player.GetComponent<FrontierFactionReputation>() : null;
                objectiveText.text = reputation != null && !reputation.HasChosenChapterOne
                    ? "DÉCISION  •  Choisis le sort de l'enregistrement 17.04"
                    : "CHAPITRE I TERMINÉ  •  Le sous-sol doit rester fermé...";
            }
        }

        private void ToggleJournal()
        {
            journalOpen = !journalOpen;
            if (journalPanel != null)
                journalPanel.SetActive(journalOpen);
            if (eventPanel != null)
            {
                if (journalOpen)
                    eventPanel.SetActive(false);
                else if (awaitingDecision)
                    eventPanel.SetActive(true);
            }
            if (journalText != null)
            {
                if (journalEntries.Count == 0)
                    journalText.text = "Aucune note pour le moment. Explore les lieux abandonnés et écoute les indices.";
                else
                    RefreshJournalText();
            }
            Time.timeScale = journalOpen ? 0f : 1f;
        }

        private GameObject CreatePanel(Transform parent, string objectName, Vector2 anchor,
            Vector2 size, Color color)
        {
            GameObject panel = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private Button CreateButton(Transform parent, string label, Vector2 anchor, Vector2 size, Color color)
        {
            GameObject buttonObject = CreatePanel(parent, label + " Button", anchor, size, color);
            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = buttonObject.GetComponent<Image>();
            Text text = CreateText(buttonObject.transform, label + " Label", 20, new Vector2(0.5f, 0.5f),
                size - new Vector2(12f, 8f), TextAnchor.MiddleCenter, Color.white);
            text.text = label;
            return button;
        }

        private Text CreateText(Transform parent, string objectName, int fontSize, Vector2 anchor,
            Vector2 size, TextAnchor alignment, Color color)
        {
            GameObject textObject = new GameObject(objectName,
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private void OnDisable()
        {
            if (journalOpen)
                Time.timeScale = 1f;
        }
    }
}
