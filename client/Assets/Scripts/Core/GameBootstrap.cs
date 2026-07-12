using System;
using System.Linq;
using Game.Content;
using Game.Core.States;
using Game.Heroes;
using Game.Inventory;
using Game.Save;
using Game.UI;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// Single entry point for the game. Attach to one GameObject in Boot.unity, wire
    /// the four controller references in the Inspector, and press Play. Loads content
    /// and save data, builds the GameContext, wires controller navigation events to
    /// state changes, then enters MainMenuState.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private MainMenuController mainMenu;
        [SerializeField] private CampaignMapController campaignMap;
        [SerializeField] private BattleScreenController battleScreen;
        [SerializeField] private SummonScreenController summonScreen;

        private GameStateMachine _stateMachine;
        private GameContext _context;
        private ServiceLocator _services;

        private void Start()
        {
            _services = new ServiceLocator();

            _context = LoadOrCreateContext();
            _services.Register(_context);

            _stateMachine = new GameStateMachine();
            _services.Register(_stateMachine);

            mainMenu.Initialize(_context);
            campaignMap.Initialize(_context);
            battleScreen.Initialize(_context);
            summonScreen.Initialize(_context);

            WireNavigation();

            _stateMachine.ChangeState(new MainMenuState(mainMenu, _context));
        }

        private void WireNavigation()
        {
            mainMenu.PlayCampaignRequested += () =>
                _stateMachine.ChangeState(new CampaignMapState(campaignMap, _context));
            mainMenu.SummonRequested += () =>
                _stateMachine.ChangeState(new SummonState(summonScreen, _context));

            campaignMap.StageSelected += stageId =>
                _stateMachine.ChangeState(new BattleState(battleScreen, _context, stageId));
            campaignMap.BackRequested += () =>
                _stateMachine.ChangeState(new MainMenuState(mainMenu, _context));

            battleScreen.BattleFinished += () =>
                _stateMachine.ChangeState(new CampaignMapState(campaignMap, _context));

            summonScreen.BackRequested += () =>
                _stateMachine.ChangeState(new MainMenuState(mainMenu, _context));
        }

        private GameContext LoadOrCreateContext()
        {
            var content = ContentDatabase.LoadFromJson(
                Resources.Load<TextAsset>("Content/heroes").text,
                Resources.Load<TextAsset>("Content/items").text,
                Resources.Load<TextAsset>("Content/skills").text,
                Resources.Load<TextAsset>("Content/enemies").text,
                Resources.Load<TextAsset>("Content/stages").text);

            var saveService = new SaveService(Application.persistentDataPath);
            var save = saveService.Load() ?? CreateNewGameSave();
            saveService.Save(save);

            var inventory = new InventoryService();
            inventory.Items.AddRange(save.Items);

            var context = new GameContext
            {
                Content = content,
                Save = save,
                Inventory = inventory
            };
            context.ActiveTeamHeroInstanceIds.AddRange(
                save.Heroes.Take(GameContext.MaxTeamSize).Select(h => h.InstanceId));

            return context;
        }

        private static SaveData CreateNewGameSave()
        {
            var save = new SaveData { Gold = 100 };

            save.Heroes.Add(new HeroInstance(Guid.NewGuid().ToString(), "hero_thorne"));

            save.Items.Add(new InventoryItemInstance
            {
                InstanceId = Guid.NewGuid().ToString(),
                DefinitionId = "item_rusty_sword"
            });

            return save;
        }
    }
}
