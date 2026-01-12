using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000180 RID: 384
	public sealed class RelativeJoint2D : Joint2D
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0000CE9A File Offset: 0x0000B09A
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x0000CF7C File Offset: 0x0000B17C
		public float maxForce
		{
			get
			{
				return RelativeJoint2D.get_maxForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				RelativeJoint2D.set_maxForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0000CF92 File Offset: 0x0000B192
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x0000CFA4 File Offset: 0x0000B1A4
		public float maxTorque
		{
			get
			{
				return RelativeJoint2D.get_maxTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				RelativeJoint2D.set_maxTorqueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0000CFBA File Offset: 0x0000B1BA
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x0000CFCC File Offset: 0x0000B1CC
		public float correctionScale
		{
			get
			{
				return RelativeJoint2D.get_correctionScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				RelativeJoint2D.set_correctionScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0000CFE2 File Offset: 0x0000B1E2
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x0000CFF4 File Offset: 0x0000B1F4
		public bool autoConfigureOffset
		{
			get
			{
				return RelativeJoint2D.get_autoConfigureOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				RelativeJoint2D.set_autoConfigureOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0000D00C File Offset: 0x0000B20C
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x0000D022 File Offset: 0x0000B222
		public Vector2 linearOffset
		{
			get
			{
				Vector2 vector;
				this.get_linearOffset_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_linearOffset_Injected(ref value);
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x0000D02C File Offset: 0x0000B22C
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x0000D03E File Offset: 0x0000B23E
		public float angularOffset
		{
			get
			{
				return RelativeJoint2D.get_angularOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				RelativeJoint2D.set_angularOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x0000D054 File Offset: 0x0000B254
		public Vector2 target
		{
			get
			{
				Vector2 vector;
				this.get_target_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0000D06A File Offset: 0x0000B26A
		public void get_linearOffset_Injected(out Vector2 ret)
		{
			RelativeJoint2D.get_linearOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0000D080 File Offset: 0x0000B280
		public void set_linearOffset_Injected(ref Vector2 value)
		{
			RelativeJoint2D.set_linearOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0000D096 File Offset: 0x0000B296
		public void get_target_Injected(out Vector2 ret)
		{
			RelativeJoint2D.get_target_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0400023B RID: 571
		private static readonly RelativeJoint2D.get_maxForceDelegate get_maxForceDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.get_maxForceDelegate>("UnityEngine.RelativeJoint2D::get_maxForce");

		// Token: 0x0400023C RID: 572
		private static readonly RelativeJoint2D.set_maxForceDelegate set_maxForceDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.set_maxForceDelegate>("UnityEngine.RelativeJoint2D::set_maxForce");

		// Token: 0x0400023D RID: 573
		private static readonly RelativeJoint2D.get_maxTorqueDelegate get_maxTorqueDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.get_maxTorqueDelegate>("UnityEngine.RelativeJoint2D::get_maxTorque");

		// Token: 0x0400023E RID: 574
		private static readonly RelativeJoint2D.set_maxTorqueDelegate set_maxTorqueDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.set_maxTorqueDelegate>("UnityEngine.RelativeJoint2D::set_maxTorque");

		// Token: 0x0400023F RID: 575
		private static readonly RelativeJoint2D.get_correctionScaleDelegate get_correctionScaleDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.get_correctionScaleDelegate>("UnityEngine.RelativeJoint2D::get_correctionScale");

		// Token: 0x04000240 RID: 576
		private static readonly RelativeJoint2D.set_correctionScaleDelegate set_correctionScaleDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.set_correctionScaleDelegate>("UnityEngine.RelativeJoint2D::set_correctionScale");

		// Token: 0x04000241 RID: 577
		private static readonly RelativeJoint2D.get_autoConfigureOffsetDelegate get_autoConfigureOffsetDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.get_autoConfigureOffsetDelegate>("UnityEngine.RelativeJoint2D::get_autoConfigureOffset");

		// Token: 0x04000242 RID: 578
		private static readonly RelativeJoint2D.set_autoConfigureOffsetDelegate set_autoConfigureOffsetDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.set_autoConfigureOffsetDelegate>("UnityEngine.RelativeJoint2D::set_autoConfigureOffset");

		// Token: 0x04000243 RID: 579
		private static readonly RelativeJoint2D.get_angularOffsetDelegate get_angularOffsetDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.get_angularOffsetDelegate>("UnityEngine.RelativeJoint2D::get_angularOffset");

		// Token: 0x04000244 RID: 580
		private static readonly RelativeJoint2D.set_angularOffsetDelegate set_angularOffsetDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.set_angularOffsetDelegate>("UnityEngine.RelativeJoint2D::set_angularOffset");

		// Token: 0x04000245 RID: 581
		private static readonly RelativeJoint2D.get_linearOffset_InjectedDelegate get_linearOffset_InjectedDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.get_linearOffset_InjectedDelegate>("UnityEngine.RelativeJoint2D::get_linearOffset_Injected");

		// Token: 0x04000246 RID: 582
		private static readonly RelativeJoint2D.set_linearOffset_InjectedDelegate set_linearOffset_InjectedDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.set_linearOffset_InjectedDelegate>("UnityEngine.RelativeJoint2D::set_linearOffset_Injected");

		// Token: 0x04000247 RID: 583
		private static readonly RelativeJoint2D.get_target_InjectedDelegate get_target_InjectedDelegateField = IL2CPP.ResolveICall<RelativeJoint2D.get_target_InjectedDelegate>("UnityEngine.RelativeJoint2D::get_target_Injected");

		// Token: 0x02000181 RID: 385
		// (Invoke) Token: 0x060006D4 RID: 1748
		private delegate float get_maxForceDelegate(IntPtr @this);

		// Token: 0x02000182 RID: 386
		// (Invoke) Token: 0x060006D6 RID: 1750
		private delegate void set_maxForceDelegate(IntPtr @this, float value);

		// Token: 0x02000183 RID: 387
		// (Invoke) Token: 0x060006D8 RID: 1752
		private delegate float get_maxTorqueDelegate(IntPtr @this);

		// Token: 0x02000184 RID: 388
		// (Invoke) Token: 0x060006DA RID: 1754
		private delegate void set_maxTorqueDelegate(IntPtr @this, float value);

		// Token: 0x02000185 RID: 389
		// (Invoke) Token: 0x060006DC RID: 1756
		private delegate float get_correctionScaleDelegate(IntPtr @this);

		// Token: 0x02000186 RID: 390
		// (Invoke) Token: 0x060006DE RID: 1758
		private delegate void set_correctionScaleDelegate(IntPtr @this, float value);

		// Token: 0x02000187 RID: 391
		// (Invoke) Token: 0x060006E0 RID: 1760
		private delegate bool get_autoConfigureOffsetDelegate(IntPtr @this);

		// Token: 0x02000188 RID: 392
		// (Invoke) Token: 0x060006E2 RID: 1762
		private delegate void set_autoConfigureOffsetDelegate(IntPtr @this, bool value);

		// Token: 0x02000189 RID: 393
		// (Invoke) Token: 0x060006E4 RID: 1764
		private delegate float get_angularOffsetDelegate(IntPtr @this);

		// Token: 0x0200018A RID: 394
		// (Invoke) Token: 0x060006E6 RID: 1766
		private delegate void set_angularOffsetDelegate(IntPtr @this, float value);

		// Token: 0x0200018B RID: 395
		// (Invoke) Token: 0x060006E8 RID: 1768
		private delegate void get_linearOffset_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200018C RID: 396
		// (Invoke) Token: 0x060006EA RID: 1770
		private delegate void set_linearOffset_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200018D RID: 397
		// (Invoke) Token: 0x060006EC RID: 1772
		private delegate void get_target_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);
	}
}
