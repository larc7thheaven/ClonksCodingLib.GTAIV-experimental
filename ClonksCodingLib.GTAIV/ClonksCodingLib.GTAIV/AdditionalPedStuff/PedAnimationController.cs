using static IVSDKDotNet.Native.Natives;

namespace CCL.GTAIV
{
    /// <summary>
    /// A simple animation controller for a ped, keyed on the ped handle. Uses native functions.
    /// </summary>
    public struct PedAnimationController
    {
        #region Variables and Properties
        // Variables
        private readonly int handle;

        // Properties
        /// <summary>
        /// Gets if this <see cref="PedAnimationController"/> is valid or not.
        /// </summary>
        public bool IsValid
        {
            get
            {
                return handle != 0;
            }
        }
        #endregion

        #region Constructor
        internal PedAnimationController(int pedHandle)
        {
            handle = pedHandle;
        }
        #endregion

        #region Methods
        public void Play(string animSet, string animName, float speed, int unknown, AnimationFlags flags)
        {
            if (!IsValid)
                return;

            PedTaskController.FromHandle(handle).PlayAnimation(animSet, animName, speed, unknown, flags);
        }
        public void Play(string animSet, string animName, float speed, AnimationFlags flags)
        {
            if (!IsValid)
                return;

            PedTaskController.FromHandle(handle).PlayAnimation(animSet, animName, speed, flags);
        }
        public void Play(string animSet, string animName, float speed)
        {
            if (!IsValid)
                return;

            PedTaskController.FromHandle(handle).PlayAnimation(animSet, animName, speed);
        }

        public void SetCurrentAnimationTime(string animSet, string animName, float time)
        {
            if (!IsValid)
                return;

            SET_CHAR_ANIM_CURRENT_TIME(handle, animSet, animName, time);
        }
        #endregion

        #region Functions
        /// <summary>
        /// Returns an invalid <see cref="PedAnimationController"/> which cannot be used to play any animations on a ped.
        /// </summary>
        /// <returns>An invalid <see cref="PedAnimationController"/>.</returns>
        public static PedAnimationController Empty()
        {
            return new PedAnimationController(0);
        }

        public bool IsPlaying(string animSet, string animName)
        {
            if (!IsValid)
                return false;

            return IS_CHAR_PLAYING_ANIM(handle, animSet, animName);
        }
        public float GetCurrentAnimationTime(string animSet, string animName)
        {
            if (!IsValid)
                return 0f;

            GET_CHAR_ANIM_CURRENT_TIME(handle, animSet, animName, out float time);
            return time;
        }
        #endregion
    }
}
