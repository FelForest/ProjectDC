using UnityEngine;

public static class Constants
{
    public static class Prefs
    {
        public const string MasterVolume = "MasterVolume";
        public const string BGMVolume = "BGMVolume";
        public const string SFXVolume = "SFXVolume";
        public const string Language = "Language";
        public const string BattleSpeed = "BattleSpeed";
        public const string ScreenShake = "ScreenShake";
        public const string Vibration = "Vibration";
    }

    public static class Save
    {
        public const int Version = 1;

        public const string Folder = "Save";

        public const string CurrentRun = "CurrentRun.json";
        public const string Profile = "Profile.json";
        public const string RunHistory = "RunHistory.json";
    }

    public static class Scene
    {
        public const string Bootstrap = "BootstrapScene";
        public const string Title = "TitleScene";
        public const string Saloon = "SaloonScene";
        public const string Game = "GameScene";
    }

    public static class Anim
    {
        public static readonly int Attack = Animator.StringToHash("Attack");
        public static readonly int Death = Animator.StringToHash("Death");
    }

    public static class UI
    {
        public const string Title = "UI/TitleUI";
        public const string Saloon = "UI/SaloonUI";
        public const string Game = "UI/GameUI";
        
        public static class Popup
        {
            public const string Setting = "UI/Popup/Setting";
            public const string Inventory = "UI/Popup/Inventory";
            public const string Map = "UI/Popup/Map";
            public const string Pause = "UI/Popup/Pause";
            public const string Notice = "UI/Popup/Notice";
            public const string Confirm = "UI/Popup/Confirm";
        }

        public static class Tooltip
        {
            public const string Bullet = "UI/Tooltip/Bullet";
            public const string Buff = "UI/Tooltip/Buff";
        }
    }
}
