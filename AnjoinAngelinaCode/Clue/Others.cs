using AnjoinAngelina.AnjoinAngelinaCode.Characters;
using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AnjoinAngelina.AnjoinAngelinaCode.Clue;

[RegisterCard(typeof(AnjoinAngelinaStatus))]
public class Others : ModCardTemplate
{
    // 基础耗能。
    private const int BaseEnergyCost = -1;
    // 卡牌类型。
    private const CardType CardKind = CardType.Status;
    // 卡牌稀有度。
    private const CardRarity CardRarityValue = CardRarity.Token;
    // 目标类型（Self 表示自己）。 AnyEnemy
    private const TargetType CardTarget = TargetType.None;
    // 是否在卡牌图鉴中显示。
    private const bool ShowInCardLibrary = false;

    // 卡图资源。
    // 如果你按这行代码写，文件名就对应 AnjoinAngelina/images/cards/AnjoinAngelinaDefend.png。
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.ResPath}/images/cards/DefaultCard.png");
    
    public Others() : base(BaseEnergyCost, CardKind, CardRarityValue, CardTarget, ShowInCardLibrary)
    {
    }
}