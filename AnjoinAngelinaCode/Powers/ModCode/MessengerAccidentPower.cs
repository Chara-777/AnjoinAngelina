using MegaCrit.Sts2.Core.Localization;
using AnjoinAngelina.AnjoinAngelinaCode.Clue;
using System.Linq;
using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Powers.ModCode;

/// <summary>信使的意外：这场战斗中每累计寄送 5 张牌，向线索库加入一张随机线索。</summary>
[RegisterPower]
public sealed class MessengerAccidentPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"{Entry.ResPath}/images/powers/test.png",
        BigIconPath: $"{Entry.ResPath}/images/powers/test.png");

    [SavedProperty]
    public int Threshold { get; set; } = 3;

    private int _sentThisCombat;

    [SavedProperty]
    public int SentThisCombat
    {
        get => _sentThisCombat;
        set => _sentThisCombat = value;
    }

    /// <summary>SendPower 成功把一张牌放进寄送队列后调用。</summary>
    public async Task OnCardSent(PlayerChoiceContext choiceContext, Player player)
    {
        if (!base.Owner.IsAlive)
        {
            return;
        }

        _sentThisCombat++;

        int threshold = Math.Max(1, Threshold);
        while (_sentThisCombat >= threshold && base.Amount > 0)
        {
            _sentThisCombat -= threshold;

            CardModel? clue = ClueRandom.Create(player);
            if (clue == null)
            {
                return;
            }

            await Clue.TryAddCard(player, clue, choiceContext);

            // 触发一次消耗一层，层数归零后移除。
            await PowerCmd.ModifyAmount(choiceContext, this, -1m, base.Owner, null);
        }

        if (base.Amount <= 0)
        {
            await PowerCmd.Remove(this);
        }
    }


    public override LocString Description
    {
        get
        {
            LocString loc = new LocString("powers", Id.Entry + ".description");
            loc.Add("Threshold", Threshold);
            return loc;
        }
    }
}
