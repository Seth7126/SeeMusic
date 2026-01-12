using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000172 RID: 370
	public sealed class HingeJoint2D : AnchoredJoint2D
	{
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0000CC7F File Offset: 0x0000AE7F
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x0000CD64 File Offset: 0x0000AF64
		public bool useMotor
		{
			get
			{
				return HingeJoint2D.get_useMotorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				HingeJoint2D.set_useMotorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x0000CD7A File Offset: 0x0000AF7A
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x0000CD8C File Offset: 0x0000AF8C
		public bool useLimits
		{
			get
			{
				return HingeJoint2D.get_useLimitsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				HingeJoint2D.set_useLimitsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0000CDA4 File Offset: 0x0000AFA4
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x0000CDBA File Offset: 0x0000AFBA
		public JointMotor2D motor
		{
			get
			{
				JointMotor2D jointMotor2D;
				this.get_motor_Injected(out jointMotor2D);
				return jointMotor2D;
			}
			set
			{
				this.set_motor_Injected(ref value);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x0000CDC4 File Offset: 0x0000AFC4
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x0000CDDA File Offset: 0x0000AFDA
		public JointAngleLimits2D limits
		{
			get
			{
				JointAngleLimits2D jointAngleLimits2D;
				this.get_limits_Injected(out jointAngleLimits2D);
				return jointAngleLimits2D;
			}
			set
			{
				this.set_limits_Injected(ref value);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0000CDE4 File Offset: 0x0000AFE4
		public JointLimitState2D limitState
		{
			get
			{
				return HingeJoint2D.get_limitStateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0000CDF6 File Offset: 0x0000AFF6
		public float referenceAngle
		{
			get
			{
				return HingeJoint2D.get_referenceAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0000CE08 File Offset: 0x0000B008
		public float jointAngle
		{
			get
			{
				return HingeJoint2D.get_jointAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0000CE1A File Offset: 0x0000B01A
		public float jointSpeed
		{
			get
			{
				return HingeJoint2D.get_jointSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0000CE2C File Offset: 0x0000B02C
		public float GetMotorTorque(float timeStep)
		{
			return HingeJoint2D.GetMotorTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), timeStep);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0000CE42 File Offset: 0x0000B042
		public void get_motor_Injected(out JointMotor2D ret)
		{
			HingeJoint2D.get_motor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0000CE58 File Offset: 0x0000B058
		public void set_motor_Injected(ref JointMotor2D value)
		{
			HingeJoint2D.set_motor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0000CE6E File Offset: 0x0000B06E
		public void get_limits_Injected(out JointAngleLimits2D ret)
		{
			HingeJoint2D.get_limits_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0000CE84 File Offset: 0x0000B084
		public void set_limits_Injected(ref JointAngleLimits2D value)
		{
			HingeJoint2D.set_limits_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0400022E RID: 558
		private static readonly HingeJoint2D.get_useMotorDelegate get_useMotorDelegateField = IL2CPP.ResolveICall<HingeJoint2D.get_useMotorDelegate>("UnityEngine.HingeJoint2D::get_useMotor");

		// Token: 0x0400022F RID: 559
		private static readonly HingeJoint2D.set_useMotorDelegate set_useMotorDelegateField = IL2CPP.ResolveICall<HingeJoint2D.set_useMotorDelegate>("UnityEngine.HingeJoint2D::set_useMotor");

		// Token: 0x04000230 RID: 560
		private static readonly HingeJoint2D.get_useLimitsDelegate get_useLimitsDelegateField = IL2CPP.ResolveICall<HingeJoint2D.get_useLimitsDelegate>("UnityEngine.HingeJoint2D::get_useLimits");

		// Token: 0x04000231 RID: 561
		private static readonly HingeJoint2D.set_useLimitsDelegate set_useLimitsDelegateField = IL2CPP.ResolveICall<HingeJoint2D.set_useLimitsDelegate>("UnityEngine.HingeJoint2D::set_useLimits");

		// Token: 0x04000232 RID: 562
		private static readonly HingeJoint2D.get_limitStateDelegate get_limitStateDelegateField = IL2CPP.ResolveICall<HingeJoint2D.get_limitStateDelegate>("UnityEngine.HingeJoint2D::get_limitState");

		// Token: 0x04000233 RID: 563
		private static readonly HingeJoint2D.get_referenceAngleDelegate get_referenceAngleDelegateField = IL2CPP.ResolveICall<HingeJoint2D.get_referenceAngleDelegate>("UnityEngine.HingeJoint2D::get_referenceAngle");

		// Token: 0x04000234 RID: 564
		private static readonly HingeJoint2D.get_jointAngleDelegate get_jointAngleDelegateField = IL2CPP.ResolveICall<HingeJoint2D.get_jointAngleDelegate>("UnityEngine.HingeJoint2D::get_jointAngle");

		// Token: 0x04000235 RID: 565
		private static readonly HingeJoint2D.get_jointSpeedDelegate get_jointSpeedDelegateField = IL2CPP.ResolveICall<HingeJoint2D.get_jointSpeedDelegate>("UnityEngine.HingeJoint2D::get_jointSpeed");

		// Token: 0x04000236 RID: 566
		private static readonly HingeJoint2D.GetMotorTorqueDelegate GetMotorTorqueDelegateField = IL2CPP.ResolveICall<HingeJoint2D.GetMotorTorqueDelegate>("UnityEngine.HingeJoint2D::GetMotorTorque");

		// Token: 0x04000237 RID: 567
		private static readonly HingeJoint2D.get_motor_InjectedDelegate get_motor_InjectedDelegateField = IL2CPP.ResolveICall<HingeJoint2D.get_motor_InjectedDelegate>("UnityEngine.HingeJoint2D::get_motor_Injected");

		// Token: 0x04000238 RID: 568
		private static readonly HingeJoint2D.set_motor_InjectedDelegate set_motor_InjectedDelegateField = IL2CPP.ResolveICall<HingeJoint2D.set_motor_InjectedDelegate>("UnityEngine.HingeJoint2D::set_motor_Injected");

		// Token: 0x04000239 RID: 569
		private static readonly HingeJoint2D.get_limits_InjectedDelegate get_limits_InjectedDelegateField = IL2CPP.ResolveICall<HingeJoint2D.get_limits_InjectedDelegate>("UnityEngine.HingeJoint2D::get_limits_Injected");

		// Token: 0x0400023A RID: 570
		private static readonly HingeJoint2D.set_limits_InjectedDelegate set_limits_InjectedDelegateField = IL2CPP.ResolveICall<HingeJoint2D.set_limits_InjectedDelegate>("UnityEngine.HingeJoint2D::set_limits_Injected");

		// Token: 0x02000173 RID: 371
		// (Invoke) Token: 0x060006A9 RID: 1705
		private delegate bool get_useMotorDelegate(IntPtr @this);

		// Token: 0x02000174 RID: 372
		// (Invoke) Token: 0x060006AB RID: 1707
		private delegate void set_useMotorDelegate(IntPtr @this, bool value);

		// Token: 0x02000175 RID: 373
		// (Invoke) Token: 0x060006AD RID: 1709
		private delegate bool get_useLimitsDelegate(IntPtr @this);

		// Token: 0x02000176 RID: 374
		// (Invoke) Token: 0x060006AF RID: 1711
		private delegate void set_useLimitsDelegate(IntPtr @this, bool value);

		// Token: 0x02000177 RID: 375
		// (Invoke) Token: 0x060006B1 RID: 1713
		private delegate JointLimitState2D get_limitStateDelegate(IntPtr @this);

		// Token: 0x02000178 RID: 376
		// (Invoke) Token: 0x060006B3 RID: 1715
		private delegate float get_referenceAngleDelegate(IntPtr @this);

		// Token: 0x02000179 RID: 377
		// (Invoke) Token: 0x060006B5 RID: 1717
		private delegate float get_jointAngleDelegate(IntPtr @this);

		// Token: 0x0200017A RID: 378
		// (Invoke) Token: 0x060006B7 RID: 1719
		private delegate float get_jointSpeedDelegate(IntPtr @this);

		// Token: 0x0200017B RID: 379
		// (Invoke) Token: 0x060006B9 RID: 1721
		private delegate float GetMotorTorqueDelegate(IntPtr @this, float timeStep);

		// Token: 0x0200017C RID: 380
		// (Invoke) Token: 0x060006BB RID: 1723
		private delegate void get_motor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200017D RID: 381
		// (Invoke) Token: 0x060006BD RID: 1725
		private delegate void set_motor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200017E RID: 382
		// (Invoke) Token: 0x060006BF RID: 1727
		private delegate void get_limits_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200017F RID: 383
		// (Invoke) Token: 0x060006C1 RID: 1729
		private delegate void set_limits_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
