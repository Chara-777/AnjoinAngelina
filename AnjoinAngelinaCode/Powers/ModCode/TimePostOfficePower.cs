using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Saves.Runs;
using AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>时间邮局：每回合第一张被寄送的牌复制一份加入寄送队列。</summary>
[RegisterPower]
public sealed class TimePostOfficePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png");

    [SavedProperty]
    public int CopiesPerTurn { get; set; } = 1;

    private int _usedThisTurn;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature == base.Owner)
        {
            _usedThisTurn = 0;
        }

        await Task.CompletedTask;
    }

    public async Task OnCardSent(PlayerChoiceContext choiceContext, SendPower send, CardModel card)
    {
        if (_usedThisTurn >= Math.Max(1, CopiesPerTurn) || !base.Owner.IsAlive)
        {
            return;
        }

        if (!send.HasSendSpace)
        {
            return;
        }

        _usedThisTurn++;

        Player? player = base.Owner.Player;
        if (player == null)
        {
            return;
        }

        // 复制出来的牌必须通过 AddGeneratedCardToCombat 登记进 CombatState，
        // 否则之后打出时会报 "must be added to a CombatState before playing it"。
        // 用 CreateCard 从原型生成（CreateClone 出来的实例不在 CombatState 里）。
        CardModel canonical = card.CanonicalInstance ?? card;
        CardModel clone = player.Creature.CombatState!.CreateCard(canonical, player);
        if (card.IsUpgraded && !clone.IsUpgraded)
        {
            CardCmd.Upgrade(clone, CardPreviewStyle.None);
        }
        await CardPileCmd.AddGeneratedCardToCombat(clone, PileType.Exhaust, player);
        await send.AddToQueue(choiceContext, clone);
    }


    public override LocString Description
    {
        get
        {
            LocString loc = new LocString("powers", Id.Entry + ".description");
            loc.Add("CopiesPerTurn", CopiesPerTurn);
            return loc;
        }
    }
}
