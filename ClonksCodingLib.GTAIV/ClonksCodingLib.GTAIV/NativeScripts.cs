using System;

using static IVSDKDotNet.Native.Natives;

namespace CCL.GTAIV
{
    /// <summary>
    /// Gives you easy access to native functions that manage game scripts (sco), plus the lists of known script names.
    /// </summary>
    public static class NativeScripts
    {

        #region Variables
        /// <summary>A collection of all GTA IV sco script names. Taken from version 1080 of GTA IV.</summary>
        public static readonly string[] IV_GameScripts = SplitLines(Properties.Resources.IV_Scripts);
        /// <summary>A collection of all GTA IV Multiplayer sco script names. Taken from version 1080 of GTA IV.</summary>
        public static readonly string[] IV_MP_GameScripts = SplitLines(Properties.Resources.IV_MP_Scripts);
        /// <summary>A collection of all TBoGT sco script names. Taken from version 1080 of GTA IV.</summary>
        public static readonly string[] TBOGT_GameScripts = SplitLines(Properties.Resources.TBOGT_Scripts);
        /// <summary>A collection of all TBoGT Multiplayer sco script names. Taken from version 1080 of GTA IV.</summary>
        public static readonly string[] TBOGT_MP_GameScripts = SplitLines(Properties.Resources.TBOGT_MP_Scripts);
        /// <summary>A collection of all TLaD sco script names. Taken from version 1080 of GTA IV.</summary>
        public static readonly string[] TLAD_GameScripts = SplitLines(Properties.Resources.TLAD_Scripts);
        /// <summary>A collection of all TLaD Multiplayer sco script names. Taken from version 1080 of GTA IV.</summary>
        public static readonly string[] TLAD_MP_GameScripts = SplitLines(Properties.Resources.TLAD_MP_Scripts);
        #endregion

        #region Methods
        /// <summary>
        /// Requests a game script (sco).
        /// </summary>
        /// <param name="name">The script name without extension.</param>
        public static void RequestScript(string name)
        {
            if (!DoesScriptExists(name))
                return;

            REQUEST_SCRIPT(name);
        }
        /// <summary>
        /// Marks a game script (sco) as no longer needed.
        /// </summary>
        /// <param name="name">The script name without extension.</param>
        public static void MarkScriptAsNoLongerNeeded(string name)
        {
            if (!DoesScriptExists(name))
                return;

            MARK_SCRIPT_AS_NO_LONGER_NEEDED(name);
        }
        /// <summary>
        /// Terminates all game scripts (sco) with the given name.
        /// </summary>
        /// <param name="name">The script name without extension.</param>
        public static void TerminateScriptsWithThisName(string name)
        {
            if (!DoesScriptExists(name))
                return;

            TERMINATE_ALL_SCRIPTS_WITH_THIS_NAME(name);
        }
        /// <summary>
        /// Starts a new game script (sco).
        /// </summary>
        /// <param name="name">The script name without extension.</param>
        /// <param name="stackSize">Usually 1024?</param>
        /// <returns>Unknown.</returns>
        public static uint StartNewScript(string name, uint stackSize)
        {
            if (!DoesScriptExists(name))
                return 0;

            return START_NEW_SCRIPT(name, stackSize);
        }
        /// <summary>
        /// Gets how many game scripts (sco) are running.
        /// </summary>
        /// <param name="name">The script name without extension.</param>
        /// <returns>The number of scripts running.</returns>
        public static uint GetScriptInstances(string name)
        {
            return GET_NUMBER_OF_INSTANCES_OF_STREAMED_SCRIPT(name);
        }
        /// <summary>
        /// Checks if the given game script (sco) exists.
        /// </summary>
        /// <param name="name">The script name without extension.</param>
        /// <returns>True if the script exists. Otherwise, false.</returns>
        public static bool DoesScriptExists(string name)
        {
            return DOES_SCRIPT_EXIST(name);
        }
        /// <summary>
        /// Gets if the game script (sco) is running.
        /// </summary>
        /// <param name="name">The script name without extension.</param>
        /// <returns>True if the script is running. Otherwise, false.</returns>
        public static bool IsScriptRunning(string name)
        {
            if (!DoesScriptExists(name))
                return false;
            if (GetScriptInstances(name) <= 0)
                return false;

            return true;
        }
        /// <summary>
        /// Gets if the game script (sco) is loaded.
        /// </summary>
        /// <param name="name">The script name without extension.</param>
        /// <returns>True if the script is loaded. Otherwise, false.</returns>
        public static bool HasScriptLoaded(string name)
        {
            if (!DoesScriptExists(name))
                return false;

            return HAS_SCRIPT_LOADED(name);
        }
        #endregion

        /// <summary>
        /// Splits an embedded script list into names. Accepts both CRLF and LF, because the embedded text keeps whatever
        /// line endings the build checkout had, and drops empty entries such as the one after a trailing newline.
        /// </summary>
        private static string[] SplitLines(string text)
        {
            return text.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        }

    }
}
