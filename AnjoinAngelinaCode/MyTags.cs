using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AnjoinAngelina.AnjoinAngelinaCode;

[RegisterOwnedCardTag(nameof(Antigravity))]
[RegisterOwnedCardTag("Send")]
[RegisterOwnedCardTag("Originium")]
// [RegisterOwnedCardTag(nameof(Heavy2))] // 添加更多就新加这个特性
public class MyTags
{
    public static readonly CardTag Antigravity = ModContentRegistry.GetQualifiedCardTagId(Entry.ModId, nameof(Antigravity)).GetModCardTag();

    /// <summary>「寄送」标签：被寄送/与寄送机制相关的卡牌使用。</summary>
    public static readonly CardTag Send = ModContentRegistry.GetQualifiedCardTagId(Entry.ModId, "Send").GetModCardTag();

    /// <summary>「源石」标签：源石类卡牌使用。</summary>
    public static readonly CardTag Originium = ModContentRegistry.GetQualifiedCardTagId(Entry.ModId, "Originium").GetModCardTag();

    // public static readonly CardTag Heavy2 = ModContentRegistry.GetQualifiedCardTagId(Entry.ModId, nameof(Heavy2)).GetModCardTag();
}