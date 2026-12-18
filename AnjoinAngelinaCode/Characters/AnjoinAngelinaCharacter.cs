using AnjoinAngelina.AnjoinAngelinaCode;
using Godot;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Characters;
using STS2RitsuLib.Scaffolding.Godot;
using STS2RitsuLib.Scaffolding.Visuals.StateMachine;

namespace AnjoinAngelina.Characters;

[RegisterCharacter]
public sealed class AnjoinAngelinaCharacter : ModCharacterTemplate<AnjoinAngelinaCardPool, AnjoinAngelinaRelicPool, AnjoinAngelinaPotionPool>
{
    public static readonly Color ThemeColor = new(0.42f, 0.65f, 0.72f);

    private const string SceneRoot = $"{Entry.ResPath}/scenes/characters";
    private const string ImageRoot = $"{Entry.ResPath}/images/characters";
    private const string CharacterScenePath = $"{SceneRoot}/AnjoinAngelina_character_spine.tscn";
    private const string EnergyCounterScenePath = $"{SceneRoot}/AnjoinAngelina_energy_counter.tscn";
    private const string MerchantScenePath = $"{SceneRoot}/AnjoinAngelina_merchant.tscn";
    private const string RestSiteScenePath = $"{SceneRoot}/AnjoinAngelina_rest_site.tscn";
    private const string CharacterSelectBgScenePath = $"{SceneRoot}/AnjoinAngelina_character_select_bg.tscn";

    // 角色名称颜色。
    public override Color NameColor => ThemeColor;
    // 能量图标轮廓颜色。
    public override Color EnergyLabelOutlineColor => new(0.08f, 0.18f, 0.24f);
    // 地图绘制颜色。
    public override Color MapDrawingColor => ThemeColor;

    // 人物性别（男女中立）。
    public override CharacterGender Gender => CharacterGender.Feminine;

    // 初始血量和金币。
    public override int StartingHp => 75;
    public override int StartingGold => 99;

    // CharacterAssetProfile 按类别拆分。你只写需要替换的部分，其他字段会保留回退。
    // AssetProfile 只指定模板自带的静态占位资源；没有复制的音频、拖尾、转场等资源继续从占位角色回退。
    public override CharacterAssetProfile AssetProfile => new(
        Scenes: new CharacterSceneAssetSet(
            // 人物模型 tscn 路径。
            VisualsPath: CharacterScenePath,
            // 能量表盘 tscn 路径。
            EnergyCounterPath: EnergyCounterScenePath,
            // 商店人物场景。
            MerchantAnimPath: MerchantScenePath,
            // 篝火休息场景。
            RestSiteAnimPath: RestSiteScenePath),
        Ui: new CharacterUiAssetSet(
            // 游戏左上角头像、角色统计页头像、每日挑战角色头像。这个是场景而不是图片。参考下方附赠资源搭建。
            IconPath: $"{ImageRoot}/AnjoinAngelina_character_icon.png",
            // 人物头像路径。
            IconTexturePath: $"{ImageRoot}/AnjoinAngelina_character_icon.png",
            // 人物头像轮廓。
            IconOutlineTexturePath: $"{ImageRoot}/AnjoinAngelina_character_icon_outline.png",
            // 人物选择背景。
            CharacterSelectBgPath: CharacterSelectBgScenePath,
            // 人物选择图标。
            CharacterSelectIconPath: $"{ImageRoot}/AnjoinAngelina_character_select.png",
            // 人物选择图标-锁定状态。
            CharacterSelectLockedIconPath: $"{ImageRoot}/AnjoinAngelina_character_select_locked.png",
            // 地图上的角色标记图标、表情轮盘上的角色头像。
            MapMarkerPath: $"{ImageRoot}/AnjoinAngelina_map_marker.png"));

    // 某个字段没写时，RitsuLib 会从占位角色配置里补齐。
    public override string? PlaceholderCharacterId => "ironclad";
    // 如果你的人物不需要时间线小故事，加上这句。
    public override bool RequiresEpochAndTimeline => false;
    // 攻击和施法动画延迟，以对齐动画。静态占位资源不需要延迟。
    public override float AttackAnimDelay => 0f;
    public override float CastAnimDelay => 0f;

    protected override ModAnimStateMachine? SetupCustomCombatAnimationStateMachine(
        Node visualsRoot,
        CharacterModel character)
    {
        // Spine 模型由 GenerateAnimator 驱动，这里不需要非 Spine 状态机。
        return null;
    }
    
    protected override CreatureAnimator? SetupCustomCreatureAnimator(MegaSprite controller)
    {
        // 安洁莉娜骨骼的动画名：Idle / Attack / Skill1_Loop / Skill2_Loop / Idle_Charge / Die。
        AnimState idle = new("Idle", isLooping: true);
        AnimState attack = new("Attack");
        AnimState cast = new("Skill1_Loop");
        // 骨骼里没有受击动作，用 Skill1_End（0.5 秒）代替挨打。
        AnimState hit = new("Skill1_End");
        AnimState die = new("Die");
        AnimState relaxed = new("Idle_Charge", isLooping: true);

        CreatureAnimator creatureAnimator = new(idle, controller);
        creatureAnimator.AddAnyState("Idle", idle);
        creatureAnimator.AddAnyState("Dead", die);
        creatureAnimator.AddAnyState("Hit", hit);
        creatureAnimator.AddAnyState("Attack", attack);
        creatureAnimator.AddAnyState("Cast", cast);
        creatureAnimator.AddAnyState("Relaxed", relaxed);

        attack.NextState = idle;
        cast.NextState = idle;
        hit.NextState = idle;
        relaxed.AddBranch("Idle", idle);
        return creatureAnimator;
    }

    // 让 RitsuLib 把普通 Godot 场景转换成游戏需要的 NCreatureVisuals。
    // 自动转换人物场景，让你不需要手动挂脚本。复制即可。
    protected override NCreatureVisuals? TryCreateCreatureVisuals()
    {
        return RitsuGodotNodeFactories.CreateFromScenePath<NCreatureVisuals>(
            CharacterScenePath);
    }

    // 攻击建筑师的攻击特效列表。
    public override List<string> GetArchitectAttackVfx()
    {
        return
        [
            "vfx/vfx_attack_blunt",
            "vfx/vfx_heavy_blunt",
            "vfx/vfx_attack_slash",
            "vfx/vfx_bloody_impact",
            "vfx/vfx_rock_shatter"
        ];
    }
}
