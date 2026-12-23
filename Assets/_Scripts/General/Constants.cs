using UnityEngine;

public static class Constants
{
    public static class Prefs
    {
        public const string MasterVolume = "MasterVolume";
        public const string BGMVolume = "BGMVolume";
        public const string SFXVolume = "SFXVolume";
        public const string Language = "Language";
    }

    public static class Scene
    {
        public const string Title = "TitleScene";
        public const string Saloon = "SaloonScene";
        public const string Game = "GameScene";
    }

    public static class Anim
    {
        public static readonly int Attack = Animator.StringToHash("Attack");
        public static readonly int Death = Animator.StringToHash("Death");
    }
}
