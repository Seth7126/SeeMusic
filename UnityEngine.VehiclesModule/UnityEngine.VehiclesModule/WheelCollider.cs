using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	public class WheelCollider : Collider
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002066 File Offset: 0x00000266
		public Vector3 center
		{
			get
			{
				Vector3 vector;
				this.get_center_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_center_Injected(ref value);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002070 File Offset: 0x00000270
		// (set) Token: 0x06000005 RID: 5 RVA: 0x00002280 File Offset: 0x00000480
		public float radius
		{
			get
			{
				return WheelCollider.get_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WheelCollider.set_radiusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002296 File Offset: 0x00000496
		// (set) Token: 0x06000007 RID: 7 RVA: 0x000022A8 File Offset: 0x000004A8
		public float suspensionDistance
		{
			get
			{
				return WheelCollider.get_suspensionDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WheelCollider.set_suspensionDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000022C0 File Offset: 0x000004C0
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000022D6 File Offset: 0x000004D6
		public JointSpring suspensionSpring
		{
			get
			{
				JointSpring jointSpring;
				this.get_suspensionSpring_Injected(out jointSpring);
				return jointSpring;
			}
			set
			{
				this.set_suspensionSpring_Injected(ref value);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000022E0 File Offset: 0x000004E0
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000022F2 File Offset: 0x000004F2
		public bool suspensionExpansionLimited
		{
			get
			{
				return WheelCollider.get_suspensionExpansionLimitedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WheelCollider.set_suspensionExpansionLimitedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002308 File Offset: 0x00000508
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000231A File Offset: 0x0000051A
		public float forceAppPointDistance
		{
			get
			{
				return WheelCollider.get_forceAppPointDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WheelCollider.set_forceAppPointDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002330 File Offset: 0x00000530
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002342 File Offset: 0x00000542
		public float mass
		{
			get
			{
				return WheelCollider.get_massDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WheelCollider.set_massDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002358 File Offset: 0x00000558
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000236A File Offset: 0x0000056A
		public float wheelDampingRate
		{
			get
			{
				return WheelCollider.get_wheelDampingRateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WheelCollider.set_wheelDampingRateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002380 File Offset: 0x00000580
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002396 File Offset: 0x00000596
		public WheelFrictionCurve forwardFriction
		{
			get
			{
				WheelFrictionCurve wheelFrictionCurve;
				this.get_forwardFriction_Injected(out wheelFrictionCurve);
				return wheelFrictionCurve;
			}
			set
			{
				this.set_forwardFriction_Injected(ref value);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000023A0 File Offset: 0x000005A0
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000023B6 File Offset: 0x000005B6
		public WheelFrictionCurve sidewaysFriction
		{
			get
			{
				WheelFrictionCurve wheelFrictionCurve;
				this.get_sidewaysFriction_Injected(out wheelFrictionCurve);
				return wheelFrictionCurve;
			}
			set
			{
				this.set_sidewaysFriction_Injected(ref value);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000023C0 File Offset: 0x000005C0
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000023D2 File Offset: 0x000005D2
		public float motorTorque
		{
			get
			{
				return WheelCollider.get_motorTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WheelCollider.set_motorTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000023E8 File Offset: 0x000005E8
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000023FA File Offset: 0x000005FA
		public float brakeTorque
		{
			get
			{
				return WheelCollider.get_brakeTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WheelCollider.set_brakeTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002410 File Offset: 0x00000610
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002422 File Offset: 0x00000622
		public float steerAngle
		{
			get
			{
				return WheelCollider.get_steerAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WheelCollider.set_steerAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002438 File Offset: 0x00000638
		public bool isGrounded
		{
			get
			{
				return WheelCollider.get_isGroundedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000244A File Offset: 0x0000064A
		public float rpm
		{
			get
			{
				return WheelCollider.get_rpmDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000245C File Offset: 0x0000065C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000246E File Offset: 0x0000066E
		public float sprungMass
		{
			get
			{
				return WheelCollider.get_sprungMassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WheelCollider.set_sprungMassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002484 File Offset: 0x00000684
		public void ResetSprungMasses()
		{
			WheelCollider.ResetSprungMassesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002496 File Offset: 0x00000696
		public void ConfigureVehicleSubsteps(float speedThreshold, int stepsBelowThreshold, int stepsAboveThreshold)
		{
			WheelCollider.ConfigureVehicleSubstepsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), speedThreshold, stepsBelowThreshold, stepsAboveThreshold);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000024B4 File Offset: 0x000006B4
		public void GetWorldPose(out Vector3 pos, out Quaternion quat)
		{
			WheelCollider.GetWorldPoseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out pos, out quat);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000024CE File Offset: 0x000006CE
		public void get_center_Injected(out Vector3 ret)
		{
			WheelCollider.get_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000024E4 File Offset: 0x000006E4
		public void set_center_Injected(ref Vector3 value)
		{
			WheelCollider.set_center_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000024FA File Offset: 0x000006FA
		public void get_suspensionSpring_Injected(out JointSpring ret)
		{
			WheelCollider.get_suspensionSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002510 File Offset: 0x00000710
		public void set_suspensionSpring_Injected(ref JointSpring value)
		{
			WheelCollider.set_suspensionSpring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002526 File Offset: 0x00000726
		public void get_forwardFriction_Injected(out WheelFrictionCurve ret)
		{
			WheelCollider.get_forwardFriction_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0000253C File Offset: 0x0000073C
		public void set_forwardFriction_Injected(ref WheelFrictionCurve value)
		{
			WheelCollider.set_forwardFriction_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002552 File Offset: 0x00000752
		public void get_sidewaysFriction_Injected(out WheelFrictionCurve ret)
		{
			WheelCollider.get_sidewaysFriction_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002568 File Offset: 0x00000768
		public void set_sidewaysFriction_Injected(ref WheelFrictionCurve value)
		{
			WheelCollider.set_sidewaysFriction_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000001 RID: 1
		private static readonly WheelCollider.get_radiusDelegate get_radiusDelegateField = IL2CPP.ResolveICall<WheelCollider.get_radiusDelegate>("UnityEngine.WheelCollider::get_radius");

		// Token: 0x04000002 RID: 2
		private static readonly WheelCollider.set_radiusDelegate set_radiusDelegateField = IL2CPP.ResolveICall<WheelCollider.set_radiusDelegate>("UnityEngine.WheelCollider::set_radius");

		// Token: 0x04000003 RID: 3
		private static readonly WheelCollider.get_suspensionDistanceDelegate get_suspensionDistanceDelegateField = IL2CPP.ResolveICall<WheelCollider.get_suspensionDistanceDelegate>("UnityEngine.WheelCollider::get_suspensionDistance");

		// Token: 0x04000004 RID: 4
		private static readonly WheelCollider.set_suspensionDistanceDelegate set_suspensionDistanceDelegateField = IL2CPP.ResolveICall<WheelCollider.set_suspensionDistanceDelegate>("UnityEngine.WheelCollider::set_suspensionDistance");

		// Token: 0x04000005 RID: 5
		private static readonly WheelCollider.get_suspensionExpansionLimitedDelegate get_suspensionExpansionLimitedDelegateField = IL2CPP.ResolveICall<WheelCollider.get_suspensionExpansionLimitedDelegate>("UnityEngine.WheelCollider::get_suspensionExpansionLimited");

		// Token: 0x04000006 RID: 6
		private static readonly WheelCollider.set_suspensionExpansionLimitedDelegate set_suspensionExpansionLimitedDelegateField = IL2CPP.ResolveICall<WheelCollider.set_suspensionExpansionLimitedDelegate>("UnityEngine.WheelCollider::set_suspensionExpansionLimited");

		// Token: 0x04000007 RID: 7
		private static readonly WheelCollider.get_forceAppPointDistanceDelegate get_forceAppPointDistanceDelegateField = IL2CPP.ResolveICall<WheelCollider.get_forceAppPointDistanceDelegate>("UnityEngine.WheelCollider::get_forceAppPointDistance");

		// Token: 0x04000008 RID: 8
		private static readonly WheelCollider.set_forceAppPointDistanceDelegate set_forceAppPointDistanceDelegateField = IL2CPP.ResolveICall<WheelCollider.set_forceAppPointDistanceDelegate>("UnityEngine.WheelCollider::set_forceAppPointDistance");

		// Token: 0x04000009 RID: 9
		private static readonly WheelCollider.get_massDelegate get_massDelegateField = IL2CPP.ResolveICall<WheelCollider.get_massDelegate>("UnityEngine.WheelCollider::get_mass");

		// Token: 0x0400000A RID: 10
		private static readonly WheelCollider.set_massDelegate set_massDelegateField = IL2CPP.ResolveICall<WheelCollider.set_massDelegate>("UnityEngine.WheelCollider::set_mass");

		// Token: 0x0400000B RID: 11
		private static readonly WheelCollider.get_wheelDampingRateDelegate get_wheelDampingRateDelegateField = IL2CPP.ResolveICall<WheelCollider.get_wheelDampingRateDelegate>("UnityEngine.WheelCollider::get_wheelDampingRate");

		// Token: 0x0400000C RID: 12
		private static readonly WheelCollider.set_wheelDampingRateDelegate set_wheelDampingRateDelegateField = IL2CPP.ResolveICall<WheelCollider.set_wheelDampingRateDelegate>("UnityEngine.WheelCollider::set_wheelDampingRate");

		// Token: 0x0400000D RID: 13
		private static readonly WheelCollider.get_motorTorqueDelegate get_motorTorqueDelegateField = IL2CPP.ResolveICall<WheelCollider.get_motorTorqueDelegate>("UnityEngine.WheelCollider::get_motorTorque");

		// Token: 0x0400000E RID: 14
		private static readonly WheelCollider.set_motorTorqueDelegate set_motorTorqueDelegateField = IL2CPP.ResolveICall<WheelCollider.set_motorTorqueDelegate>("UnityEngine.WheelCollider::set_motorTorque");

		// Token: 0x0400000F RID: 15
		private static readonly WheelCollider.get_brakeTorqueDelegate get_brakeTorqueDelegateField = IL2CPP.ResolveICall<WheelCollider.get_brakeTorqueDelegate>("UnityEngine.WheelCollider::get_brakeTorque");

		// Token: 0x04000010 RID: 16
		private static readonly WheelCollider.set_brakeTorqueDelegate set_brakeTorqueDelegateField = IL2CPP.ResolveICall<WheelCollider.set_brakeTorqueDelegate>("UnityEngine.WheelCollider::set_brakeTorque");

		// Token: 0x04000011 RID: 17
		private static readonly WheelCollider.get_steerAngleDelegate get_steerAngleDelegateField = IL2CPP.ResolveICall<WheelCollider.get_steerAngleDelegate>("UnityEngine.WheelCollider::get_steerAngle");

		// Token: 0x04000012 RID: 18
		private static readonly WheelCollider.set_steerAngleDelegate set_steerAngleDelegateField = IL2CPP.ResolveICall<WheelCollider.set_steerAngleDelegate>("UnityEngine.WheelCollider::set_steerAngle");

		// Token: 0x04000013 RID: 19
		private static readonly WheelCollider.get_isGroundedDelegate get_isGroundedDelegateField = IL2CPP.ResolveICall<WheelCollider.get_isGroundedDelegate>("UnityEngine.WheelCollider::get_isGrounded");

		// Token: 0x04000014 RID: 20
		private static readonly WheelCollider.get_rpmDelegate get_rpmDelegateField = IL2CPP.ResolveICall<WheelCollider.get_rpmDelegate>("UnityEngine.WheelCollider::get_rpm");

		// Token: 0x04000015 RID: 21
		private static readonly WheelCollider.get_sprungMassDelegate get_sprungMassDelegateField = IL2CPP.ResolveICall<WheelCollider.get_sprungMassDelegate>("UnityEngine.WheelCollider::get_sprungMass");

		// Token: 0x04000016 RID: 22
		private static readonly WheelCollider.set_sprungMassDelegate set_sprungMassDelegateField = IL2CPP.ResolveICall<WheelCollider.set_sprungMassDelegate>("UnityEngine.WheelCollider::set_sprungMass");

		// Token: 0x04000017 RID: 23
		private static readonly WheelCollider.ResetSprungMassesDelegate ResetSprungMassesDelegateField = IL2CPP.ResolveICall<WheelCollider.ResetSprungMassesDelegate>("UnityEngine.WheelCollider::ResetSprungMasses");

		// Token: 0x04000018 RID: 24
		private static readonly WheelCollider.ConfigureVehicleSubstepsDelegate ConfigureVehicleSubstepsDelegateField = IL2CPP.ResolveICall<WheelCollider.ConfigureVehicleSubstepsDelegate>("UnityEngine.WheelCollider::ConfigureVehicleSubsteps");

		// Token: 0x04000019 RID: 25
		private static readonly WheelCollider.GetWorldPoseDelegate GetWorldPoseDelegateField = IL2CPP.ResolveICall<WheelCollider.GetWorldPoseDelegate>("UnityEngine.WheelCollider::GetWorldPose");

		// Token: 0x0400001A RID: 26
		private static readonly WheelCollider.get_center_InjectedDelegate get_center_InjectedDelegateField = IL2CPP.ResolveICall<WheelCollider.get_center_InjectedDelegate>("UnityEngine.WheelCollider::get_center_Injected");

		// Token: 0x0400001B RID: 27
		private static readonly WheelCollider.set_center_InjectedDelegate set_center_InjectedDelegateField = IL2CPP.ResolveICall<WheelCollider.set_center_InjectedDelegate>("UnityEngine.WheelCollider::set_center_Injected");

		// Token: 0x0400001C RID: 28
		private static readonly WheelCollider.get_suspensionSpring_InjectedDelegate get_suspensionSpring_InjectedDelegateField = IL2CPP.ResolveICall<WheelCollider.get_suspensionSpring_InjectedDelegate>("UnityEngine.WheelCollider::get_suspensionSpring_Injected");

		// Token: 0x0400001D RID: 29
		private static readonly WheelCollider.set_suspensionSpring_InjectedDelegate set_suspensionSpring_InjectedDelegateField = IL2CPP.ResolveICall<WheelCollider.set_suspensionSpring_InjectedDelegate>("UnityEngine.WheelCollider::set_suspensionSpring_Injected");

		// Token: 0x0400001E RID: 30
		private static readonly WheelCollider.get_forwardFriction_InjectedDelegate get_forwardFriction_InjectedDelegateField = IL2CPP.ResolveICall<WheelCollider.get_forwardFriction_InjectedDelegate>("UnityEngine.WheelCollider::get_forwardFriction_Injected");

		// Token: 0x0400001F RID: 31
		private static readonly WheelCollider.set_forwardFriction_InjectedDelegate set_forwardFriction_InjectedDelegateField = IL2CPP.ResolveICall<WheelCollider.set_forwardFriction_InjectedDelegate>("UnityEngine.WheelCollider::set_forwardFriction_Injected");

		// Token: 0x04000020 RID: 32
		private static readonly WheelCollider.get_sidewaysFriction_InjectedDelegate get_sidewaysFriction_InjectedDelegateField = IL2CPP.ResolveICall<WheelCollider.get_sidewaysFriction_InjectedDelegate>("UnityEngine.WheelCollider::get_sidewaysFriction_Injected");

		// Token: 0x04000021 RID: 33
		private static readonly WheelCollider.set_sidewaysFriction_InjectedDelegate set_sidewaysFriction_InjectedDelegateField = IL2CPP.ResolveICall<WheelCollider.set_sidewaysFriction_InjectedDelegate>("UnityEngine.WheelCollider::set_sidewaysFriction_Injected");

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x0600002C RID: 44
		private delegate float get_radiusDelegate(IntPtr @this);

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x0600002E RID: 46
		private delegate void set_radiusDelegate(IntPtr @this, float value);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x06000030 RID: 48
		private delegate float get_suspensionDistanceDelegate(IntPtr @this);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000032 RID: 50
		private delegate void set_suspensionDistanceDelegate(IntPtr @this, float value);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000034 RID: 52
		private delegate bool get_suspensionExpansionLimitedDelegate(IntPtr @this);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000036 RID: 54
		private delegate void set_suspensionExpansionLimitedDelegate(IntPtr @this, bool value);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000038 RID: 56
		private delegate float get_forceAppPointDistanceDelegate(IntPtr @this);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x0600003A RID: 58
		private delegate void set_forceAppPointDistanceDelegate(IntPtr @this, float value);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x0600003C RID: 60
		private delegate float get_massDelegate(IntPtr @this);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x0600003E RID: 62
		private delegate void set_massDelegate(IntPtr @this, float value);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000040 RID: 64
		private delegate float get_wheelDampingRateDelegate(IntPtr @this);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000042 RID: 66
		private delegate void set_wheelDampingRateDelegate(IntPtr @this, float value);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x06000044 RID: 68
		private delegate float get_motorTorqueDelegate(IntPtr @this);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x06000046 RID: 70
		private delegate void set_motorTorqueDelegate(IntPtr @this, float value);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000048 RID: 72
		private delegate float get_brakeTorqueDelegate(IntPtr @this);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x0600004A RID: 74
		private delegate void set_brakeTorqueDelegate(IntPtr @this, float value);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x0600004C RID: 76
		private delegate float get_steerAngleDelegate(IntPtr @this);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x0600004E RID: 78
		private delegate void set_steerAngleDelegate(IntPtr @this, float value);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x06000050 RID: 80
		private delegate bool get_isGroundedDelegate(IntPtr @this);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000052 RID: 82
		private delegate float get_rpmDelegate(IntPtr @this);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000054 RID: 84
		private delegate float get_sprungMassDelegate(IntPtr @this);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000056 RID: 86
		private delegate void set_sprungMassDelegate(IntPtr @this, float value);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x06000058 RID: 88
		private delegate void ResetSprungMassesDelegate(IntPtr @this);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x0600005A RID: 90
		private delegate void ConfigureVehicleSubstepsDelegate(IntPtr @this, float speedThreshold, int stepsBelowThreshold, int stepsAboveThreshold);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x0600005C RID: 92
		private delegate void GetWorldPoseDelegate(IntPtr @this, [Out] IntPtr pos, [Out] IntPtr quat);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x0600005E RID: 94
		private delegate void get_center_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000060 RID: 96
		private delegate void set_center_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x06000062 RID: 98
		private delegate void get_suspensionSpring_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x06000064 RID: 100
		private delegate void set_suspensionSpring_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x06000066 RID: 102
		private delegate void get_forwardFriction_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x06000068 RID: 104
		private delegate void set_forwardFriction_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x0600006A RID: 106
		private delegate void get_sidewaysFriction_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x0600006C RID: 108
		private delegate void set_sidewaysFriction_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
