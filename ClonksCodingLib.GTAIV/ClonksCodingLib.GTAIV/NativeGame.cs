using System;
using System.ComponentModel;

using IVSDKDotNet;
using IVSDKDotNet.Enums;
using static IVSDKDotNet.Native.Natives;

namespace CCL.GTAIV
{
    /// <summary>
    /// Gives you easy access to native functions that are all about the game.
    /// </summary>
    public static class NativeGame
    {

        #region Variables and Properties
        // Variables
        /// <summary>Moved to <see cref="NativeScripts.IV_GameScripts"/>.</summary>
        [Obsolete("Use NativeScripts.IV_GameScripts instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly string[] IV_GameScripts = NativeScripts.IV_GameScripts;
        /// <summary>Moved to <see cref="NativeScripts.IV_MP_GameScripts"/>.</summary>
        [Obsolete("Use NativeScripts.IV_MP_GameScripts instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly string[] IV_MP_GameScripts = NativeScripts.IV_MP_GameScripts;
        /// <summary>Moved to <see cref="NativeScripts.TBOGT_GameScripts"/>.</summary>
        [Obsolete("Use NativeScripts.TBOGT_GameScripts instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly string[] TBOGT_GameScripts = NativeScripts.TBOGT_GameScripts;
        /// <summary>Moved to <see cref="NativeScripts.TBOGT_MP_GameScripts"/>.</summary>
        [Obsolete("Use NativeScripts.TBOGT_MP_GameScripts instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly string[] TBOGT_MP_GameScripts = NativeScripts.TBOGT_MP_GameScripts;
        /// <summary>Moved to <see cref="NativeScripts.TLAD_GameScripts"/>.</summary>
        [Obsolete("Use NativeScripts.TLAD_GameScripts instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly string[] TLAD_GameScripts = NativeScripts.TLAD_GameScripts;
        /// <summary>Moved to <see cref="NativeScripts.TLAD_MP_GameScripts"/>.</summary>
        [Obsolete("Use NativeScripts.TLAD_MP_GameScripts instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly string[] TLAD_MP_GameScripts = NativeScripts.TLAD_MP_GameScripts;

        /// <summary>Moved to <see cref="IVAnimationDatabase.Sets"/>.</summary>
        [Obsolete("Use IVAnimationDatabase.Sets instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly IVAnimSet[] IV_Animations = IVAnimationDatabase.Sets;

        // Properties
        /// <summary>
        /// Gets the current episode.
        /// </summary>
        public static Episode CurrentEpisode
        {
            get
            {
                return (Episode)GET_CURRENT_EPISODE();
            }
        }

        /// <summary>
        /// Gets if the game is in multiplayer.
        /// </summary>
        public static bool IsMultiplayer
        {
            get
            {
                return NETWORK_IS_SESSION_STARTED();
            }
        }
        /// <summary>
        /// Gets if the game is in ranked multiplayer.
        /// </summary>
        public static bool IsRankedMultiplayer
        {
            get
            {
                return NETWORK_IS_GAME_RANKED();
            }
        }

        /// <summary>
        /// Gets the current network mode.
        /// </summary>
        public static eGameType NetworkMode
        {
            get
            {
                if (!IsMultiplayer)
                    return eGameType.GAME_TYPE_SINGLEPLAYER;
                if (IsRankedMultiplayer)
                    return eGameType.GAME_TYPE_MULTIPLAYER_LIVE_RANKED;

                return IS_IN_LAN_MODE() ? eGameType.GAME_TYPE_MULTIPLAYER_LAN : eGameType.GAME_TYPE_MULTIPLAYER_LIVE;
            }
        }
        /// <summary>
        /// Gets the current game mode.
        /// </summary>
        public static NetworkGameMode NetworkGameMode
        {
            get
            {
                if (!IsMultiplayer)
                    return NetworkGameMode.None;

                return (NetworkGameMode)NETWORK_GET_GAME_MODE();
            }
        }

        /// <summary>
        /// Gets the number of players.
        /// </summary>
        public static uint PlayerCount
        {
            get
            {
                return GET_NUMBER_OF_PLAYERS();
            }
        }

        /// <summary>
        /// Gets how many players there are currently.
        /// </summary>
        public static uint GameTime
        {
            get
            {
                GET_GAME_TIMER(out uint t);
                return t;
            }
        }
        /// <summary>
        /// Gets the frame time.
        /// </summary>
        public static float FrameTime
        {
            get
            {
                GET_FRAME_TIME(out float t);
                return t;
            }
        }
        /// <summary>
        /// Gets the fps based on the frame time.
        /// </summary>
        public static float FPS
        {
            get
            {
                return 1.0f / FrameTime;
            }
        }

        /// <summary>
        /// Gets or sets the current radio station.
        /// </summary>
        public static eRadioStation RadioStation
        {
            get
            {
                return (eRadioStation)GET_PLAYER_RADIO_STATION_INDEX();
            }
            set
            {
                RETUNE_RADIO_TO_STATION_INDEX((uint)value);
            }
        }

        /// <summary>
        /// Gets or sets if a minigame is currently in progress.
        /// </summary>
        public static bool IsMinigameInProgress
        {
            get
            {
                return IS_MINIGAME_IN_PROGRESS();
            }
            set
            {
                SET_MINIGAME_IN_PROGRESS(value);
            }
        }
        /// <summary>
        /// Sets if emergency services are allowed.
        /// </summary>
        public static bool AllowEmergencyServices
        {
            set
            {
                ALLOW_EMERGENCY_SERVICES(value);
            }
        }
        /// <summary>
        /// Sets if the max ammo cap is disabled.
        /// </summary>
        public static bool DisableMaxAmmoLimit
        {
            set
            {
                ENABLE_MAX_AMMO_CAP(!value);
            }
        }
        /// <summary>
        /// Sets if mad drivers should be switched on.
        /// </summary>
        public static bool MadDrivers
        {
            set
            {
                SWITCH_MAD_DRIVERS(value);
            }
        }

        /// <summary>
        /// Sets the zoom of the radar.
        /// </summary>
        public static int RadarZoom
        {
            set
            {
                SET_RADAR_ZOOM(value);
            }
        }
        /// <summary>
        /// Sets the time scale.
        /// </summary>
        public static float TimeScale
        {
            set
            {
                SET_TIME_SCALE(value);
            }
        }
        /// <summary>
        /// Sets the wanted multiplier.
        /// </summary>
        public static float WantedMultiplier
        {
            set
            {
                SET_WANTED_MULTIPLIER(value);
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Does an auto save.
        /// </summary>
        public static void DoAutoSave()
        {
            DO_AUTO_SAVE();
        }
        /// <summary>
        /// Shows the save menu.
        /// </summary>
        public static void ShowSaveMenu()
        {
            ACTIVATE_SAVE_MENU();
        }

        /// <summary>
        /// Plays an audio event with the given name.
        /// </summary>
        /// <param name="eventName">The name of the event.</param>
        public static void PlayAudioEvent(string eventName)
        {
            PLAY_AUDIO_EVENT(eventName);
        }
        /// <summary>
        /// Starts playing the credits music.
        /// </summary>
        public static void PlayCreditsMusic()
        {
            IVTheScripts.SetDummyThread();
            START_END_CREDITS_MUSIC();
            IVTheScripts.RestorePreviousThread();
        }
        /// <summary>
        /// Stops playing the credits music.
        /// </summary>
        public static void StopCreditsMusic()
        {
            IVTheScripts.SetDummyThread();
            STOP_END_CREDITS_MUSIC();
            IVTheScripts.RestorePreviousThread();
        }
        /// <summary>
        /// Previews a ringtone with the given id.
        /// </summary>
        /// <param name="ringtoneId">The ringtone id to preview.</param>
        public static void PreviewRingtone(int ringtoneId)
        {
            IVTheScripts.SetDummyThread();
            PREVIEW_RINGTONE(ringtoneId);
            IVTheScripts.RestorePreviousThread();
        }
        /// <summary>
        /// Stops the current ringtone preview.
        /// </summary>
        public static void StopRingtonePreview()
        {
            IVTheScripts.SetDummyThread();
            STOP_PREVIEW_RINGTONE();
            IVTheScripts.RestorePreviousThread();
        }

        /// <summary>
        /// Pauses the game. Used when you open the Games for Windows Live overlay.
        /// </summary>
        public static void Pause()
        {
            PAUSE_GAME();
        }
        /// <summary>
        /// Unpauses the game.
        /// </summary>
        public static void Unpause()
        {
            UNPAUSE_GAME();
        }

        /// <summary>Moved to <see cref="NativeScripts.RequestScript"/>.</summary>
        [Obsolete("Use NativeScripts.RequestScript instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void RequestScript(string name) { NativeScripts.RequestScript(name); }
        /// <summary>Moved to <see cref="NativeScripts.MarkScriptAsNoLongerNeeded"/>.</summary>
        [Obsolete("Use NativeScripts.MarkScriptAsNoLongerNeeded instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void MarkScriptAsNoLongerNeeded(string name) { NativeScripts.MarkScriptAsNoLongerNeeded(name); }
        /// <summary>Moved to <see cref="NativeScripts.TerminateScriptsWithThisName"/>.</summary>
        [Obsolete("Use NativeScripts.TerminateScriptsWithThisName instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void TerminateScriptsWithThisName(string name) { NativeScripts.TerminateScriptsWithThisName(name); }

        /// <summary>
        /// Displays a custom help message at the top left of the screen.
        /// </summary>
        /// <param name="text">The text you want to display.</param>
        /// <param name="noSound">If the message should display without any sound.</param>
        /// <param name="forever">If the message should be visible all the time. Make sure to call <see cref="CLEAR_HELP"/> once you're done.</param>
        /// <param name="targetReplacementGXT">
        /// This method works by replacing the text of an unused GXT entry to show your own custom <paramref name="text"/>.<br/>
        /// If you like to specify which GXT entry should be replaced, you can do that here.<br/>
        /// This can be useful to check if a help message is currently being displayed by using <see cref="IS_THIS_HELP_MESSAGE_BEING_DISPLAYED(string)"/>.
        /// </param>
        public static void DisplayCustomHelpMessage(string text, bool noSound = false, bool forever = false, string targetReplacementGXT = "PLACEHOLDER_1")
        {
            IVText.TheIVText.ReplaceTextOfTextLabel(targetReplacementGXT, text);
            
            if (noSound)
            {
                if (forever)
                    PRINT_HELP_FOREVER_WITH_STRING_NO_SOUND(targetReplacementGXT, "STRING");
                else
                    PRINT_HELP_WITH_STRING_NO_SOUND(targetReplacementGXT, "STRING");
            }
            else
            {
                if (forever)
                    PRINT_HELP_FOREVER(targetReplacementGXT);
                else
                    PRINT_HELP(targetReplacementGXT);
            }
        }
        #endregion

        #region Functions
        public static int GetIntegerStatistic(eIntStatistic stat)
        {
            return GET_INT_STAT((int)stat);
        }
        public static void SetIntegerStatistic(eIntStatistic stat, int value)
        {
            SET_INT_STAT((int)stat, value);
        }

        public static float GetFloatStatistic(eFloatStatistic stat)
        {
            return GET_FLOAT_STAT((int)stat);
        }
        public static void SetFloatStatistic(eFloatStatistic stat, float value)
        {
            SET_FLOAT_STAT((int)stat, value);
        }

        public static int GetPlayerPedHandle(uint playerId)
        {
            int playerIndex = CONVERT_INT_TO_PLAYERINDEX(playerId);
            GET_PLAYER_CHAR(playerIndex, out int handle);
            return handle;
        }
        public static int GetPlayerPedHandle()
        {
            return GetPlayerPedHandle(GET_PLAYER_ID());
        }

        public static string GetCommonWeaponName(eWeaponType type)
        {
            switch (type)
            {
                case eWeaponType.WEAPON_BASEBALLBAT:    return "Baseball Bat";
                case eWeaponType.WEAPON_POOLCUE:        return "Pool Cue";
                case eWeaponType.WEAPON_KNIFE:          return "Knife";
                case eWeaponType.WEAPON_GRENADE:        return "Grenade";
                case eWeaponType.WEAPON_MOLOTOV:        return "Molotov";
                case eWeaponType.WEAPON_PISTOL:         return "Pistol";
                case eWeaponType.WEAPON_DEAGLE:         return "Deagle";
                case eWeaponType.WEAPON_SHOTGUN:        return "Shotgun";
                case eWeaponType.WEAPON_BARETTA:        return "Baretta";
                case eWeaponType.WEAPON_MICRO_UZI:      return "Micro SMG";
                case eWeaponType.WEAPON_MP5:            return "SMG";
                case eWeaponType.WEAPON_AK47:           return "Assault Rifle";
                case eWeaponType.WEAPON_M4:             return "Carbine Rifle";
                case eWeaponType.WEAPON_SNIPERRIFLE:    return "Sniper Rifle";
                case eWeaponType.WEAPON_M40A1:          return "Combat Sniper";
                case eWeaponType.WEAPON_RLAUNCHER:      return "Rocket Launcher";
                case eWeaponType.WEAPON_FTHROWER:       return "Flame Thrower";
                case eWeaponType.WEAPON_MINIGUN:        return "Minigun";
                case eWeaponType.WEAPON_EPISODIC_1:     return "Grenade Launcher";
                case eWeaponType.WEAPON_EPISODIC_2:     return "Assault Shotgun";
                case eWeaponType.WEAPON_EPISODIC_4:     return "Pool Cue";
                case eWeaponType.WEAPON_EPISODIC_6:     return "Sawn-Off Shotgun";
                case eWeaponType.WEAPON_EPISODIC_7:     return "Automatic 9mm";
                case eWeaponType.WEAPON_EPISODIC_8:     return "Pipe Bomb";
                case eWeaponType.WEAPON_EPISODIC_9:     return "Pistol .44";
                case eWeaponType.WEAPON_EPISODIC_10:    return "Explosive Automatic Shotgun";
                case eWeaponType.WEAPON_EPISODIC_11:    return "Automatic Shotgun";
                case eWeaponType.WEAPON_EPISODIC_12:    return "Assault SMG";
                case eWeaponType.WEAPON_EPISODIC_13:    return "Gold SMG";
                case eWeaponType.WEAPON_EPISODIC_14:    return "Advanced MG";
                case eWeaponType.WEAPON_EPISODIC_15:    return "Advanced Sniper";
                case eWeaponType.WEAPON_EPISODIC_16:    return "Sticky Bomb";
                case eWeaponType.WEAPON_EPISODIC_21:    return "Parachute";
                case eWeaponType.WEAPON_CAMERA:         return "Camera";
                case eWeaponType.WEAPON_OBJECT:         return "Object";
            }

            return "Unknown";
        }

        /// <summary>Moved to <see cref="NativeScripts.StartNewScript"/>.</summary>
        [Obsolete("Use NativeScripts.StartNewScript instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static uint StartNewScript(string name, uint stackSize) { return NativeScripts.StartNewScript(name, stackSize); }
        /// <summary>Moved to <see cref="NativeScripts.GetScriptInstances"/>.</summary>
        [Obsolete("Use NativeScripts.GetScriptInstances instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static uint GetScriptInstances(string name) { return NativeScripts.GetScriptInstances(name); }
        /// <summary>Moved to <see cref="NativeScripts.DoesScriptExists"/>.</summary>
        [Obsolete("Use NativeScripts.DoesScriptExists instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static bool DoesScriptExists(string name) { return NativeScripts.DoesScriptExists(name); }
        /// <summary>Moved to <see cref="NativeScripts.IsScriptRunning"/>.</summary>
        [Obsolete("Use NativeScripts.IsScriptRunning instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static bool IsScriptRunning(string name) { return NativeScripts.IsScriptRunning(name); }
        /// <summary>Moved to <see cref="NativeScripts.HasScriptLoaded"/>.</summary>
        [Obsolete("Use NativeScripts.HasScriptLoaded instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static bool HasScriptLoaded(string name) { return NativeScripts.HasScriptLoaded(name); }

        /// <summary>
        /// Generates a hash from the given string.
        /// <para>Useful for getting the hash for a model from the model's name.</para>
        /// </summary>
        /// <param name="str">The string to generate the hash from.</param>
        /// <returns>The hash from the given string.</returns>
        public static int GenerateHash(string str)
        {
            return GET_HASH_KEY(str);
        }
        #endregion

    }
}
