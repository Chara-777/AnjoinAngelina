using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;

namespace AnjoinAngelina.AnjoinAngelinaCode.Rewards;

/// <summary>
/// 战斗奖励里的「随机线索」条目：描述为「安洁莉娜好像发现了什么」，
/// 领取后放进线索库（而不是卡组）。
/// </summary>
public sealed class ClueReward : SpecialCardReward
{
    private static readonly LocString ClueDescription = new("cards", "ANJOIN_ANGELINA_CLUE_REWARD");

    private readonly CardModel _card;

    public ClueReward(CardModel card, Player player) : base(card, player)
    {
        _card = card;
    }

    public override LocString Description => ClueDescription;

    protected override async Task<bool> OnSelect()
    {
        // 进入线索库（RunPersistent 自定义牌堆），而不是加入卡组。
        await AnjoinAngelina.AnjoinAngelinaCode.Powers.Clue.TryAddCard(base.Player, _card, new BlockingPlayerChoiceContext());
        return true;
    }
}
