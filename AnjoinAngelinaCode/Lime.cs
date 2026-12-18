using Godot;
using STS2RitsuLib;
using STS2RitsuLib.Combat.SecondaryResources;
using AnjoinAngelina.Characters;
using MegaCrit.Sts2.Core.Helpers;

namespace AnjoinAngelina.AnjoinAngelinaCode;

public class Lime
{
    // 记录本场战斗里「曾经持有过技力」的玩家（用于消耗到 0 后仍保留 UI）。
    private static readonly HashSet<MegaCrit.Sts2.Core.Entities.Players.Player> _everHadLime = new();

    public static void ResetTrackers()
    {
        _everHadLime.Clear();
    }

    public static SecondaryResourceDefinition RageDefinition { get; private set; } = null!;
    public static string LimeId { get; private set; } = string.Empty;

    public static void Register()
    {
        var registry = RitsuLibFramework.GetSecondaryResourceRegistry(Entry.ModId);

        // 这是一个资源，无上限，战斗内存储。
        RageDefinition = registry.Register("skill", new SecondaryResourceDefinition(
            defaultAmount: 0,
            baseMaxAmount: null,
            turnStartPolicy: SecondaryResourceTurnStartPolicy.None,
            persistencePolicy: SecondaryResourcePersistencePolicy.Combat,
            smallIconPath:  $"{Entry.ResPath}/images/characters/lime_small.png",
            largeIconPath:  $"{Entry.ResPath}/images/characters/lime.png"
        ));
        LimeId = RageDefinition.Id;
        
        // 战斗计数器。使用的图标就是你注册时提供的图标
        registry.RegisterCombatUi(
            "mana_combat_counter",
            parent =>
            {
                var row = NSecondaryResourceCounter.Create(RageDefinition, new SecondaryResourceCounterStyle
                {
                    FontSize = 30,
                    // 和卡面技力数字同色：可用奶白、不可用红、描边用原版星星描边色。
                    PositiveColor = StsColors.cream,
                    ZeroColor = StsColors.cream,
                    OutlineColor = StsColors.defaultStarCostOutline,
                    FormatAmount = (amount, max) => amount.ToString(),
                    // 图标与数字都用 64×64 的方框，数字偏移归零 → 数字居中压在图标上。
                    CounterSize = new Vector2(64f, 64f),
                    IconSize = new Vector2(64f, 64f),
                    AmountLabelOffset = Vector2.Zero,
                    IconStyle = SecondaryResourceIconStyle.Default with
                    {
                        Size = new Vector2(64, 64),
                        HoverTip = SecondaryResourceHoverTipStyle.Default,
                    },
                });
                // 位置：能量计数器右下方一点，避开重量/能力图标。
                var energyCounter = parent.GetNode<Control>("%EnergyCounterContainer");
                row.Position = energyCounter.Position + new Vector2(75f, -72f);
                return row;
            },
            ctx => ctx.Node.Bind(ctx.Player)
        );

        // 安洁莉娜本人常驻显示；其他角色平时不显示，
        // 一旦真的持有过技力（被送过点数）就一直显示——哪怕已经消耗到 0。
        registry.RegisterCombatUiAlwaysVisibleWhen(
            "mana_combat_counter",
            ctx =>
            {
                if (ctx.Player == null)
                {
                    return false;
                }

                if (ctx.Amount != 0)
                {
                    _everHadLime.Add(ctx.Player);
                }

                return ctx.Player.Character is AnjoinAngelinaCharacter
                    || ctx.Amount != 0
                    || _everHadLime.Contains(ctx.Player);
            });
        // 卡牌面上的次级资源费用显示。使用的图标就是你注册时提供的图标
        registry.RegisterCardUi(
            "mana_card_ui",
            parent =>
            {
                var ui = NSecondaryResourceCardCostUi.Create(LimeId, new SecondaryResourceCardCostUiStyle
                {
                    SlotSize = new Vector2(58f, 58f),
                    IconSize = new Vector2(58f, 58f),
                    FontSize = 22,
                });

                // 卡面费用图标恢复为调整前的尺寸（仅影响费用 UI，不影响描述内图标）。
                ui.Scale = new Vector2(1.0f, 1.0f);

                ui.Position = CardIconPosition(parent);
                return ui;
            },
            ctx =>
            {
                ctx.Node.Refresh(ctx);
                ctx.Node.Scale = new Vector2(1.0f, 1.0f);

                // 每次刷新都重算位置：手牌在缩放/附魔出现时布局会变。
                if (ctx.Node.GetParent() is Node card)
                {
                    ctx.Node.Position = CardIconPosition(card);
                }
            }
        );
    }

    /// <summary>
    /// 直接对齐原版「星星」（储君资源）图标的位置：卡牌场景里本来就有 %StarIcon 节点，
    /// 位置是美术调好的，技力图标放同一个点即可，不会压住能量/附魔。
    /// </summary>
    private static Vector2 CardIconPosition(Node card)
    {
        if (card.GetNodeOrNull<Control>("%StarIcon") is { } starIcon)
        {
            return starIcon.Position;
        }

        TextureRect? energyIcon = card.GetNodeOrNull<TextureRect>("%EnergyIcon");
        return (energyIcon?.Position ?? Vector2.Zero) + new Vector2(-30f, 48f);
    }
}