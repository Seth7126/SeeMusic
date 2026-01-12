using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020001F6 RID: 502
	public class PlatformEffector2D : Effector2D
	{
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x0000DF07 File Offset: 0x0000C107
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x0000DFFB File Offset: 0x0000C1FB
		public bool useOneWay
		{
			get
			{
				return PlatformEffector2D.get_useOneWayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PlatformEffector2D.set_useOneWayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x0000E011 File Offset: 0x0000C211
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x0000E023 File Offset: 0x0000C223
		public bool useOneWayGrouping
		{
			get
			{
				return PlatformEffector2D.get_useOneWayGroupingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PlatformEffector2D.set_useOneWayGroupingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x0000E039 File Offset: 0x0000C239
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x0000E04B File Offset: 0x0000C24B
		public bool useSideFriction
		{
			get
			{
				return PlatformEffector2D.get_useSideFrictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PlatformEffector2D.set_useSideFrictionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x0000E061 File Offset: 0x0000C261
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x0000E073 File Offset: 0x0000C273
		public bool useSideBounce
		{
			get
			{
				return PlatformEffector2D.get_useSideBounceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PlatformEffector2D.set_useSideBounceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x0000E089 File Offset: 0x0000C289
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x0000E09B File Offset: 0x0000C29B
		public float surfaceArc
		{
			get
			{
				return PlatformEffector2D.get_surfaceArcDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PlatformEffector2D.set_surfaceArcDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x0000E0B1 File Offset: 0x0000C2B1
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x0000E0C3 File Offset: 0x0000C2C3
		public float sideArc
		{
			get
			{
				return PlatformEffector2D.get_sideArcDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PlatformEffector2D.set_sideArcDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x0000E0D9 File Offset: 0x0000C2D9
		// (set) Token: 0x0600082F RID: 2095 RVA: 0x0000E0EB File Offset: 0x0000C2EB
		public float rotationalOffset
		{
			get
			{
				return PlatformEffector2D.get_rotationalOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PlatformEffector2D.set_rotationalOffsetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x040002A8 RID: 680
		private static readonly PlatformEffector2D.get_useOneWayDelegate get_useOneWayDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.get_useOneWayDelegate>("UnityEngine.PlatformEffector2D::get_useOneWay");

		// Token: 0x040002A9 RID: 681
		private static readonly PlatformEffector2D.set_useOneWayDelegate set_useOneWayDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.set_useOneWayDelegate>("UnityEngine.PlatformEffector2D::set_useOneWay");

		// Token: 0x040002AA RID: 682
		private static readonly PlatformEffector2D.get_useOneWayGroupingDelegate get_useOneWayGroupingDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.get_useOneWayGroupingDelegate>("UnityEngine.PlatformEffector2D::get_useOneWayGrouping");

		// Token: 0x040002AB RID: 683
		private static readonly PlatformEffector2D.set_useOneWayGroupingDelegate set_useOneWayGroupingDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.set_useOneWayGroupingDelegate>("UnityEngine.PlatformEffector2D::set_useOneWayGrouping");

		// Token: 0x040002AC RID: 684
		private static readonly PlatformEffector2D.get_useSideFrictionDelegate get_useSideFrictionDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.get_useSideFrictionDelegate>("UnityEngine.PlatformEffector2D::get_useSideFriction");

		// Token: 0x040002AD RID: 685
		private static readonly PlatformEffector2D.set_useSideFrictionDelegate set_useSideFrictionDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.set_useSideFrictionDelegate>("UnityEngine.PlatformEffector2D::set_useSideFriction");

		// Token: 0x040002AE RID: 686
		private static readonly PlatformEffector2D.get_useSideBounceDelegate get_useSideBounceDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.get_useSideBounceDelegate>("UnityEngine.PlatformEffector2D::get_useSideBounce");

		// Token: 0x040002AF RID: 687
		private static readonly PlatformEffector2D.set_useSideBounceDelegate set_useSideBounceDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.set_useSideBounceDelegate>("UnityEngine.PlatformEffector2D::set_useSideBounce");

		// Token: 0x040002B0 RID: 688
		private static readonly PlatformEffector2D.get_surfaceArcDelegate get_surfaceArcDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.get_surfaceArcDelegate>("UnityEngine.PlatformEffector2D::get_surfaceArc");

		// Token: 0x040002B1 RID: 689
		private static readonly PlatformEffector2D.set_surfaceArcDelegate set_surfaceArcDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.set_surfaceArcDelegate>("UnityEngine.PlatformEffector2D::set_surfaceArc");

		// Token: 0x040002B2 RID: 690
		private static readonly PlatformEffector2D.get_sideArcDelegate get_sideArcDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.get_sideArcDelegate>("UnityEngine.PlatformEffector2D::get_sideArc");

		// Token: 0x040002B3 RID: 691
		private static readonly PlatformEffector2D.set_sideArcDelegate set_sideArcDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.set_sideArcDelegate>("UnityEngine.PlatformEffector2D::set_sideArc");

		// Token: 0x040002B4 RID: 692
		private static readonly PlatformEffector2D.get_rotationalOffsetDelegate get_rotationalOffsetDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.get_rotationalOffsetDelegate>("UnityEngine.PlatformEffector2D::get_rotationalOffset");

		// Token: 0x040002B5 RID: 693
		private static readonly PlatformEffector2D.set_rotationalOffsetDelegate set_rotationalOffsetDelegateField = IL2CPP.ResolveICall<PlatformEffector2D.set_rotationalOffsetDelegate>("UnityEngine.PlatformEffector2D::set_rotationalOffset");

		// Token: 0x020001F7 RID: 503
		// (Invoke) Token: 0x06000831 RID: 2097
		private delegate bool get_useOneWayDelegate(IntPtr @this);

		// Token: 0x020001F8 RID: 504
		// (Invoke) Token: 0x06000833 RID: 2099
		private delegate void set_useOneWayDelegate(IntPtr @this, bool value);

		// Token: 0x020001F9 RID: 505
		// (Invoke) Token: 0x06000835 RID: 2101
		private delegate bool get_useOneWayGroupingDelegate(IntPtr @this);

		// Token: 0x020001FA RID: 506
		// (Invoke) Token: 0x06000837 RID: 2103
		private delegate void set_useOneWayGroupingDelegate(IntPtr @this, bool value);

		// Token: 0x020001FB RID: 507
		// (Invoke) Token: 0x06000839 RID: 2105
		private delegate bool get_useSideFrictionDelegate(IntPtr @this);

		// Token: 0x020001FC RID: 508
		// (Invoke) Token: 0x0600083B RID: 2107
		private delegate void set_useSideFrictionDelegate(IntPtr @this, bool value);

		// Token: 0x020001FD RID: 509
		// (Invoke) Token: 0x0600083D RID: 2109
		private delegate bool get_useSideBounceDelegate(IntPtr @this);

		// Token: 0x020001FE RID: 510
		// (Invoke) Token: 0x0600083F RID: 2111
		private delegate void set_useSideBounceDelegate(IntPtr @this, bool value);

		// Token: 0x020001FF RID: 511
		// (Invoke) Token: 0x06000841 RID: 2113
		private delegate float get_surfaceArcDelegate(IntPtr @this);

		// Token: 0x02000200 RID: 512
		// (Invoke) Token: 0x06000843 RID: 2115
		private delegate void set_surfaceArcDelegate(IntPtr @this, float value);

		// Token: 0x02000201 RID: 513
		// (Invoke) Token: 0x06000845 RID: 2117
		private delegate float get_sideArcDelegate(IntPtr @this);

		// Token: 0x02000202 RID: 514
		// (Invoke) Token: 0x06000847 RID: 2119
		private delegate void set_sideArcDelegate(IntPtr @this, float value);

		// Token: 0x02000203 RID: 515
		// (Invoke) Token: 0x06000849 RID: 2121
		private delegate float get_rotationalOffsetDelegate(IntPtr @this);

		// Token: 0x02000204 RID: 516
		// (Invoke) Token: 0x0600084B RID: 2123
		private delegate void set_rotationalOffsetDelegate(IntPtr @this, float value);
	}
}
