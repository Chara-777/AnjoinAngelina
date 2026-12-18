using Godot;

namespace AnjoinAngelina.AnjoinAngelinaCode.Characters;

/// <summary>
/// 战斗开始时播放入场动画（start），播完回到 idle。
/// 入场帧的内容比待机帧更靠下（包含落地部分），所以播放期间整体上移，
/// 让最后一帧的脚底与待机帧对齐，避免“卡到地下”。
/// </summary>
public partial class AngelinaIntroAnimator : Node
{
    /// <summary>入场帧与待机帧脚底的差值 × 缩放。</summary>
    private const float IntroYOffset = 91f;

    public override async void _Ready()
    {
        // 等一帧，避免被角色状态机的初始 idle 覆盖。
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        AnimatedSprite2D? sprite = FindSprite(GetParent());
        if (sprite == null || !sprite.SpriteFrames.HasAnimation("start"))
        {
            return;
        }

        float baseY = sprite.Position.Y;
        sprite.Position = new Vector2(sprite.Position.X, baseY - IntroYOffset);

        sprite.Play("start");

        float speed = (float)sprite.SpriteFrames.GetAnimationSpeed("start");
        int count = sprite.SpriteFrames.GetFrameCount("start");
        float seconds = speed > 0f ? count / speed : 1f;

        await ToSignal(GetTree().CreateTimer(Mathf.Max(seconds, 0.1f)), SceneTreeTimer.SignalName.Timeout);

        if (IsInstanceValid(sprite))
        {
            sprite.Position = new Vector2(sprite.Position.X, baseY);
            sprite.Play("idle");
        }
    }

    private static AnimatedSprite2D? FindSprite(Node? node)
    {
        if (node == null)
        {
            return null;
        }

        if (node is AnimatedSprite2D sprite)
        {
            return sprite;
        }

        foreach (Node child in node.GetChildren())
        {
            AnimatedSprite2D? found = FindSprite(child);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }
}
