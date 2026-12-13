using System.Numerics;

using IVSDKDotNet;
using IVSDKDotNet.Enums;
using static IVSDKDotNet.Native.Natives;

namespace CCL.GTAIV
{
    /// <summary>
    /// Gives you easy access to some native function tasks for a <see cref="IVPed"/>.
    /// </summary>
    public struct PedTaskController
    {

        #region Consts
        /// <summary>1 Hour</summary>
        public const int MAX_DURATION = 3600000;
        #endregion

        #region Variables and Properties
        // Variables
        /// <summary>
        /// The controller used while recording a <see cref="NativeTaskSequence"/>: tasks are issued with ped handle 0, which the game adds to the open sequence.
        /// </summary>
        internal static readonly PedTaskController TempTaskController = ForTaskSequence();

        private readonly int handle;
        private readonly bool wasCreatedForTaskSequence;

        // Properties
        /// <summary>
        /// Gets if this <see cref="PedTaskController"/> is valid or not.
        /// </summary>
        public bool IsValid
        {
            get
            {
                return handle != 0;
            }
        }

        /// <summary>
        /// The single guard every task method uses: a task can be issued for a real ped handle, or (with handle 0) while recording a task sequence.
        /// </summary>
        private bool CanIssueTask
        {
            get
            {
                return wasCreatedForTaskSequence || handle != 0;
            }
        }
        #endregion

        #region Constructor
        private PedTaskController(bool createdForTaskSequence, int pedHandle)
        {
            handle = pedHandle;
            wasCreatedForTaskSequence = createdForTaskSequence;
        }
        #endregion

        #region Functions
        /// <summary>
        /// Returns an invalid <see cref="PedTaskController"/> which cannot be used to perfom any tasks on a <see cref="IVPed"/>.
        /// </summary>
        /// <returns>An invalid <see cref="PedTaskController"/>.</returns>
        public static PedTaskController Empty()
        {
            return new PedTaskController(false, 0);
        }

        private static PedTaskController ForTaskSequence()
        {
            return new PedTaskController(true, 0);
        }

        /// <summary>
        /// Creates a new <see cref="PedTaskController"/> from an existing ped <paramref name="handle"/>.
        /// </summary>
        /// <param name="handle">The handle from an existing ped.</param>
        /// <returns>The newly created <see cref="PedTaskController"/> if successful. Otherwise, an invalid <see cref="PedTaskController"/> is returned if the <paramref name="handle"/> is 0.</returns>
        public static PedTaskController FromHandle(int handle)
        {
            if (handle <= 0)
                return Empty();

            return new PedTaskController(false, handle);
        }
        #endregion

        /// <summary>
        /// Sets if the <see cref="IVPed"/> should keep a task.
        /// </summary>
        public void SetAlwaysKeepTask(bool set)
        {
            if (!IsValid)
                return;

            SET_CHAR_KEEP_TASK(handle, set);
        }

        public void ClearAll()
        {
            if (!CanIssueTask)
                return;

            CLEAR_CHAR_TASKS(handle);
        }
        public void ClearAllImmediately()
        {
            if (!CanIssueTask)
                return;

            CLEAR_CHAR_TASKS_IMMEDIATELY(handle);
        }
        public void ClearSecondary()
        {
            if (!CanIssueTask)
                return;

            CLEAR_CHAR_SECONDARY_TASK(handle);
        }

        public void AchieveHeading(float heading)
        {
            if (!CanIssueTask)
                return;

            _TASK_ACHIEVE_HEADING(handle, heading);
        }
        public void AimAt(Vector3 target, uint duration)
        {
            if (!CanIssueTask)
                return;

            _TASK_AIM_GUN_AT_COORD(handle, target.X, target.Y, target.Z, duration);
        }
        public void AimAt(IVPed target, uint duration)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_AIM_GUN_AT_CHAR(handle, target.GetHandle(), duration);
        }
        public void CruiseWithVehicle(IVVehicle veh, float speedMph, bool obeyTrafficLaws)
        {
            if (!CanIssueTask || veh == null)
                return;

            _TASK_CAR_DRIVE_WANDER(handle, veh.GetHandle(), speedMph, (uint)(obeyTrafficLaws ? 1 : 2));
        }
        public void Die()
        {
            if (!CanIssueTask)
                return;

            _TASK_DIE(handle);
        }
        public void DrivePointRoute(IVVehicle veh, float speed, Vector3[] routePoints)
        {
            if (!CanIssueTask || veh == null)
                return;
            if (routePoints.Length == 0)
                return;

            _TASK_FLUSH_ROUTE();

            for (int i = 0; i < routePoints.Length; i++)
                _TASK_EXTEND_ROUTE(routePoints[i]);

            _TASK_DRIVE_POINT_ROUTE(handle, veh.GetHandle(), speed);
        }
        public void DriveTo(IVVehicle veh, IVPed targetPed, float speedMph, bool obeyTrafficLaws, bool allowToDriveRoadsWrongWay)
        {
            if (!CanIssueTask || veh == null || targetPed == null)
                return;

            if (!allowToDriveRoadsWrongWay)
                _TASK_CAR_MISSION_PED_TARGET_NOT_AGAINST_TRAFFIC(handle, veh.GetHandle(), targetPed.GetHandle(), 4, (int)speedMph, obeyTrafficLaws ? 1 : 2, 5, 10);
            else
                _TASK_CAR_MISSION_PED_TARGET(handle, veh.GetHandle(), targetPed.GetHandle(), 4, speedMph, (uint)(obeyTrafficLaws ? 1 : 2), 5, 10);
        }
        public void DriveTo(IVVehicle veh, IVVehicle targetVeh, float speedMph, bool obeyTrafficLaws, bool allowToDriveRoadsWrongWay)
        {
            if (!CanIssueTask || veh == null || targetVeh == null)
                return;

            if (!allowToDriveRoadsWrongWay)
                _TASK_CAR_MISSION_NOT_AGAINST_TRAFFIC(handle, veh.GetHandle(), (uint)targetVeh.GetHandle(), 1, speedMph, (uint)(obeyTrafficLaws ? 1 : 2), 10, 5);
            else
                _TASK_CAR_MISSION(handle, veh.GetHandle(), targetVeh.GetHandle(), 1, speedMph, obeyTrafficLaws ? 1 : 2, 10, 5);
        }
        public void DriveTo(IVVehicle veh, Vector3 target, float speedMph, bool obeyTrafficLaws, bool allowToDriveRoadsWrongWay)
        {
            if (!CanIssueTask || veh == null)
                return;

            if (!allowToDriveRoadsWrongWay)
                _TASK_CAR_MISSION_COORS_TARGET_NOT_AGAINST_TRAFFIC(handle, veh.GetHandle(), target.X, target.Y, target.Z, 4, speedMph, (uint)(obeyTrafficLaws ? 1 : 2), 5, 10);
            else
                _TASK_CAR_MISSION_COORS_TARGET(handle, veh.GetHandle(), target.X, target.Y, target.Z, 4, speedMph, (uint)(obeyTrafficLaws ? 1 : 2), 5, 10);
        }
        public void EnterVehicle()
        {
            if (!CanIssueTask)
                return;

            _TASK_ENTER_CAR_AS_PASSENGER(handle, 0, 0, 2);
        }
        public void EnterVehicle(IVVehicle veh, uint seat)
        {
            if (!CanIssueTask || veh == null)
                return;

            if (seat == 0)
                _TASK_ENTER_CAR_AS_DRIVER(handle, veh.GetHandle(), 0);
            else
                _TASK_ENTER_CAR_AS_PASSENGER(handle, veh.GetHandle(), 0, seat);
        }
        public void FightAgainst(IVPed target, uint duration)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_COMBAT_TIMED(handle, target.GetHandle(), duration);
        }
        public void FightAgainst(IVPed target)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_COMBAT(handle, target.GetHandle());
        }
        public void FightAgainstHatedTargets(float radius, uint duration)
        {
            if (!CanIssueTask)
                return;

            _TASK_COMBAT_HATED_TARGETS_AROUND_CHAR_TIMED(handle, radius, duration);
        }
        public void FightAgainstHatedTargets(float radius)
        {
            if (!CanIssueTask)
                return;

            _TASK_COMBAT_HATED_TARGETS_AROUND_CHAR(handle, radius);
        }
        public void FleeFromChar(IVPed target, bool onPavements, uint duration)
        {
            if (!CanIssueTask || target == null)
                return;

            if (onPavements)
                _TASK_SMART_FLEE_CHAR_PREFERRING_PAVEMENTS(handle, target.GetHandle(), 100f, duration);
            else
                _TASK_SMART_FLEE_CHAR(handle, target.GetHandle(), 100f, duration);
        }
        public void FleeFromChar(IVPed target, bool onPavements)
        {
            if (!CanIssueTask || target == null)
                return;

            FleeFromChar(target, onPavements, MAX_DURATION);
        }
        public void FleeFromChar(IVPed target)
        {
            if (!CanIssueTask || target == null)
                return;

            FleeFromChar(target, false, MAX_DURATION);
        }
        public void GoTo(IVPed target, float offsetRight, float offsetFront, int duration)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_GOTO_CHAR_OFFSET(handle, target.GetHandle(), duration, offsetRight, offsetFront);
        }
        public void GoTo(IVPed target, float offsetRight, float offsetFront)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_GOTO_CHAR_OFFSET(handle, target.GetHandle(), MAX_DURATION, offsetRight, offsetFront);
        }
        public void GoTo(IVPed target)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_GOTO_CHAR_OFFSET(handle, target.GetHandle(), MAX_DURATION, 0f, 0f);
        }
        public void GoTo(Vector3 pos, bool ignorePaths)
        {
            if (!CanIssueTask)
                return;

            if (ignorePaths)
                _TASK_GO_STRAIGHT_TO_COORD(handle, pos.X, pos.Y, pos.Z, 2, 45000);
            else
                _TASK_FOLLOW_NAV_MESH_TO_COORD(handle, pos.X, pos.Y, pos.Z, 2, 0, 1f);
        }
        public void GoTo(Vector3 pos)
        {
            if (!CanIssueTask)
                return;
            
            GoTo(pos, false);
        }
        public void GuardCurrentPosition()
        {
            if (!CanIssueTask)
                return;

            _TASK_GUARD_CURRENT_POSITION(handle, 15f, 10f, 1);
        }
        public void HandsUp(uint duration)
        {
            if (!CanIssueTask)
                return;

            _TASK_HANDS_UP(handle, duration);
        }
        public void Jump(bool maybeOnSpot)
        {
            if (!CanIssueTask)
                return;

            _TASK_JUMP(handle, maybeOnSpot);
        }
        public void LandHelicopter(IVVehicle veh, Vector3 pos)
        {
            if (!CanIssueTask || veh == null)
                return;

            _TASK_HELI_MISSION(handle, veh.GetHandle(), 0, 0, pos.X, pos.Y, pos.Z, 5, 0f, 0, -1f, 0, 0);
        }
        public void LeaveVehicle(IVVehicle veh, bool closeDoor)
        {
            if (!CanIssueTask || veh == null)
                return;

            if (closeDoor)
                _TASK_LEAVE_CAR(handle, veh.GetHandle());
            else
                _TASK_LEAVE_CAR_DONT_CLOSE_DOOR(handle, veh.GetHandle());
        }
        public void LeaveVehicle()
        {
            if (!CanIssueTask)
                return;
            
            _TASK_LEAVE_ANY_CAR(handle);
        }
        public void LeaveVehicleImmediately(IVVehicle veh)
        {
            if (!CanIssueTask || veh == null)
                return;

            _TASK_LEAVE_CAR_IMMEDIATELY(handle, veh.GetHandle());
        }
        public void LeaveVehicleInDirection(IVVehicle veh, bool direction)
        {
            if (!CanIssueTask || veh == null)
                return;

            _TASK_LEAVE_CAR_IN_DIRECTION(handle, veh.GetHandle(), direction);
        }
        public void LookAt(Vector3 target, uint duration)
        {
            if (!CanIssueTask)
                return;

            _TASK_LOOK_AT_COORD(handle, target.X, target.Y, target.Z, duration, 0);
        }
        public void LookAt(IVObject target, uint duration)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_LOOK_AT_OBJECT(handle, target.GetHandle(), duration, 0);
        }
        public void LookAt(IVVehicle target, uint duration)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_LOOK_AT_VEHICLE(handle, target.GetHandle(), duration, 0);
        }
        public void LookAt(IVPed target, uint duration)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_LOOK_AT_CHAR(handle, target.GetHandle(), duration, 0);
        }
        public void OpenDriverDoor(IVVehicle target)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_OPEN_DRIVER_DOOR(handle, target.GetHandle(), 0);
        }
        public void OpenPassengerDoor(IVVehicle target, uint seatIndex)
        {
            if (!CanIssueTask || target == null)
                return;
            
            _TASK_OPEN_PASSENGER_DOOR(handle, target.GetHandle(), seatIndex, 0);
        }
        public void PlayAnimation(string animSet, string animName, float speed, int unknown, AnimationFlags flags)
        {
            if (!CanIssueTask)
                return;

            _TASK_PLAY_ANIM_WITH_FLAGS(handle, animName, animSet, speed, unknown, (int)flags);
        }
        public void PlayAnimation(string animSet, string animName, float speed, AnimationFlags flags)
        {
            PlayAnimation(animSet, animName, speed, -1, flags);
        }
        public void PlayAnimation(string animSet, string animName, float speed)
        {
            PlayAnimation(animSet, animName, speed, -1, AnimationFlags.None);
        }

        public void PlayAnimationSecondaryUpperBody(string animSet, string animName, float speed, int unknown1, int unknown2, int unknown3, int unknown4, int unknown5)
        {
            if (!CanIssueTask)
                return;

            _TASK_PLAY_ANIM_SECONDARY_UPPER_BODY(handle, animName, animSet, speed, unknown1, unknown2, unknown3, unknown4, unknown5);
        }
        public void PlayAnimationSecondaryUpperBody(string animSet, string animName, float speed)
        {
            PlayAnimationSecondaryUpperBody(animSet, animName, speed, 0, 0, 0, 0, -1);
        }

        public void PutAwayMobilePhone()
        {
            if (!CanIssueTask)
                return;

            _TASK_USE_MOBILE_PHONE(handle, false);
        }
        public void RunTo(Vector3 pos, bool ignorePaths)
        {
            if (!CanIssueTask)
                return;

            if (ignorePaths)
                _TASK_GO_STRAIGHT_TO_COORD(handle, pos.X, pos.Y, pos.Z, 4, 45000);
            else
                _TASK_FOLLOW_NAV_MESH_TO_COORD(handle, pos.X, pos.Y, pos.Z, 4, 0, 1f);
        }
        public void RunTo(Vector3 pos)
        {
            if (!CanIssueTask)
                return;

            RunTo(pos, false);
        }
        public void ShootAt(IVPed target, int duration, ShootMode mode)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_SHOOT_AT_CHAR(handle, target.GetHandle(), duration, (int)mode);
        }
        public void ShootAt(IVPed target, ShootMode mode)
        {
            ShootAt(target, -1, mode);
        }
        public void Shimmy()
        {
            if (!CanIssueTask)
                return;

            _TASK_SHIMMY(handle, 1);
        }
        public bool ShimmyInDirection(bool direction)
        {
            if (!CanIssueTask)
                return false;

            return _TASK_SHIMMY_IN_DIRECTION(handle, direction ? 1 : 0);
        }
        public bool ShimmyLetGo()
        {
            if (!CanIssueTask)
                return false;
            
            return _TASK_SHIMMY_LET_GO(handle);
        }
        public bool ShimmyClimbUp()
        {
            if (!CanIssueTask)
                return false;
            
            return _TASK_SHIMMY_CLIMB_UP(handle);
        }
        public void StandStill(int duration)
        {
            if (!CanIssueTask)
                return;
            if (duration < 0)
                duration = MAX_DURATION;

            _TASK_STAND_STILL(handle, duration);
        }
        public void SwapWeapon(eWeaponType weapon)
        {
            if (!CanIssueTask)
                return;

            _TASK_SWAP_WEAPON(handle, (int)weapon);
        }
        /// <summary>
        /// Example scenario: Vehicle_LookingInBoot
        /// <para>Check out <b>Scenarios.dat</b> file inside the <b>common -> data</b> folder for more scenarios.</para>
        /// </summary>
        /// <param name="scenarioName">The name of the scenario to start.</param>
        /// <param name="pos">The position of the scenario to start?</param>
        public void StartScenario(string scenarioName, Vector3 pos)
        {
            if (!CanIssueTask)
                return;

            _TASK_START_SCENARIO_AT_POSITION(handle, scenarioName, pos, 0);
        }
        public void TurnTo(Vector3 pos)
        {
            if (!CanIssueTask)
                return;

            _TASK_TURN_CHAR_TO_FACE_COORD(handle, pos.X, pos.Y, pos.Z);
        }
        public void TurnTo(IVPed target)
        {
            if (!CanIssueTask || target == null)
                return;

            _TASK_TURN_CHAR_TO_FACE_CHAR(handle, target.GetHandle());
        }
        public void ToggleDuck(bool toggle)
        {
            if (!CanIssueTask)
                return;

            _TASK_TOGGLE_DUCK(handle, toggle ? 1 : 0);
        }
        public void UseMobilePhone()
        {
            if (!CanIssueTask)
                return;

            _TASK_USE_MOBILE_PHONE(handle, true);
        }
        public void UseMobilePhone(uint duration)
        {
            if (!CanIssueTask)
                return;

            _TASK_USE_MOBILE_PHONE_TIMED(handle, duration);
        }
        public void Wait(int duration)
        {
            if (!CanIssueTask)
                return;

            _TASK_PAUSE(handle, duration);
        }
        public void WanderAround()
        {
            if (!CanIssueTask)
                return;

            _TASK_WANDER_STANDARD(handle);
        }
        public void WarpIntoVehicle(IVVehicle veh, uint seat)
        {
            if (!CanIssueTask || veh == null)
                return;

            if (seat == 0)
                _TASK_WARP_CHAR_INTO_CAR_AS_DRIVER(handle, veh.GetHandle());
            else
                _TASK_WARP_CHAR_INTO_CAR_AS_PASSENGER(handle, veh.GetHandle(), seat);
        }

        public void PerformSequence(NativeTaskSequence sequence)
        {
            // A sequence must run on a real ped, never on the recording controller's handle 0
            if (!IsValid || sequence == null)
                return;

            sequence.Perform(handle);
        }

    }
}
