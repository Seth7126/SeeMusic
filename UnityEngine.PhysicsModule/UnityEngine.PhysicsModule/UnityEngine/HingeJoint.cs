using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x0200018D RID: 397
	public class HingeJoint : Joint
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x0000C080 File Offset: 0x0000A280
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x0000C096 File Offset: 0x0000A296
		public JointMotor motor
		{
			get
			{
				JointMotor jointMotor;
				this.get_motor_Injected(out jointMotor);
				return jointMotor;
			}
			set
			{
				this.set_motor_Injected(ref value);
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0000C0A0 File Offset: 0x0000A2A0
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x0000C0B6 File Offset: 0x0000A2B6
		public JointLimits limits
		{
			get
			{
				JointLimits jointLimits;
				this.get_limits_Injected(out jointLimits);
				return jointLimits;
			}
			set
			{
				this.set_limits_Injected(ref value);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x0000C0C0 File Offset: 0x0000A2C0
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x0000C0D6 File Offset: 0x0000A2D6
		public JointSpring spring
		{
			get
			{
				JointSpring jointSpring;
				this.get_spring_Injected(out jointSpring);
				return jointSpring;
			}
			set
			{
				this.set_spring_Injected(ref value);
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0000C0E0 File Offset: 0x0000A2E0
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x0000C1D3 File Offset: 0x0000A3D3
		public bool useMotor
		{
			get
			{
				return HingeJoint.get_useMotorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				HingeJoint.set_useMotorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0000C1E9 File Offset: 0x0000A3E9
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x0000C1FB File Offset: 0x0000A3FB
		public bool useLimits
		{
			get
			{
				return HingeJoint.get_useLimitsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				HingeJoint.set_useLimitsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0000C211 File Offset: 0x0000A411
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x0000C223 File Offset: 0x0000A423
		public bool useSpring
		{
			get
			{
				return HingeJoint.get_useSpringDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				HingeJoint.set_useSpringDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0000C239 File Offset: 0x0000A439
		public float velocity
		{
			get
			{
				return HingeJoint.get_velocityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0000C24B File Offset: 0x0000A44B
		public float angle
		{
			get
			{
				return HingeJoint.get_angleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0000C25D File Offset: 0x0000A45D
		public void get_motor_Injected(out JointMotor ret)
		{
			HingeJoint.get_motor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0000C273 File Offset: 0x0000A473
		public void set_motor_Injected(ref JointMotor value)
		{
			HingeJoint.set_motor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0000C289 File Offset: 0x0000A489
		public void get_limits_Injected(out JointLimits ret)
		{
			HingeJoint.get_limits_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0000C29F File Offset: 0x0000A49F
		public void set_limits_Injected(ref JointLimits value)
		{
			HingeJoint.set_limits_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0000C2B5 File Offset: 0x0000A4B5
		public void get_spring_Injected(out JointSpring ret)
		{
			HingeJoint.get_spring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0000C2CB File Offset: 0x0000A4CB
		public void set_spring_Injected(ref JointSpring value)
		{
			HingeJoint.set_spring_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000267 RID: 615
		private static readonly HingeJoint.get_useMotorDelegate get_useMotorDelegateField = IL2CPP.ResolveICall<HingeJoint.get_useMotorDelegate>("UnityEngine.HingeJoint::get_useMotor");

		// Token: 0x04000268 RID: 616
		private static readonly HingeJoint.set_useMotorDelegate set_useMotorDelegateField = IL2CPP.ResolveICall<HingeJoint.set_useMotorDelegate>("UnityEngine.HingeJoint::set_useMotor");

		// Token: 0x04000269 RID: 617
		private static readonly HingeJoint.get_useLimitsDelegate get_useLimitsDelegateField = IL2CPP.ResolveICall<HingeJoint.get_useLimitsDelegate>("UnityEngine.HingeJoint::get_useLimits");

		// Token: 0x0400026A RID: 618
		private static readonly HingeJoint.set_useLimitsDelegate set_useLimitsDelegateField = IL2CPP.ResolveICall<HingeJoint.set_useLimitsDelegate>("UnityEngine.HingeJoint::set_useLimits");

		// Token: 0x0400026B RID: 619
		private static readonly HingeJoint.get_useSpringDelegate get_useSpringDelegateField = IL2CPP.ResolveICall<HingeJoint.get_useSpringDelegate>("UnityEngine.HingeJoint::get_useSpring");

		// Token: 0x0400026C RID: 620
		private static readonly HingeJoint.set_useSpringDelegate set_useSpringDelegateField = IL2CPP.ResolveICall<HingeJoint.set_useSpringDelegate>("UnityEngine.HingeJoint::set_useSpring");

		// Token: 0x0400026D RID: 621
		private static readonly HingeJoint.get_velocityDelegate get_velocityDelegateField = IL2CPP.ResolveICall<HingeJoint.get_velocityDelegate>("UnityEngine.HingeJoint::get_velocity");

		// Token: 0x0400026E RID: 622
		private static readonly HingeJoint.get_angleDelegate get_angleDelegateField = IL2CPP.ResolveICall<HingeJoint.get_angleDelegate>("UnityEngine.HingeJoint::get_angle");

		// Token: 0x0400026F RID: 623
		private static readonly HingeJoint.get_motor_InjectedDelegate get_motor_InjectedDelegateField = IL2CPP.ResolveICall<HingeJoint.get_motor_InjectedDelegate>("UnityEngine.HingeJoint::get_motor_Injected");

		// Token: 0x04000270 RID: 624
		private static readonly HingeJoint.set_motor_InjectedDelegate set_motor_InjectedDelegateField = IL2CPP.ResolveICall<HingeJoint.set_motor_InjectedDelegate>("UnityEngine.HingeJoint::set_motor_Injected");

		// Token: 0x04000271 RID: 625
		private static readonly HingeJoint.get_limits_InjectedDelegate get_limits_InjectedDelegateField = IL2CPP.ResolveICall<HingeJoint.get_limits_InjectedDelegate>("UnityEngine.HingeJoint::get_limits_Injected");

		// Token: 0x04000272 RID: 626
		private static readonly HingeJoint.set_limits_InjectedDelegate set_limits_InjectedDelegateField = IL2CPP.ResolveICall<HingeJoint.set_limits_InjectedDelegate>("UnityEngine.HingeJoint::set_limits_Injected");

		// Token: 0x04000273 RID: 627
		private static readonly HingeJoint.get_spring_InjectedDelegate get_spring_InjectedDelegateField = IL2CPP.ResolveICall<HingeJoint.get_spring_InjectedDelegate>("UnityEngine.HingeJoint::get_spring_Injected");

		// Token: 0x04000274 RID: 628
		private static readonly HingeJoint.set_spring_InjectedDelegate set_spring_InjectedDelegateField = IL2CPP.ResolveICall<HingeJoint.set_spring_InjectedDelegate>("UnityEngine.HingeJoint::set_spring_Injected");

		// Token: 0x0200018E RID: 398
		// (Invoke) Token: 0x060006D2 RID: 1746
		private delegate bool get_useMotorDelegate(IntPtr @this);

		// Token: 0x0200018F RID: 399
		// (Invoke) Token: 0x060006D4 RID: 1748
		private delegate void set_useMotorDelegate(IntPtr @this, bool value);

		// Token: 0x02000190 RID: 400
		// (Invoke) Token: 0x060006D6 RID: 1750
		private delegate bool get_useLimitsDelegate(IntPtr @this);

		// Token: 0x02000191 RID: 401
		// (Invoke) Token: 0x060006D8 RID: 1752
		private delegate void set_useLimitsDelegate(IntPtr @this, bool value);

		// Token: 0x02000192 RID: 402
		// (Invoke) Token: 0x060006DA RID: 1754
		private delegate bool get_useSpringDelegate(IntPtr @this);

		// Token: 0x02000193 RID: 403
		// (Invoke) Token: 0x060006DC RID: 1756
		private delegate void set_useSpringDelegate(IntPtr @this, bool value);

		// Token: 0x02000194 RID: 404
		// (Invoke) Token: 0x060006DE RID: 1758
		private delegate float get_velocityDelegate(IntPtr @this);

		// Token: 0x02000195 RID: 405
		// (Invoke) Token: 0x060006E0 RID: 1760
		private delegate float get_angleDelegate(IntPtr @this);

		// Token: 0x02000196 RID: 406
		// (Invoke) Token: 0x060006E2 RID: 1762
		private delegate void get_motor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000197 RID: 407
		// (Invoke) Token: 0x060006E4 RID: 1764
		private delegate void set_motor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000198 RID: 408
		// (Invoke) Token: 0x060006E6 RID: 1766
		private delegate void get_limits_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000199 RID: 409
		// (Invoke) Token: 0x060006E8 RID: 1768
		private delegate void set_limits_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200019A RID: 410
		// (Invoke) Token: 0x060006EA RID: 1770
		private delegate void get_spring_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200019B RID: 411
		// (Invoke) Token: 0x060006EC RID: 1772
		private delegate void set_spring_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
