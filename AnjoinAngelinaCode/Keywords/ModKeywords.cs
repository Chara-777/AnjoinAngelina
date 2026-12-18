using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace AnjoinAngelina.AnjoinAngelinaCode.Keywords;

/// <summary>注册「送达」关键词（挂在这个空类上，由 RitsuLib 自动注册）。</summary>
[RegisterOwnedCardKeyword("delivered", CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.None)]
public sealed class DeliveredKeywordMarker
{
}

public static class ModKeywords
{
    public const string DeliveredId = "ANJOIN_ANGELINA_KEYWORD_DELIVERED";

    /// <summary>「送达」关键词。</summary>
    public static CardKeyword Delivered => DeliveredId.GetModCardKeyword();
}
