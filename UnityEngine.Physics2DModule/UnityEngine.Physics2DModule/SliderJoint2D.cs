using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x0200018E RID: 398
	public sealed class SliderJoint2D : AnchoredJoint2D
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x0000D0AC File Offset: 0x0000B2AC
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x0000D1CC File Offset: 0x0000B3CC
		public bool autoConfigureAngle
		{
			get
			{
				return SliderJoint2D.get_autoConfigureAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SliderJoint2D.set_autoConfigureAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0000D1E2 File Offset: 0x0000B3E2
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
		public float angle
		{
			get
			{
				return SliderJoint2D.get_angleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SliderJoint2D.set_angleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0000D20A File Offset: 0x0000B40A
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x0000D21C File Offset: 0x0000B41C
		public bool useMotor
		{
			get
			{
				return SliderJoint2D.get_useMotorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SliderJoint2D.set_useMotorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0000D232 File Offset: 0x0000B432
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0000D244 File Offset: 0x0000B444
		public bool useLimits
		{
			get
			{
				return SliderJoint2D.get_useLimitsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SliderJoint2D.set_useLimitsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0000D25C File Offset: 0x0000B45C
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x0000D272 File Offset: 0x0000B472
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

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0000D27C File Offset: 0x0000B47C
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x0000D292 File Offset: 0x0000B492
		public JointTranslationLimits2D limits
		{
			get
			{
				JointTranslationLimits2D jointTranslationLimits2D;
				this.get_limits_Injected(out jointTranslationLimits2D);
				return jointTranslationLimits2D;
			}
			set
			{
				this.set_limits_Injected(ref value);
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0000D29C File Offset: 0x0000B49C
		public JointLimitState2D limitState
		{
			get
			{
				return SliderJoint2D.get_limitStateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x0000D2AE File Offset: 0x0000B4AE
		public float referenceAngle
		{
			get
			{
				return SliderJoint2D.get_referenceAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0000D2C0 File Offset: 0x0000B4C0
		public float jointTranslation
		{
			get
			{
				return SliderJoint2D.get_jointTranslationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x0000D2D2 File Offset: 0x0000B4D2
		public float jointSpeed
		{
			get
			{
				return SliderJoint2D.get_jointSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0000D2E4 File Offset: 0x0000B4E4
		public float GetMotorForce(float timeStep)
		{
			return SliderJoint2D.GetMotorForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), timeStep);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0000D2FA File Offset: 0x0000B4FA
		public void get_motor_Injected(out JointMotor2D ret)
		{
			SliderJoint2D.get_motor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0000D310 File Offset: 0x0000B510
		public void set_motor_Injected(ref JointMotor2D value)
		{
			SliderJoint2D.set_motor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0000D326 File Offset: 0x0000B526
		public void get_limits_Injected(out JointTranslationLimits2D ret)
		{
			SliderJoint2D.get_limits_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0000D33C File Offset: 0x0000B53C
		public void set_limits_Injected(ref JointTranslationLimits2D value)
		{
			SliderJoint2D.set_limits_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000248 RID: 584
		private static readonly SliderJoint2D.get_autoConfigureAngleDelegate get_autoConfigureAngleDelegateField = IL2CPP.ResolveICall<SliderJoint2D.get_autoConfigureAngleDelegate>("UnityEngine.SliderJoint2D::get_autoConfigureAngle");

		// Token: 0x04000249 RID: 585
		private static readonly SliderJoint2D.set_autoConfigureAngleDelegate set_autoConfigureAngleDelegateField = IL2CPP.ResolveICall<SliderJoint2D.set_autoConfigureAngleDelegate>("UnityEngine.SliderJoint2D::set_autoConfigureAngle");

		// Token: 0x0400024A RID: 586
		private static readonly SliderJoint2D.get_angleDelegate get_angleDelegateField = IL2CPP.ResolveICall<SliderJoint2D.get_angleDelegate>("UnityEngine.SliderJoint2D::get_angle");

		// Token: 0x0400024B RID: 587
		private static readonly SliderJoint2D.set_angleDelegate set_angleDelegateField = IL2CPP.ResolveICall<SliderJoint2D.set_angleDelegate>("UnityEngine.SliderJoint2D::set_angle");

		// Token: 0x0400024C RID: 588
		private static readonly SliderJoint2D.get_useMotorDelegate get_useMotorDelegateField = IL2CPP.ResolveICall<SliderJoint2D.get_useMotorDelegate>("UnityEngine.SliderJoint2D::get_useMotor");

		// Token: 0x0400024D RID: 589
		private static readonly SliderJoint2D.set_useMotorDelegate set_useMotorDelegateField = IL2CPP.ResolveICall<SliderJoint2D.set_useMotorDelegate>("UnityEngine.SliderJoint2D::set_useMotor");

		// Token: 0x0400024E RID: 590
		private static readonly SliderJoint2D.get_useLimitsDelegate get_useLimitsDelegateField = IL2CPP.ResolveICall<SliderJoint2D.get_useLimitsDelegate>("UnityEngine.SliderJoint2D::get_useLimits");

		// Token: 0x0400024F RID: 591
		private static readonly SliderJoint2D.set_useLimitsDelegate set_useLimitsDelegateField = IL2CPP.ResolveICall<SliderJoint2D.set_useLimitsDelegate>("UnityEngine.SliderJoint2D::set_useLimits");

		// Token: 0x04000250 RID: 592
		private static readonly SliderJoint2D.get_limitStateDelegate get_limitStateDelegateField = IL2CPP.ResolveICall<SliderJoint2D.get_limitStateDelegate>("UnityEngine.SliderJoint2D::get_limitState");

		// Token: 0x04000251 RID: 593
		private static readonly SliderJoint2D.get_referenceAngleDelegate get_referenceAngleDelegateField = IL2CPP.ResolveICall<SliderJoint2D.get_referenceAngleDelegate>("UnityEngine.SliderJoint2D::get_referenceAngle");

		// Token: 0x04000252 RID: 594
		private static readonly SliderJoint2D.get_jointTranslationDelegate get_jointTranslationDelegateField = IL2CPP.ResolveICall<SliderJoint2D.get_jointTranslationDelegate>("UnityEngine.SliderJoint2D::get_jointTranslation");

		// Token: 0x04000253 RID: 595
		private static readonly SliderJoint2D.get_jointSpeedDelegate get_jointSpeedDelegateField = IL2CPP.ResolveICall<SliderJoint2D.get_jointSpeedDelegate>("UnityEngine.SliderJoint2D::get_jointSpeed");

		// Token: 0x04000254 RID: 596
		private static readonly SliderJoint2D.GetMotorForceDelegate GetMotorForceDelegateField = IL2CPP.ResolveICall<SliderJoint2D.GetMotorForceDelegate>("UnityEngine.SliderJoint2D::GetMotorForce");

		// Token: 0x04000255 RID: 597
		private static readonly SliderJoint2D.get_motor_InjectedDelegate get_motor_InjectedDelegateField = IL2CPP.ResolveICall<SliderJoint2D.get_motor_InjectedDelegate>("UnityEngine.SliderJoint2D::get_motor_Injected");

		// Token: 0x04000256 RID: 598
		private static readonly SliderJoint2D.set_motor_InjectedDelegate set_motor_InjectedDelegateField = IL2CPP.ResolveICall<SliderJoint2D.set_motor_InjectedDelegate>("UnityEngine.SliderJoint2D::set_motor_Injected");

		// Token: 0x04000257 RID: 599
		private static readonly SliderJoint2D.get_limits_InjectedDelegate get_limits_InjectedDelegateField = IL2CPP.ResolveICall<SliderJoint2D.get_limits_InjectedDelegate>("UnityEngine.SliderJoint2D::get_limits_Injected");

		// Token: 0x04000258 RID: 600
		private static readonly SliderJoint2D.set_limits_InjectedDelegate set_limits_InjectedDelegateField = IL2CPP.ResolveICall<SliderJoint2D.set_limits_InjectedDelegate>("UnityEngine.SliderJoint2D::set_limits_Injected");

		// Token: 0x0200018F RID: 399
		// (Invoke) Token: 0x06000704 RID: 1796
		private delegate bool get_autoConfigureAngleDelegate(IntPtr @this);

		// Token: 0x02000190 RID: 400
		// (Invoke) Token: 0x06000706 RID: 1798
		private delegate void set_autoConfigureAngleDelegate(IntPtr @this, bool value);

		// Token: 0x02000191 RID: 401
		// (Invoke) Token: 0x06000708 RID: 1800
		private delegate float get_angleDelegate(IntPtr @this);

		// Token: 0x02000192 RID: 402
		// (Invoke) Token: 0x0600070A RID: 1802
		private delegate void set_angleDelegate(IntPtr @this, float value);

		// Token: 0x02000193 RID: 403
		// (Invoke) Token: 0x0600070C RID: 1804
		private delegate bool get_useMotorDelegate(IntPtr @this);

		// Token: 0x02000194 RID: 404
		// (Invoke) Token: 0x0600070E RID: 1806
		private delegate void set_useMotorDelegate(IntPtr @this, bool value);

		// Token: 0x02000195 RID: 405
		// (Invoke) Token: 0x06000710 RID: 1808
		private delegate bool get_useLimitsDelegate(IntPtr @this);

		// Token: 0x02000196 RID: 406
		// (Invoke) Token: 0x06000712 RID: 1810
		private delegate void set_useLimitsDelegate(IntPtr @this, bool value);

		// Token: 0x02000197 RID: 407
		// (Invoke) Token: 0x06000714 RID: 1812
		private delegate JointLimitState2D get_limitStateDelegate(IntPtr @this);

		// Token: 0x02000198 RID: 408
		// (Invoke) Token: 0x06000716 RID: 1814
		private delegate float get_referenceAngleDelegate(IntPtr @this);

		// Token: 0x02000199 RID: 409
		// (Invoke) Token: 0x06000718 RID: 1816
		private delegate float get_jointTranslationDelegate(IntPtr @this);

		// Token: 0x0200019A RID: 410
		// (Invoke) Token: 0x0600071A RID: 1818
		private delegate float get_jointSpeedDelegate(IntPtr @this);

		// Token: 0x0200019B RID: 411
		// (Invoke) Token: 0x0600071C RID: 1820
		private delegate float GetMotorForceDelegate(IntPtr @this, float timeStep);

		// Token: 0x0200019C RID: 412
		// (Invoke) Token: 0x0600071E RID: 1822
		private delegate void get_motor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200019D RID: 413
		// (Invoke) Token: 0x06000720 RID: 1824
		private delegate void set_motor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200019E RID: 414
		// (Invoke) Token: 0x06000722 RID: 1826
		private delegate void get_limits_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200019F RID: 415
		// (Invoke) Token: 0x06000724 RID: 1828
		private delegate void set_limits_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
