using System;
using Game.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Button campaignButton;
        [SerializeField] private Button summonButton;
        [SerializeField] private TMP_Text goldText;
        [SerializeField] private RosterPanelController rosterPanel;

        public event Action PlayCampaignRequested;
        public event Action SummonRequested;

        public void Initialize(GameContext context)
        {
            campaignButton.onClick.AddListener(() => PlayCampaignRequested?.Invoke());
            summonButton.onClick.AddListener(() => SummonRequested?.Invoke());
            rosterPanel.Initialize(context);
            root.SetActive(false);
        }

        public void Show(GameContext context)
        {
            goldText.text = $"Gold: {context.Save.Gold}";
            rosterPanel.Refresh();
            root.SetActive(true);
        }

        public void Hide()
        {
            root.SetActive(false);
        }
    }
}
