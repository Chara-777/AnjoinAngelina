using AnjoinAngelina.AnjoinAngelinaCode;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.AnjoinAngelinaCode.Clue;
using AnjoinAngelina.AnjoinAngelinaCode.Powers;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.AnjoinAngelinaCode.Rewards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Combat.SecondaryResources;
using STS2RitsuLib.Interactions.RightClick;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.Relics;

// RegisterRelic 会把遗物注册进指定遗物池。
// RegisterCharacterStarterRelic 会把它作为 AnjoinAngelinaCharacter 的初始遗物。
[RegisterRelic(typeof(AnjoinAngelinaRelicPool))]
[RegisterCharacterStarterRelic(typeof(AnjoinAngelinaCharacter))]
public sealed class AnjoinAngelinaRelic : ModRelicTemplate,IModRightClickableRelic
{
    // 经过的问号数量（SavedProperty：跟随存档，并在联机中由框架同步）。
    [SavedProperty(SerializationCondition.SaveIfNotTypeDefault)]
    public int RoomsEntered { get; set; }

    // 待发放线索数量：等下一场战斗开始时统一发放（房间切换期间发放会卡死）。
    [SavedProperty(SerializationCondition.SaveIfNotTypeDefault)]
    public int PendingClues { get; set; }

    // 存储经过的地点类型（SavedProperty 只支持基础类型，这里用 int 存 MapPointType）。
    [SavedProperty(SerializationCondition.SaveIfNotTypeDefault)]
    public int[] RecordedPoints { get; set; } = [];

    // 本场战斗是否已经发放过线索（纯战斗内状态，不存档）。
    [SavedProperty(SerializationCondition.SaveIfNotTypeDefault)]
    public bool GrantedThisCombat { get; set; }
    // 本场战斗从线索库取出、还没结算的线索（不存档；退出重进后线索库恢复成没取过的样子）。
    private readonly List<(CardModel PileCard, CardModel Copy)> _takenClues = new();

    // 稀有度。
    public override RelicRarity Rarity => RelicRarity.Starter;

    // 遗物上显示「待发放线索」数量。
    public override bool ShowCounter => true;

    public override int DisplayAmount => PendingClues;

    // 遗物的数值（当前没有需要显示在遗物上的数字）。
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
    ];

    // 图片资源统一放在 AssetProfile 里配置。
    // 三个路径可以先指向同一张图。后续有高清图或轮廓图时再拆开。
    public override RelicAssetProfile AssetProfile => new(
        // 小图标（原版 85x85）。
        IconPath: $"{Entry.ResPath}/images/relics/{GetType().Name}.png",
        // 轮廓图标（原版 85x85）。
        IconOutlinePath: $"{Entry.ResPath}/images/relics/{GetType().Name}.png",
        // 大图标（原版 256x256）。
        BigIconPath: $"{Entry.ResPath}/images/relics/{GetType().Name}.png");

    //每次进入房间时检测如果之前没有进入过则记录下来
    /*MapPointType
    {
        Unassigned, 未设置
        Unknown, 问号房
        Shop, 商店
        Treasure, 宝箱
        RestSite, 火堆
        Monster, 怪物
        Elite, 精英
        Boss, 首领
        Ancient 先古之民
    }*/
    public override async Task BeforeRoomEntered(AbstractRoom room)
    {
        MapPoint? currentMapPoint = base.Owner.RunState.CurrentMapPoint;
        if (currentMapPoint == null)
        {
            return;
        }

        int pointType = (int)currentMapPoint.PointType;
        if (!RecordedPoints.Contains(pointType))
        {
            RecordedPoints = [.. RecordedPoints, pointType];
        }

        if (currentMapPoint.PointType == MapPointType.Unknown)
        {
            RoomsEntered++;
            if (RoomsEntered >= 2)
            {
                RoomsEntered = 0;
                // 房间切换期间操作线索堆会卡死，记下来，下一场战斗开始时一起发。
                PendingClues++;
                InvokeDisplayAmountChanged();
            }
        }
    }
    // 按 xlsx：遗物只负责「每经过 2 次问号节点积攒 1 张线索，战斗开始时发放」。
    // 重量等失衡前置条件改由 AntigravityPower 在被施加时自行初始化。
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(base.Owner.Creature) && base.Owner.PlayerCombatState.TurnNumber <= 1)
        {
            Flash();

            // 发放「每两个问号节点」积攒的线索（计数等到战斗结束才清零）。
            if (PendingClues > 0 && !GrantedThisCombat)
            {
                // 能放多少放多少；线索库满了就保留剩余数量，下一场战斗继续发。
                while (PendingClues > 0)
                {
                    CardModel? clue = ClueRandom.Create(base.Owner);
                    if (clue == null)
                    {
                        break;
                    }

                    if (!await AnjoinAngelinaCode.Powers.Clue.TryAddCard(base.Owner, clue))
                    {
                        break;
                    }

                    PendingClues--;
                }

                InvokeDisplayAmountChanged();
                GrantedThisCombat = true;
            }
        }
    }
    // 每回合开始时，根据经过的节点类型数量给予点滴。
    // 如果经过了所有节点则给予写信。
    /*public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is CombatRoom)
        {
            await SecondaryResourceCmd.Gain(base.Owner, Lime.LimeId, (int)record.Count / 2);
            if (record.Count>=8)
            {
                await PowerCmd.Apply<WritealetterPower>(new ThrowingPlayerChoiceContext(),base.Owner.Creature, 1, base.Owner.Creature, null);
            }
        }
    }*/
    
    // 战斗结束时才清除线索获取计数。
    public override Task AfterCombatEnd(CombatRoom room)
    {
        // 不再清零 PendingClues：线索库满时没发出去的数量要留到下一场战斗。
        GrantedThisCombat = false;

        // 只要本场战斗从线索库里取出过，战斗结束就消耗掉（打出、弃掉、留在手里都算）；
        // 中途退出重进的不会走到这里，线索库会保持原样。
        CardPile pile = Clue.VoidPile.GetPile(base.Owner);
        foreach ((CardModel pileCard, CardModel copy) in _takenClues)
        {
            // 卡牌可能已经被打出/消耗而不在线索库里，先确认再移除，避免抛异常。
            if (!pile.Cards.Contains(pileCard))
            {
                continue;
            }

            pile.RemoveInternal(pileCard);
            pile.InvokeCardRemoved(pileCard);
        }

        _takenClues.Clear();
        return Task.CompletedTask;
    }

    /// <summary>战斗奖励里额外加入一张随机线索（和卡牌奖励一样出现在选择列表里）。</summary>
    public override Task BeforeCombatRewardOffered(RewardsSet rewards, CombatRoom room)
    {
        if (rewards.Player != base.Owner)
        {
            return Task.CompletedTask;
        }

        List<CardModel> pool = ModelDb.CardPool<ClueCardPool>()
            .GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint)
            .ToList();
        if (pool.Count == 0)
        {
            return Task.CompletedTask;
        }

        CardModel canonical = base.Owner.RunState.Rng.CombatCardGeneration.NextItem(pool);
        // SpecialCardReward 要求可变卡。
        // 用 RunState（ICardScope）生成属于该玩家的卡，才能放进线索库。
        ICardScope cardScope = (ICardScope)base.Owner.RunState;
        CardModel clueCard = cardScope.CreateCard(canonical, base.Owner);
        rewards.Rewards.Add(new ClueReward(clueCard, base.Owner));
        return Task.CompletedTask;
    }

    public async Task OnRightClick(ModRightClickExecutionContext context)
    {
        List<CardModel> available = Clue.VoidPile.GetPile(context.Player).Cards
            .Where(c => !_takenClues.Any(t => t.PileCard == c))
            .ToList();
        if (available.Count == 0)
        {
            return;
        }

        CardModel? selected = (await CardSelectCmd.FromSimpleGrid(context.PlayerChoiceContext,available,context.Player,
            new CardSelectorPrefs(RelicModel.L10NLookup("CHOICES_PARADOX.selectionScreenPrompt"), 1))).FirstOrDefault();
        if (selected == null)
        {
            return;
        }

        // 线索库先不动：只生成一份「当前战斗的副本」进手牌。
        // 这样战斗中退出重进，线索库仍然和没取过一样；只有战斗结束才会真正消耗。
        ICombatState? combatState = base.Owner?.Creature.CombatState;
        CardModel canonical = selected.CanonicalInstance ?? selected;
        CardModel fresh = combatState != null
            ? combatState.CreateCard(canonical, context.Player)
            : canonical;

        await CardPileCmd.AddGeneratedCardToCombat(fresh, PileType.Hand, context.Player);
        _takenClues.Add((selected, fresh));
    }
}
