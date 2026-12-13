using System;
using System.Numerics;

using IVSDKDotNet;
using IVSDKDotNet.Enums;
using static IVSDKDotNet.Native.Natives;

namespace CCL.GTAIV
{
    /// <summary>
    /// Contains extensions for the <see cref="IVPed"/> class.
    /// <para>
    /// <see cref="NativePed"/> is the single implementation of handle-based ped operations.
    /// Wherever an equivalent member exists there, the extension resolves the ped once via
    /// <see cref="GetNativePed(IVPed)"/> and delegates to it. Every method is a no-op (or returns a
    /// neutral default) when the ped is <see langword="null"/> or no longer exists.
    /// </para>
    /// </summary>
    public static class IVPedExtensions
    {
        #region Methods
        /// <summary>
        /// Adds ammo to the given <paramref name="weapon"/> for this <see cref="IVPed"/>.
        /// </summary>
        /// <param name="ped"></param>
        /// <param name="weapon">The weapon to fill up the ammo.</param>
        /// <param name="amount">The amount of ammo to fill up.</param>
        public static void AddAmmoToChar(this IVPed ped, eWeaponType weapon, int amount)
        {
            if (TryGetExistingHandle(ped, out int handle))
                ADD_AMMO_TO_CHAR(handle, (int)weapon, amount);
        }

        /// <summary>
        /// Adds armour to this <see cref="IVPed"/>.
        /// </summary>
        /// <param name="ped"></param>
        /// <param name="amount">The amount of armour to fill up.</param>
        public static void AddArmourToChar(this IVPed ped, int amount)
        {
            if (TryGetExistingHandle(ped, out int handle))
                ADD_ARMOUR_TO_CHAR(handle, amount);
        }

        /// <summary>
        /// Sets if this <see cref="IVPed"/> is prevented from ragdolling.
        /// </summary>
        /// <param name="ped"></param>
        /// <param name="value"><see langword="true"/> to prevent ragdolling.</param>
        public static void PreventRagdoll(this IVPed ped, bool value)
        {
            NativePed p = GetNativePed(ped);
            if (p != null)
                p.PreventRagdoll = value;
        }

        public static void ApplyForce(this IVPed ped, Vector3 direction, Vector3 rotation)
        {
            GetNativePed(ped)?.ApplyForce(direction, rotation);
        }
        public static void ApplyForce(this IVPed ped, Vector3 direction)
        {
            GetNativePed(ped)?.ApplyForce(direction);
        }

        public static void ApplyForceRelative(this IVPed ped, Vector3 direction, Vector3 rotation)
        {
            GetNativePed(ped)?.ApplyForceRelative(direction, rotation);
        }
        public static void ApplyForceRelative(this IVPed ped, Vector3 direction)
        {
            GetNativePed(ped)?.ApplyForceRelative(direction);
        }

        public static void SetVelocity(this IVPed ped, Vector3 velocity)
        {
            NativePed p = GetNativePed(ped);
            if (p != null)
                p.Velocity = velocity;
        }

        public static void SetSenseRange(this IVPed ped, float range)
        {
            NativePed p = GetNativePed(ped);
            if (p != null)
                p.SenseRange = range;
        }
        public static void BlockAmbientAnims(this IVPed ped, bool block)
        {
            if (TryGetExistingHandle(ped, out int handle))
                BLOCK_CHAR_AMBIENT_ANIMS(handle, block);
        }
        public static void BlockGestureAnims(this IVPed ped, bool block)
        {
            NativePed p = GetNativePed(ped);
            if (p != null)
                p.BlockGestures = block;
        }
        public static void BlockPermanentEvents(this IVPed ped, bool block)
        {
            NativePed p = GetNativePed(ped);
            if (p != null)
                p.BlockPermanentEvents = block;
        }
        public static void SetCharWillFlyThroughWindscreen(this IVPed ped, bool set)
        {
            NativePed p = GetNativePed(ped);
            if (p != null)
                p.WillFlyThroughWindscreen = set;
        }
        public static void SetCurrentRoom(this IVPed ped, NativeRoom room)
        {
            NativePed p = GetNativePed(ped);
            if (p != null)
                p.CurrentRoom = room;
        }
        public static void SetAlwaysDiesOnLowHealth(this IVPed ped, bool set)
        {
            NativePed p = GetNativePed(ped);
            if (p != null)
                p.AlwaysDiesOnLowHealth = set;
        }
        public static void SetFireDamageMultiplier(this IVPed ped, float multiplier)
        {
            NativePed p = GetNativePed(ped);
            if (p != null)
                p.FireDamageMultiplier = multiplier;
        }
        public static void SetCharDrownsInWater(this IVPed ped, bool set)
        {
            if (TryGetExistingHandle(ped, out int handle))
                SET_CHAR_DROWNS_IN_WATER(handle, set);
        }

        /// <summary>
        /// Makes this <see cref="IVPed"/> say the given ambient speech phrase.
        /// Unlike <see cref="NativePed.SayAmbientSpeech(string)"/>, this does not cancel speech that is already playing.
        /// </summary>
        public static void SayAmbientSpeech(this IVPed ped, string phraseID)
        {
            if (TryGetExistingHandle(ped, out int handle))
                SAY_AMBIENT_SPEECH(handle, phraseID, true, true, 0);
        }
        public static void CancelAmbientSpeech(this IVPed ped)
        {
            GetNativePed(ped)?.CancelAmbientSpeech();
        }

        public static void SetHeading(this IVPed ped, float heading)
        {
            NativePed p = GetNativePed(ped);
            if (p != null)
                p.Heading = heading;
        }
        public static void SetHealth(this IVPed ped, uint health)
        {
            if (TryGetExistingHandle(ped, out int handle))
                SET_CHAR_HEALTH(handle, health);
        }

        public static void SetAsMissionChar(this IVPed ped)
        {
            GetNativePed(ped)?.BecomeMissionCharacter();
        }
        public static void MarkAsNoLongerNeeded(this IVPed ped)
        {
            GetNativePed(ped)?.NoLongerNeeded();
        }

        public static void ActivateDrunkRagdoll(this IVPed ped, int ragdollTime)
        {
            if (!TryGetExistingHandle(ped, out int handle))
                return;

            if (IS_PED_RAGDOLL(handle))
                return;

            SWITCH_PED_TO_RAGDOLL(handle, 0, ragdollTime, true, true, true, false);
            CREATE_NM_MESSAGE(true, (int)eNaturalMotionMessageID.nm079_bodyBalance);
            SET_NM_MESSAGE_FLOAT(89, 8.70000000f);
            SET_NM_MESSAGE_FLOAT(98, 0.60000000f);
            SET_NM_MESSAGE_FLOAT(81, 8.39999900f);
            SET_NM_MESSAGE_FLOAT(82, 0.70000000f);
            SET_NM_MESSAGE_INT(85, ragdollTime + 1);
            SET_NM_MESSAGE_BOOL(95, true);
            SET_NM_MESSAGE_FLOAT(101, 0.80000000f);
            SET_NM_MESSAGE_FLOAT(102, 999.00000000f);
            SET_NM_MESSAGE_FLOAT(84, 1.40000000f);
            SET_NM_MESSAGE_FLOAT(83, 1.95000000f);
            SET_NM_MESSAGE_FLOAT(94, 1.00000000f);
            SET_NM_MESSAGE_FLOAT(110, 0.00000000f);
            SET_NM_MESSAGE_FLOAT(111, 0.10000000f);
            SET_NM_MESSAGE_FLOAT(112, 0.10000000f);
            SET_NM_MESSAGE_FLOAT(108, 0.00000000f);
            SET_NM_MESSAGE_FLOAT(113, 0.60000000f);
            SET_NM_MESSAGE_FLOAT(109, 0.20000000f);
            SET_NM_MESSAGE_FLOAT(91, 0.10000000f);
            SET_NM_MESSAGE_FLOAT(93, 0.10000000f);
            SET_NM_MESSAGE_FLOAT(106, -0.30000000f);
            SEND_NM_MESSAGE(handle);
        }

        public static void LeaveGroup(this IVPed ped)
        {
            GetNativePed(ped)?.LeaveGroup();
        }

        public static void Delete(this IVPed ped)
        {
            GetNativePed(ped)?.Delete();
        }
        #endregion

        #region Functions
        /// <summary>
        /// Gets the handle for this <see cref="IVPed"/>.
        /// <para>Can be used for calling native functions like <see cref="EXPLODE_CHAR_HEAD(int)"/> which requires a ped handle.</para>
        /// </summary>
        /// <param name="ped"></param>
        /// <returns>If successful, the handle of this <see cref="IVPed"/> is returned. Otherwise, 0.</returns>
        public static int GetHandle(this IVPed ped)
        {
            if (ped == null)
                return 0;

            UIntPtr ptr = ped.GetUIntPtr();
            if (ptr == UIntPtr.Zero)
                return 0;

            return (int)IVPools.GetPedPool().GetIndex(ptr);
        }

        /// <summary>
        /// Checks if this <see cref="IVPed"/> exists.
        /// </summary>
        /// <param name="ped"></param>
        /// <returns>True if this <see cref="IVPed"/> exists. Otherwise, false.</returns>
        public static bool Exists(this IVPed ped)
        {
            return TryGetExistingHandle(ped, out _);
        }

        /// <summary>
        /// Converts this <see cref="IVPed"/> instance to a <see cref="NativePed"/> object.
        /// </summary>
        /// <param name="ped">The <see cref="IVPed"/> instance to convert.</param>
        /// <returns>A <see cref="NativePed"/> object representing the specified <see cref="IVPed"/> instance, or <see langword="null"/> if the <paramref name="ped"/> is <see langword="null"/> or does not exist.</returns>
        public static NativePed GetNativePed(this IVPed ped)
        {
            return TryGetExistingHandle(ped, out int handle) ? new NativePed(handle) : null;
        }

        public static bool IsRequiredForMission(this IVPed ped)
        {
            NativePed p = GetNativePed(ped);
            return p != null && p.IsRequiredForMission;
        }

        /// <summary>
        /// Gets the <see cref="Rectangle3D"/> (or bounds) of this <see cref="IVPed"/> with their current model.
        /// </summary>
        /// <param name="ped"></param>
        /// <returns>If successful, the <see cref="Rectangle3D"/> of this <see cref="IVPed"/> is returned. Otherwise, <see cref="Rectangle3D.Empty()"/> is returned.</returns>
        public static Rectangle3D GetModelRect3D(this IVPed ped)
        {
            if (!TryGetExistingHandle(ped, out int handle))
                return Rectangle3D.Empty();

            GET_CHAR_MODEL(handle, out uint pModel);

            if (pModel == 0)
                return Rectangle3D.Empty();

            GET_MODEL_DIMENSIONS(pModel, out Vector3 min, out Vector3 max);
            return Rectangle3D.FromModelBounds(ped.Matrix.Pos, min, max);
        }

        /// <summary>
        /// Gets if there are any chars near this <see cref="IVPed"/>.
        /// </summary>
        /// <param name="ped"></param>
        /// <param name="radius">The radius in which to search for.</param>
        /// <returns>True if there are any chars in the area around this <see cref="IVPed"/>. Otherwise, false.</returns>
        public static bool AreAnyCharsNearChar(this IVPed ped, float radius)
        {
            return TryGetExistingHandle(ped, out int handle) && ARE_ANY_CHARS_NEAR_CHAR(handle, radius);
        }

        /// <summary>
        /// Gets if the <see cref="IVPed"/> is sitting in any vehicle.
        /// </summary>
        /// <param name="ped"></param>
        /// <returns>True if this <see cref="IVPed"/> is sitting in any vehicle. Otherwise, false.</returns>
        public static bool IsInVehicle(this IVPed ped)
        {
            NativePed p = GetNativePed(ped);
            return p != null && p.IsSittingInVehicle();
        }

        /// <summary>
        /// Gets the model of this <see cref="IVPed"/>.
        /// </summary>
        /// <param name="ped"></param>
        /// <returns>The model of this <see cref="IVPed"/>.</returns>
        public static uint GetCharModel(this IVPed ped)
        {
            if (!TryGetExistingHandle(ped, out int handle))
                return 0;

            GET_CHAR_MODEL(handle, out uint pModel);
            return pModel;
        }

        /// <summary>
        /// Gets the gender of this <see cref="IVPed"/>.
        /// </summary>
        /// <param name="ped"></param>
        /// <returns>One of the 3 items in the <see cref="PedGender"/> enum.</returns>
        public static PedGender GetCharGender(this IVPed ped)
        {
            return GetNativePed(ped)?.Gender ?? PedGender.Unknown;
        }

        /// <summary>
        /// Gets the <see cref="ePedType"/> of this <see cref="IVPed"/>.
        /// </summary>
        /// <param name="ped"></param>
        /// <returns>The <see cref="ePedType"/>. Warning: Can also return <see cref="ePedType.PED_TYPE_CIV_MALE"/> on error.</returns>
        public static ePedType GetPedType(this IVPed ped)
        {
            return GetNativePed(ped)?.PedType ?? ePedType.PED_TYPE_CIV_MALE;
        }

        /// <summary>
        /// Gets the height above ground of this <see cref="IVPed"/>.
        /// </summary>
        /// <param name="ped"></param>
        /// <returns>The height above ground value.</returns>
        public static float GetHeightAboveGround(this IVPed ped)
        {
            return GetNativePed(ped)?.HeightAboveGround ?? 0f;
        }

        public static float GetHeading(this IVPed ped)
        {
            return GetNativePed(ped)?.Heading ?? 0f;
        }
        public static uint GetHealth(this IVPed ped)
        {
            if (!TryGetExistingHandle(ped, out int handle))
                return 0;

            GET_CHAR_HEALTH(handle, out uint health);
            return health;
        }

        public static float GetSpeed(this IVPed ped)
        {
            if (!TryGetExistingHandle(ped, out int handle))
                return 0f;

            GET_CHAR_SPEED(handle, out float speed);
            return speed;
        }
        public static Vector3 GetVelocity(this IVPed ped)
        {
            return GetNativePed(ped)?.Velocity ?? Vector3.Zero;
        }

        public static NativeRoom GetCurrentRoom(this IVPed ped)
        {
            return GetNativePed(ped)?.CurrentRoom;
        }
        public static PedAnimationController GetAnimationController(this IVPed ped)
        {
            return TryGetExistingHandle(ped, out int handle) ? new PedAnimationController(handle) : PedAnimationController.Empty();
        }
        public static PedTaskController GetTaskController(this IVPed ped)
        {
            return TryGetExistingHandle(ped, out int handle) ? PedTaskController.FromHandle(handle) : PedTaskController.Empty();
        }

        /// <summary>
        /// Attaches a <see cref="NativeBlip"/> to this <see cref="IVPed"/>.
        /// </summary>
        /// <param name="ped"></param>
        /// <returns>If successful, the attached <see cref="NativeBlip"/> is returned. Otherwise, <see langword="null"/>.</returns>
        public static NativeBlip AttachBlip(this IVPed ped)
        {
            return GetNativePed(ped)?.AttachBlip();
        }

        public static bool CanCharSeeChar(this IVPed source, int targetPed, float sourcePedViewDistance = 50f, float sourcePedFOV = 90f)
        {
            if (targetPed <= 0)
                return false;
            if (!Exists(source))
                return false;
            if (!DOES_CHAR_EXIST(targetPed))
                return false;

            // Get the position of the target ped
            GET_CHAR_COORDINATES(targetPed, out Vector3 targetPedPosition);

            Vector3 toTarget = targetPedPosition - source.Matrix.Pos;

            // Check if within view distance
            if (Vector3.Distance(source.Matrix.Pos, targetPedPosition) > sourcePedViewDistance)
                return false;

            // Normalize the vector to target
            toTarget = Vector3.Normalize(toTarget);

            // Calculate the angle between the forward direction and the direction to the target
            float dotProduct = Vector3.Dot(Helper.HeadingToDirection(source.GetHeading()), toTarget);
            float angleToTarget = (float)Math.Acos(dotProduct) * (180f / (float)Math.PI); // Convert to degrees

            // Check if within field of view
            if (angleToTarget > sourcePedFOV / 2f)
                return false;

            // Check if source ped has a clear line-of-sight to the target ped
            return !IVWorld.ProcessLineOfSight(source.Matrix.Pos, targetPedPosition, out IVLineOfSightResults res, 1);
        }
        public static bool CanCharSeeChar(this IVPed source, IVPed targetPed, float sourcePedViewDistance = 50f, float sourcePedFOV = 90f)
        {
            if (!TryGetExistingHandle(targetPed, out int targetHandle))
                return false;

            return CanCharSeeChar(source, targetHandle, sourcePedViewDistance, sourcePedFOV);
        }

        /// <summary>
        /// The single null/existence guard used by every extension in this class.
        /// </summary>
        /// <returns><see langword="true"/> with the ped handle if <paramref name="ped"/> is not <see langword="null"/> and exists. Otherwise <see langword="false"/> and a handle of 0.</returns>
        private static bool TryGetExistingHandle(IVPed ped, out int handle)
        {
            handle = GetHandle(ped);
            if (handle != 0 && DOES_CHAR_EXIST(handle))
                return true;

            handle = 0;
            return false;
        }
        #endregion
    }
}
