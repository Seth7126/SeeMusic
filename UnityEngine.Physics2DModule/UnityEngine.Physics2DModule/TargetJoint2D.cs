using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020001A0 RID: 416
	public sealed class TargetJoint2D : Joint2D
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x0000D354 File Offset: 0x0000B554
		// (set) Token: 0x06000726 RID: 1830 RVA: 0x0000D36A File Offset: 0x0000B56A
		public Vector2 anchor
		{
			get
			{
				Vector2 vector;
				this.get_anchor_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_anchor_Injected(ref value);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x0000D374 File Offset: 0x0000B574
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x0000D38A File Offset: 0x0000B58A
		public Vector2 target
		{
			get
			{
				Vector2 vector;
				this.get_target_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_target_Injected(ref value);
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x0000D394 File Offset: 0x0000B594
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x0000D469 File Offset: 0x0000B669
		public bool autoConfigureTarget
		{
			get
			{
				return TargetJoint2D.get_autoConfigureTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TargetJoint2D.set_autoConfigureTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0000D47F File Offset: 0x0000B67F
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x0000D491 File Offset: 0x0000B691
		public float maxForce
		{
			get
			{
				return TargetJoint2D.get_maxForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TargetJoint2D.set_maxForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x0000D4A7 File Offset: 0x0000B6A7
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x0000D4B9 File Offset: 0x0000B6B9
		public float dampingRatio
		{
			get
			{
				return TargetJoint2D.get_dampingRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TargetJoint2D.set_dampingRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x0000D4CF File Offset: 0x0000B6CF
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x0000D4E1 File Offset: 0x0000B6E1
		public float frequency
		{
			get
			{
				return TargetJoint2D.get_frequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TargetJoint2D.set_frequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0000D4F7 File Offset: 0x0000B6F7
		public void get_anchor_Injected(out Vector2 ret)
		{
			TargetJoint2D.get_anchor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0000D50D File Offset: 0x0000B70D
		public void set_anchor_Injected(ref Vector2 value)
		{
			TargetJoint2D.set_anchor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0000D523 File Offset: 0x0000B723
		public void get_target_Injected(out Vector2 ret)
		{
			TargetJoint2D.get_target_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0000D539 File Offset: 0x0000B739
		public void set_target_Injected(ref Vector2 value)
		{
			TargetJoint2D.set_target_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000259 RID: 601
		private static readonly TargetJoint2D.get_autoConfigureTargetDelegate get_autoConfigureTargetDelegateField = IL2CPP.ResolveICall<TargetJoint2D.get_autoConfigureTargetDelegate>("UnityEngine.TargetJoint2D::get_autoConfigureTarget");

		// Token: 0x0400025A RID: 602
		private static readonly TargetJoint2D.set_autoConfigureTargetDelegate set_autoConfigureTargetDelegateField = IL2CPP.ResolveICall<TargetJoint2D.set_autoConfigureTargetDelegate>("UnityEngine.TargetJoint2D::set_autoConfigureTarget");

		// Token: 0x0400025B RID: 603
		private static readonly TargetJoint2D.get_maxForceDelegate get_maxForceDelegateField = IL2CPP.ResolveICall<TargetJoint2D.get_maxForceDelegate>("UnityEngine.TargetJoint2D::get_maxForce");

		// Token: 0x0400025C RID: 604
		private static readonly TargetJoint2D.set_maxForceDelegate set_maxForceDelegateField = IL2CPP.ResolveICall<TargetJoint2D.set_maxForceDelegate>("UnityEngine.TargetJoint2D::set_maxForce");

		// Token: 0x0400025D RID: 605
		private static readonly TargetJoint2D.get_dampingRatioDelegate get_dampingRatioDelegateField = IL2CPP.ResolveICall<TargetJoint2D.get_dampingRatioDelegate>("UnityEngine.TargetJoint2D::get_dampingRatio");

		// Token: 0x0400025E RID: 606
		private static readonly TargetJoint2D.set_dampingRatioDelegate set_dampingRatioDelegateField = IL2CPP.ResolveICall<TargetJoint2D.set_dampingRatioDelegate>("UnityEngine.TargetJoint2D::set_dampingRatio");

		// Token: 0x0400025F RID: 607
		private static readonly TargetJoint2D.get_frequencyDelegate get_frequencyDelegateField = IL2CPP.ResolveICall<TargetJoint2D.get_frequencyDelegate>("UnityEngine.TargetJoint2D::get_frequency");

		// Token: 0x04000260 RID: 608
		private static readonly TargetJoint2D.set_frequencyDelegate set_frequencyDelegateField = IL2CPP.ResolveICall<TargetJoint2D.set_frequencyDelegate>("UnityEngine.TargetJoint2D::set_frequency");

		// Token: 0x04000261 RID: 609
		private static readonly TargetJoint2D.get_anchor_InjectedDelegate get_anchor_InjectedDelegateField = IL2CPP.ResolveICall<TargetJoint2D.get_anchor_InjectedDelegate>("UnityEngine.TargetJoint2D::get_anchor_Injected");

		// Token: 0x04000262 RID: 610
		private static readonly TargetJoint2D.set_anchor_InjectedDelegate set_anchor_InjectedDelegateField = IL2CPP.ResolveICall<TargetJoint2D.set_anchor_InjectedDelegate>("UnityEngine.TargetJoint2D::set_anchor_Injected");

		// Token: 0x04000263 RID: 611
		private static readonly TargetJoint2D.get_target_InjectedDelegate get_target_InjectedDelegateField = IL2CPP.ResolveICall<TargetJoint2D.get_target_InjectedDelegate>("UnityEngine.TargetJoint2D::get_target_Injected");

		// Token: 0x04000264 RID: 612
		private static readonly TargetJoint2D.set_target_InjectedDelegate set_target_InjectedDelegateField = IL2CPP.ResolveICall<TargetJoint2D.set_target_InjectedDelegate>("UnityEngine.TargetJoint2D::set_target_Injected");

		// Token: 0x020001A1 RID: 417
		// (Invoke) Token: 0x06000737 RID: 1847
		private delegate bool get_autoConfigureTargetDelegate(IntPtr @this);

		// Token: 0x020001A2 RID: 418
		// (Invoke) Token: 0x06000739 RID: 1849
		private delegate void set_autoConfigureTargetDelegate(IntPtr @this, bool value);

		// Token: 0x020001A3 RID: 419
		// (Invoke) Token: 0x0600073B RID: 1851
		private delegate float get_maxForceDelegate(IntPtr @this);

		// Token: 0x020001A4 RID: 420
		// (Invoke) Token: 0x0600073D RID: 1853
		private delegate void set_maxForceDelegate(IntPtr @this, float value);

		// Token: 0x020001A5 RID: 421
		// (Invoke) Token: 0x0600073F RID: 1855
		private delegate float get_dampingRatioDelegate(IntPtr @this);

		// Token: 0x020001A6 RID: 422
		// (Invoke) Token: 0x06000741 RID: 1857
		private delegate void set_dampingRatioDelegate(IntPtr @this, float value);

		// Token: 0x020001A7 RID: 423
		// (Invoke) Token: 0x06000743 RID: 1859
		private delegate float get_frequencyDelegate(IntPtr @this);

		// Token: 0x020001A8 RID: 424
		// (Invoke) Token: 0x06000745 RID: 1861
		private delegate void set_frequencyDelegate(IntPtr @this, float value);

		// Token: 0x020001A9 RID: 425
		// (Invoke) Token: 0x06000747 RID: 1863
		private delegate void get_anchor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001AA RID: 426
		// (Invoke) Token: 0x06000749 RID: 1865
		private delegate void set_anchor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020001AB RID: 427
		// (Invoke) Token: 0x0600074B RID: 1867
		private delegate void get_target_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020001AC RID: 428
		// (Invoke) Token: 0x0600074D RID: 1869
		private delegate void set_target_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
