using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000205 RID: 517
	public class SurfaceEffector2D : Effector2D
	{
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x0000E101 File Offset: 0x0000C301
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x0000E1D5 File Offset: 0x0000C3D5
		public float speed
		{
			get
			{
				return SurfaceEffector2D.get_speedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SurfaceEffector2D.set_speedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x0000E1EB File Offset: 0x0000C3EB
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x0000E1FD File Offset: 0x0000C3FD
		public float speedVariation
		{
			get
			{
				return SurfaceEffector2D.get_speedVariationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SurfaceEffector2D.set_speedVariationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x0000E213 File Offset: 0x0000C413
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x0000E225 File Offset: 0x0000C425
		public float forceScale
		{
			get
			{
				return SurfaceEffector2D.get_forceScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SurfaceEffector2D.set_forceScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x0000E23B File Offset: 0x0000C43B
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x0000E24D File Offset: 0x0000C44D
		public bool useContactForce
		{
			get
			{
				return SurfaceEffector2D.get_useContactForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SurfaceEffector2D.set_useContactForceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x0000E263 File Offset: 0x0000C463
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x0000E275 File Offset: 0x0000C475
		public bool useFriction
		{
			get
			{
				return SurfaceEffector2D.get_useFrictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SurfaceEffector2D.set_useFrictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x0000E28B File Offset: 0x0000C48B
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x0000E29D File Offset: 0x0000C49D
		public bool useBounce
		{
			get
			{
				return SurfaceEffector2D.get_useBounceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SurfaceEffector2D.set_useBounceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x040002B6 RID: 694
		private static readonly SurfaceEffector2D.get_speedDelegate get_speedDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.get_speedDelegate>("UnityEngine.SurfaceEffector2D::get_speed");

		// Token: 0x040002B7 RID: 695
		private static readonly SurfaceEffector2D.set_speedDelegate set_speedDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.set_speedDelegate>("UnityEngine.SurfaceEffector2D::set_speed");

		// Token: 0x040002B8 RID: 696
		private static readonly SurfaceEffector2D.get_speedVariationDelegate get_speedVariationDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.get_speedVariationDelegate>("UnityEngine.SurfaceEffector2D::get_speedVariation");

		// Token: 0x040002B9 RID: 697
		private static readonly SurfaceEffector2D.set_speedVariationDelegate set_speedVariationDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.set_speedVariationDelegate>("UnityEngine.SurfaceEffector2D::set_speedVariation");

		// Token: 0x040002BA RID: 698
		private static readonly SurfaceEffector2D.get_forceScaleDelegate get_forceScaleDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.get_forceScaleDelegate>("UnityEngine.SurfaceEffector2D::get_forceScale");

		// Token: 0x040002BB RID: 699
		private static readonly SurfaceEffector2D.set_forceScaleDelegate set_forceScaleDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.set_forceScaleDelegate>("UnityEngine.SurfaceEffector2D::set_forceScale");

		// Token: 0x040002BC RID: 700
		private static readonly SurfaceEffector2D.get_useContactForceDelegate get_useContactForceDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.get_useContactForceDelegate>("UnityEngine.SurfaceEffector2D::get_useContactForce");

		// Token: 0x040002BD RID: 701
		private static readonly SurfaceEffector2D.set_useContactForceDelegate set_useContactForceDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.set_useContactForceDelegate>("UnityEngine.SurfaceEffector2D::set_useContactForce");

		// Token: 0x040002BE RID: 702
		private static readonly SurfaceEffector2D.get_useFrictionDelegate get_useFrictionDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.get_useFrictionDelegate>("UnityEngine.SurfaceEffector2D::get_useFriction");

		// Token: 0x040002BF RID: 703
		private static readonly SurfaceEffector2D.set_useFrictionDelegate set_useFrictionDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.set_useFrictionDelegate>("UnityEngine.SurfaceEffector2D::set_useFriction");

		// Token: 0x040002C0 RID: 704
		private static readonly SurfaceEffector2D.get_useBounceDelegate get_useBounceDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.get_useBounceDelegate>("UnityEngine.SurfaceEffector2D::get_useBounce");

		// Token: 0x040002C1 RID: 705
		private static readonly SurfaceEffector2D.set_useBounceDelegate set_useBounceDelegateField = IL2CPP.ResolveICall<SurfaceEffector2D.set_useBounceDelegate>("UnityEngine.SurfaceEffector2D::set_useBounce");

		// Token: 0x02000206 RID: 518
		// (Invoke) Token: 0x0600085A RID: 2138
		private delegate float get_speedDelegate(IntPtr @this);

		// Token: 0x02000207 RID: 519
		// (Invoke) Token: 0x0600085C RID: 2140
		private delegate void set_speedDelegate(IntPtr @this, float value);

		// Token: 0x02000208 RID: 520
		// (Invoke) Token: 0x0600085E RID: 2142
		private delegate float get_speedVariationDelegate(IntPtr @this);

		// Token: 0x02000209 RID: 521
		// (Invoke) Token: 0x06000860 RID: 2144
		private delegate void set_speedVariationDelegate(IntPtr @this, float value);

		// Token: 0x0200020A RID: 522
		// (Invoke) Token: 0x06000862 RID: 2146
		private delegate float get_forceScaleDelegate(IntPtr @this);

		// Token: 0x0200020B RID: 523
		// (Invoke) Token: 0x06000864 RID: 2148
		private delegate void set_forceScaleDelegate(IntPtr @this, float value);

		// Token: 0x0200020C RID: 524
		// (Invoke) Token: 0x06000866 RID: 2150
		private delegate bool get_useContactForceDelegate(IntPtr @this);

		// Token: 0x0200020D RID: 525
		// (Invoke) Token: 0x06000868 RID: 2152
		private delegate void set_useContactForceDelegate(IntPtr @this, bool value);

		// Token: 0x0200020E RID: 526
		// (Invoke) Token: 0x0600086A RID: 2154
		private delegate bool get_useFrictionDelegate(IntPtr @this);

		// Token: 0x0200020F RID: 527
		// (Invoke) Token: 0x0600086C RID: 2156
		private delegate void set_useFrictionDelegate(IntPtr @this, bool value);

		// Token: 0x02000210 RID: 528
		// (Invoke) Token: 0x0600086E RID: 2158
		private delegate bool get_useBounceDelegate(IntPtr @this);

		// Token: 0x02000211 RID: 529
		// (Invoke) Token: 0x06000870 RID: 2160
		private delegate void set_useBounceDelegate(IntPtr @this, bool value);
	}
}
