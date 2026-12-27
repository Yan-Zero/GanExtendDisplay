using System;
using System.Collections.Generic;
using GanExtendDisplay.Config;

namespace GanExtendDisplay.Localization;

internal readonly record struct Text(string En, string ZhCn, string Ja)
{
    public string Resolve() => Strings.CurrentLanguage switch
    {
        Language.ZhCn => ZhCn,
        Language.Ja   => Ja,
        _             => En,
    };
}

internal enum Language
{
    En,
    ZhCn,
    Ja,
}

internal static class Strings
{
    public static Language CurrentLanguage
    {
        get
        {
            var code = Lang.langCode;
            if (string.IsNullOrEmpty(code))
                return Lang.isJP ? Language.Ja : Language.En;

            if (code.Equals("CN", StringComparison.OrdinalIgnoreCase)
                || code.Equals("ZHTW", StringComparison.OrdinalIgnoreCase)
                || code.StartsWith("ZH", StringComparison.OrdinalIgnoreCase))
                return Language.ZhCn;

            if (code.Equals("JP", StringComparison.OrdinalIgnoreCase)
                || code.Equals("JA", StringComparison.OrdinalIgnoreCase))
                return Language.Ja;

            return Language.En;
        }
    }

    public static readonly Text HotkeysHeader = new(
        "Hotkeys",
        "快捷键说明",
        "ショートカット"
    );

    public static readonly Text HotkeysHint = new(
        "Hold LeftAlt: reveal Hidden  |  LeftAlt+CapsLock: lock reveal\nLeftAlt+End: toggle mod (live Patch/Unpatch)  |  LeftAlt+Home: debug.showExtra",
        "按住 LeftAlt：临时显示「按 Alt 显示」项  ｜  LeftAlt + CapsLock：锁定常显\nLeftAlt + End：动态开关整个 Mod（实时 Patch / Unpatch）  ｜  LeftAlt + Home：切换原版调试信息",
        "LeftAlt長押し：「Altで表示」を一時表示  ｜  LeftAlt+CapsLock：表示固定\nLeftAlt+End：Modの動的ON/OFF（即時Patch/Unpatch）  ｜  LeftAlt+Home：デバッグ情報切替"
    );

    public static readonly Text ModulesHeader = new(
        "Modules (Setting to Disable unpatches immediately)",
        "功能模块开关（设为「禁用」将立即动态卸载 Harmony 钩子）",
        "モジュール設定（「無効」で即座にHarmonyパッチを解除）"
    );

    public static readonly Text CharaLinesHeader = new(
        "Character Hover Lines",
        "角色悬停详情行设置",
        "キャラクター詳細表示行"
    );

    public static readonly Text PcFactionOnlyLabel = new(
        "Player faction only",
        "仅对己方阵营显示",
        "自勢力のみ表示"
    );

    private static readonly Dictionary<DisplayOption, Text> OptionLabels = new()
    {
        [DisplayOption.Keep]    = new("Keep (Always Show)", "常显 (Keep)",       "常時表示 (Keep)"),
        [DisplayOption.Hide]    = new("Hide (Hold Alt)",    "按 Alt 显示 (Hide)", "Alt長押し (Hide)"),
        [DisplayOption.Disable] = new("Disable",            "禁用 (Disable)",    "無効 (Disable)"),
    };

    private static readonly Dictionary<ModuleId, (Text Title, Text Desc)> ModuleTexts = new()
    {
        [ModuleId.Chara] = (
            new("Character Hover", "角色悬停信息", "キャラクター詳細表示"),
            new("Threat level, rarity, affinity, stats, resists, favorite gifts, and abilities.",
                "显示等级威胁度、稀有度、好感、状态、抗性、八维、喜好礼物与主动技能。",
                "脅威度・レアリティ・好感度・ステータス・耐性・好みの贈り物・アビリティを表示します。")
        ),
        [ModuleId.Thing] = (
            new("Ground Items", "地面物品信息", "地面アイテム情報"),
            new("Show rarity badge, level, material, price, and lock level on ground items.",
                "鼠标指向地面物品时显示稀有度标记、等级、材质、价格与开锁等级。",
                "地面アイテムにレアリティ・Lv・素材・価格・施錠Lvを表示します。")
        ),
        [ModuleId.Interact] = (
            new("Zones & Harvest Tasks", "大地图与采集交互", "マップ・採集情報"),
            new("Show zone danger level on world map; tool level and crop growth on harvest.",
                "大地图显示区域危险等级；采集/农作时显示工具等级判定与作物生长/枯萎阶段。",
                "ワールドマップの危険度Lv、採集時の道具Lv判定および作物の成長段階を表示します。")
        ),
        [ModuleId.Notification] = (
            new("Notification Widgets", "状态通知栏数值", "通知ウィジェット数値"),
            new("Display exact numeric values on condition, stat, and buff notifications.",
                "在左侧状态、异常状态与 Buff 通知图标上直接显示精确数值。",
                "状態・バフ・デバフ通知に正確な数値を表示します。")
        ),
        [ModuleId.Enchant] = (
            new("Enchantments & DNA", "附魔与基因精确数值", "エンチャント・遺伝子数値"),
            new("Append exact numeric values to equipment enchantment stars and DNA tooltips.",
                "在装备附魔星级旁和基因面板条目后追加精确数值。",
                "装備エンチャントの星表示および遺伝子ツールチップに正確な数値を追加します。")
        ),
    };

    private static readonly Dictionary<CharaLineId, (Text Title, Text Desc)> CharaLineTexts = new()
    {
        [CharaLineId.Line1] = (
            new("Line 1 — Identity & Style", "第 1 行：身份与战斗风格", "1行目：基本情報・戦闘スタイル"),
            new("Gender, age, [Race / Job / AI], armor skill, and attack style.",
                "性别、年龄、[种族 / 职业 / 战术 AI]、护甲技能与攻击风格。",
                "性別・年齢・[種族 / 職業 / AI]・防具スキル・攻撃スタイル。")
        ),
        [CharaLineId.Line2] = (
            new("Line 2 — Combat Stats", "第 2 行：生命与战斗数值", "2行目：HP・防御・速度"),
            new("HP, DV (dodge), PV (protection), and Speed.",
                "生命值 (HP)、闪避 (DV)、防御 (PV) 与速度。",
                "HP・DV（回避）・PV（防御）・速度。")
        ),
        [CharaLineId.Line3] = (
            new("Line 3 — Stamina & Works", "第 3 行：精力、饥饿与工作爱好", "3行目：スタミナ・満腹度・仕事/趣味"),
            new("SP, hunger value, works, and hobbies.",
                "精力 (SP)、饥饿度数值，以及角色的工作与爱好。",
                "SP・空腹度・仕事および趣味。")
        ),
        [CharaLineId.Line4] = (
            new("Line 4 — Mana, Weight & EXP", "第 4 行：魔力、负重与经验", "4行目：MP・重量・経験値"),
            new("MP, carried weight vs. limit, and EXP to next level.",
                "魔力 (MP)、当前负重 / 上限与升级经验。",
                "MP・所持重量 / 上限・次レベルまでの経験値。")
        ),
        [CharaLineId.Resist] = (
            new("Resistances", "元素抗性行", "属性耐性"),
            new("All non-zero elemental resistances with color coding.",
                "按属性配色显示全部非零元素抗性。",
                "0以外の全属性耐性を色分け表示します。")
        ),
        [CharaLineId.Attributes] = (
            new("Core Attributes", "八维主属性行", "主能力値（8種）"),
            new("STR, CON, DEX, PER, LRN, WIL, MAG, and CHR.",
                "力量、体质、灵巧、感知、学习、意志、魔力、魅力。",
                "筋力・耐久・器用・感覚・学習・意思・魔力・魅力。")
        ),
        [CharaLineId.Favgift] = (
            new("Favorite Gift", "喜好礼物行", "好みの贈り物"),
            new("Preferred gift category and food (vanilla still shows once known).",
                "显示 NPC 喜欢的礼物类别与食物（即使禁用，已知喜好仍按原版显示）。",
                "好みの贈り物カテゴリと食べ物（無効でも判明済みの場合はバニラ通り表示）。")
        ),
        [CharaLineId.Act] = (
            new("Active Abilities", "主动技能行", "アビリティ一覧"),
            new("Active combat abilities with parent element annotations.",
                "显示角色的主动技能及其关联主属性。",
                "所持アビリティと関連属性を表示します。")
        ),
    };

    public static string OptionLabel(DisplayOption option) => OptionLabels[option].Resolve();

    public static (string Title, string Desc) ModuleText(ModuleId id)
    {
        var (title, desc) = ModuleTexts[id];
        return (title.Resolve(), desc.Resolve());
    }

    public static (string Title, string Desc) CharaLineText(CharaLineId id)
    {
        var (title, desc) = CharaLineTexts[id];
        return (title.Resolve(), desc.Resolve());
    }

    public static string FontSizeLabel(int size) => CurrentLanguage switch
    {
        Language.ZhCn => $"字体大小：{size}",
        Language.Ja   => $"フォントサイズ：{size}",
        _             => $"Font Size: {size}",
    };
}
