using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Cards;

[RegisterCard(typeof(AnjoinAngelinaCardPool))]
public class EmergencyEscort : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = 1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Attack;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Uncommon;
    // 目标类型（AnyEnemy 表示任意敌人）。
    private const TargetType CardTarget = TargetType.AnyEnemy;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = true;

    // 卡图资源。
    // 如果你按这行代码写，文件名就对应 AnjoinAngelina/images/cards/AnjoinAngelinaStrike.png。
    // 这里的 res://AnjoinAngelina/... 是 Godot 资源路径，对应的是你的资源文件夹名字。
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCardAttack.png");

    // CanonicalVars 翻译是“规范值”，指卡牌的基础数值。
    // 添加一个 DamageVar 意为指定卡牌的基础伤害是多少；它会自动绑定到本地化里的 {Damage:diff()} 占位符。
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        // 实际伤害由 SEND × RIDE 动态计算，并写回 Damage 供文本/伤害预览直接显示。
        new DamageVar(0m, ValueProp.Move),

        new CardsVar("SEND",0),
        new CardsVar("RIDE",5),
        new CardsVar(3),
        new HitCountVar("ExtraHit",1)
    ];

    /// <summary>新战斗开始时寄送队列为空，紧急护送的显示值也归零。</summary>
    public override Task BeforeCombatStart()
    {
        DynamicVars["SEND"].BaseValue = 0m;
        DynamicVars["Damage"].BaseValue = 0m;
        return Task.CompletedTask;
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => 
    [
    ];
    public EmergencyEscort() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
    
    // 打出时的效果逻辑。
    // 尖塔2使用了 async 和 await 来控制效果逻辑顺序执行，和尖塔1的 action 类似。
    // DamageCmd.Attack 会按当前 DynamicVars.Damage 的值造成攻击伤害。
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        // 以寄送队列的当前内容刷新 SEND / Damage，避免战斗开始时沿用旧值。
        SendStatic();

        await DamageCmd.Attack(base.DynamicVars["Damage"].BaseValue).
            WithHitCount(base.DynamicVars["SEND"].BaseValue >= base.DynamicVars.Cards.BaseValue
                ? 1 + base.DynamicVars["ExtraHit"].IntValue : 1).
            FromCard(this, cardPlay).
            Targeting(cardPlay.Target)
            .Execute(choiceContext);
    }

    /// <summary>重新统计当前寄送队列数量并写回 SEND。</summary>
    public void SendStatic()
    {
        DynamicVars["SEND"].UpgradeValueBy(-DynamicVars["SEND"].BaseValue);
        SendPower send=base.Owner.Creature.GetPower<SendPower>();
        if (send != null)
        {
            DynamicVars["SEND"].UpgradeValueBy(send.GetSelectedCard().Count);
        }

        // 文本直接显示 Damage，而不是依赖 SEND 的倍率公式。
        DynamicVars["Damage"].BaseValue =
            DynamicVars["SEND"].BaseValue * DynamicVars["RIDE"].BaseValue;
    }

    /// <summary>寄送队列变化时刷新该玩家手牌中所有紧急护送的显示。</summary>
    public static void RefreshAll(Player player)
    {
        if (player == null)
        {
            return;
        }

        foreach (CardPile pile in player.Piles)
        {
            foreach (CardModel card in pile.Cards.ToList())
            {
                if (card is not EmergencyEscort escort)
                {
                    continue;
                }

                escort.SendStatic();
                // 只有手牌里的卡有可见节点；其他牌堆的卡会在之后抽到时带上最新的 SEND。
                NCard? node = NCard.FindOnTable(card);
                node?.UpdateVisuals(pile.Type, CardPreviewMode.Normal);
            }
        }
    }

    // 升级后的效果逻辑。
    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(-1);
    }
}