using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020001B3 RID: 435
	public sealed class WheelJoint2D : AnchoredJoint2D
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x0000D60C File Offset: 0x0000B80C
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x0000D622 File Offset: 0x0000B822
		public JointSuspension2D suspension
		{
			get
			{
				JointSuspension2D jointSuspension2D;
				this.get_suspension_Injected(out jointSuspension2D);
				return jointSuspension2D;
			}
			set
			{
				this.set_suspension_Injected(ref value);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x0000D62C File Offset: 0x0000B82C
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x0000D6F2 File Offset: 0x0000B8F2
		public bool useMotor
		{
			get
			{
				return WheelJoint2D.get_useMotorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				WheelJoint2D.set_useMotorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x0000D708 File Offset: 0x0000B908
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x0000D71E File Offset: 0x0000B91E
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

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x0000D728 File Offset: 0x0000B928
		public float jointTranslation
		{
			get
			{
				return WheelJoint2D.get_jointTranslationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x0000D73A File Offset: 0x0000B93A
		public float jointLinearSpeed
		{
			get
			{
				return WheelJoint2D.get_jointLinearSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0000D74C File Offset: 0x0000B94C
		public float jointSpeed
		{
			get
			{
				return WheelJoint2D.get_jointSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0000D75E File Offset: 0x0000B95E
		public float jointAngle
		{
			get
			{
				return WheelJoint2D.get_jointAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0000D770 File Offset: 0x0000B970
		public float GetMotorTorque(float timeStep)
		{
			return WheelJoint2D.GetMotorTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), timeStep);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0000D786 File Offset: 0x0000B986
		public void get_suspension_Injected(out JointSuspension2D ret)
		{
			WheelJoint2D.get_suspension_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0000D79C File Offset: 0x0000B99C
		public void set_suspension_Injected(ref JointSuspension2D value)
		{
			WheelJoint2D.set_suspension_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0000D7B2 File Offset: 0x0000B9B2
		public void get_motor_Injected(out JointMotor2D ret)
		{
			WheelJoint2D.get_motor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0000D7C8 File Offset: 0x0000B9C8
		public void set_motor_Injected(ref JointMotor2D value)
		{
			WheelJoint2D.set_motor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x0400026A RID: 618
		private static readonly WheelJoint2D.get_useMotorDelegate get_useMotorDelegateField = IL2CPP.ResolveICall<WheelJoint2D.get_useMotorDelegate>("UnityEngine.WheelJoint2D::get_useMotor");

		// Token: 0x0400026B RID: 619
		private static readonly WheelJoint2D.set_useMotorDelegate set_useMotorDelegateField = IL2CPP.ResolveICall<WheelJoint2D.set_useMotorDelegate>("UnityEngine.WheelJoint2D::set_useMotor");

		// Token: 0x0400026C RID: 620
		private static readonly WheelJoint2D.get_jointTranslationDelegate get_jointTranslationDelegateField = IL2CPP.ResolveICall<WheelJoint2D.get_jointTranslationDelegate>("UnityEngine.WheelJoint2D::get_jointTranslation");

		// Token: 0x0400026D RID: 621
		private static readonly WheelJoint2D.get_jointLinearSpeedDelegate get_jointLinearSpeedDelegateField = IL2CPP.ResolveICall<WheelJoint2D.get_jointLinearSpeedDelegate>("UnityEngine.WheelJoint2D::get_jointLinearSpeed");

		// Token: 0x0400026E RID: 622
		private static readonly WheelJoint2D.get_jointSpeedDelegate get_jointSpeedDelegateField = IL2CPP.ResolveICall<WheelJoint2D.get_jointSpeedDelegate>("UnityEngine.WheelJoint2D::get_jointSpeed");

		// Token: 0x0400026F RID: 623
		private static readonly WheelJoint2D.get_jointAngleDelegate get_jointAngleDelegateField = IL2CPP.ResolveICall<WheelJoint2D.get_jointAngleDelegate>("UnityEngine.WheelJoint2D::get_jointAngle");

		// Token: 0x04000270 RID: 624
		private static readonly WheelJoint2D.GetMotorTorqueDelegate GetMotorTorqueDelegateField = IL2CPP.ResolveICall<WheelJoint2D.GetMotorTorqueDelegate>("UnityEngine.WheelJoint2D::GetMotorTorque");

		// Token: 0x04000271 RID: 625
		private static readonly WheelJoint2D.get_suspension_InjectedDelegate get_suspension_InjectedDelegateField = IL2CPP.ResolveICall<WheelJoint2D.get_suspension_InjectedDelegate>("UnityEngine.WheelJoint2D::get_suspension_Injected");

		// Token: 0x04000272 RID: 626
		private static readonly WheelJoint2D.set_suspension_InjectedDelegate set_suspension_InjectedDelegateField = IL2CPP.ResolveICall<WheelJoint2D.set_suspension_InjectedDelegate>("UnityEngine.WheelJoint2D::set_suspension_Injected");

		// Token: 0x04000273 RID: 627
		private static readonly WheelJoint2D.get_motor_InjectedDelegate get_motor_InjectedDelegateField = IL2CPP.ResolveICall<WheelJoint2D.get_motor_InjectedDelegate>("UnityEngine.WheelJoint2D::get_motor_Injected");

		// Token: 0x04000274 RID: 628
		private static readonly WheelJoint2D.set_motor_InjectedDelegate set_motor_InjectedDelegateField = IL2CPP.ResolveICall<WheelJoint2D.set_motor_InjectedDelegate>("UnityEngine.WheelJoint2D::set_motor_Injected");

		// Token: 0x020001B4 RID: 436
		// (Invoke) Token: 0x0600076F RID: 1903
		private delegate bool get_useMotorDelegate(IntPtr @this);

		// Token: 0x020001B5 RID: 437
		// (Invoke) Token: 0x06000771 RID: 1905
		private delegate void set_useMotorDelegate(IntPtr @this, bool value);

		// Token: 0x020001B6 RID: 438
		// (Invoke) Token: 0x06000773 RID: 1907
		private delegate float get_jointTranslationDelegate(IntPtr @this);

		// Token: 0x020001B7 RID: 439
		// (Invoke) Token: 0x06000775 RID: 1909
		private delegate float get_jointLinearSpeedDelegate(IntPtr @this);

		// Token: 0x020001B8 RID: 440
		// (Invoke) Token: 0x06000777 RID: 1911
		private delegate float get_jointSpeedDelegate(IntPtr @this);

		// Token: 0x020001B9 RID: 441
		// (Invoke) Token: 0x06000779 RID: 1913
		private delegate float get_jointAngleDelegate(IntPtr @this);

		// Token: 0x020001BA RID: 442
		// (Invoke) Token: 0x0600077B RID: 1915
		private delegate float GetMotorTorqueDelegate(IntPtr @this, float timeStep);

		// Token: 0x020001BB RID: 443
		// (Invoke) Token: 0x0600077D RID: 1917
		private delegate void get_suspension_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001BC RID: 444
		// (Invoke) Token: 0x0600077F RID: 1919
		private delegate void set_suspension_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001BD RID: 445
		// (Invoke) Token: 0x06000781 RID: 1921
		private delegate void get_motor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001BE RID: 446
		// (Invoke) Token: 0x06000783 RID: 1923
		private delegate void set_motor_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
