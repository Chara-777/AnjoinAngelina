using System.Linq;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.CardPiles;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers;

[ModInitializer(nameof(Init))]
public class Clue
{
    public const string ModId = "AnjoinAngelina";
    public static readonly Logger Logger = RitsuLibFramework.CreateLogger(ModId);
    public static bool CardShouldBeVisible = true;
    public static PileType VoidPile;

    /// <summary>线索库最多容纳的牌数。</summary>
    public const int MaxCardCount = 10;

    /// <summary>
    /// 往线索库里加一张牌。
    /// 未满：直接加入。
    /// 已满：如果调用方提供了可交互的选择上下文，就让玩家选一张旧线索替换（可以取消放弃）；
    ///       没有上下文（例如遗物/奖励结算）时直接放弃这张新线索。
    /// </summary>
    public static async Task<bool> TryAddCard(MegaCrit.Sts2.Core.Entities.Players.Player? player,
        MegaCrit.Sts2.Core.Models.CardModel? card,
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext? choiceContext = null)
    {
        if (player == null || card == null)
        {
            return false;
        }

        CardPile pile = VoidPile.GetPile(player);
        if (pile.Cards.Count < MaxCardCount)
        {
            await MegaCrit.Sts2.Core.Commands.CardPileCmd.Add(card, VoidPile);
            return true;
        }

        // 满了：没有可用的选择上下文就直接放弃。
        if (choiceContext == null || choiceContext is MegaCrit.Sts2.Core.GameActions.Multiplayer.ThrowingPlayerChoiceContext)
        {
            return false;
        }

        List<MegaCrit.Sts2.Core.Models.CardModel> current = pile.Cards.ToList();
        if (current.Count == 0)
        {
            await MegaCrit.Sts2.Core.Commands.CardPileCmd.Add(card, VoidPile);
            return true;
        }

        // 在提示里显示「这次获得的线索是哪张」，玩家再决定要不要替换。
        MegaCrit.Sts2.Core.Localization.LocString prompt =
            new("cards", "ANJOIN_ANGELINA_CLUE_REPLACE");
        prompt.Add("NewCard", card.Title);

        MegaCrit.Sts2.Core.CardSelection.CardSelectorPrefs prefs = new(prompt, 1)
        {
            Cancelable = true,
            // 需要手动点确定，否则网格界面没有确认按钮。
            RequireManualConfirmation = true,
        };

        IEnumerable<MegaCrit.Sts2.Core.Models.CardModel> picked =
            await MegaCrit.Sts2.Core.Commands.CardSelectCmd.FromSimpleGrid(choiceContext, current, player, prefs);

        MegaCrit.Sts2.Core.Models.CardModel? replaced = picked.FirstOrDefault();
        if (replaced == null)
        {
            // 玩家放弃：新线索不入手，旧线索原样保留。
            return false;
        }

        pile.RemoveInternal(replaced);
        pile.InvokeCardRemoved(replaced);
        await MegaCrit.Sts2.Core.Commands.CardPileCmd.Add(card, VoidPile);
        return true;
    }
    
    public static void Init()
    {
        var registry = ModCardPileRegistry.For(ModId);
        VoidPile = registry.RegisterOwned("clue", new ModCardPileSpec
        {
            // Scope 决定了牌堆的生命周期，
            // CombatOnly：每次战斗创建，战斗结束时销毁
            // RunPersistent：同一局游戏内可跨战斗保留（仅存于内存，需自行写入存档）
            Scope = ModCardPileScope.RunPersistent,
            // Style 决定了牌堆按钮放置的位置，
            // Headless：不可见
            // TopBarDeck：顶栏牌组按钮旁
            // BottomLeft：战斗UI左下（抽牌堆附近）
            // BottomRight：战斗UI右下（消耗堆附近）
            // ExtraHand：额外手牌容器
            Style = ModCardPileUiStyle.TopBarDeck,
            // 锚点，见下
            Anchor = ModCardPileAnchor.Default,
            IconPath = $"{Entry.ResPath}/images/characters/AnjoinAngelina_Clue.png",
            // 点击打开
            OnOpen = ctx => ctx.ShowDefaultPileScreen(),
            // 只有安洁莉娜的玩家才看到线索库。
            VisibleWhen = ctx => ctx.Player?.Character is AnjoinAngelinaCharacter,
        }).PileType;
    }
}