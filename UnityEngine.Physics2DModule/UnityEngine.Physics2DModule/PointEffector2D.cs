using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020001E5 RID: 485
	public class PointEffector2D : Effector2D
	{
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x0000DCC9 File Offset: 0x0000BEC9
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x0000DDD9 File Offset: 0x0000BFD9
		public float forceMagnitude
		{
			get
			{
				return PointEffector2D.get_forceMagnitudeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PointEffector2D.set_forceMagnitudeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x0000DDEF File Offset: 0x0000BFEF
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x0000DE01 File Offset: 0x0000C001
		public float forceVariation
		{
			get
			{
				return PointEffector2D.get_forceVariationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PointEffector2D.set_forceVariationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x0000DE17 File Offset: 0x0000C017
		// (set) Token: 0x060007F6 RID: 2038 RVA: 0x0000DE29 File Offset: 0x0000C029
		public float distanceScale
		{
			get
			{
				return PointEffector2D.get_distanceScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PointEffector2D.set_distanceScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0000DE3F File Offset: 0x0000C03F
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x0000DE51 File Offset: 0x0000C051
		public float drag
		{
			get
			{
				return PointEffector2D.get_dragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PointEffector2D.set_dragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0000DE67 File Offset: 0x0000C067
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x0000DE79 File Offset: 0x0000C079
		public float angularDrag
		{
			get
			{
				return PointEffector2D.get_angularDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PointEffector2D.set_angularDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0000DE8F File Offset: 0x0000C08F
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x0000DEA1 File Offset: 0x0000C0A1
		public EffectorSelection2D forceSource
		{
			get
			{
				return PointEffector2D.get_forceSourceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PointEffector2D.set_forceSourceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0000DEB7 File Offset: 0x0000C0B7
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x0000DEC9 File Offset: 0x0000C0C9
		public EffectorSelection2D forceTarget
		{
			get
			{
				return PointEffector2D.get_forceTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PointEffector2D.set_forceTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x0000DEDF File Offset: 0x0000C0DF
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x0000DEF1 File Offset: 0x0000C0F1
		public EffectorForceMode2D forceMode
		{
			get
			{
				return PointEffector2D.get_forceModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				PointEffector2D.set_forceModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x04000298 RID: 664
		private static readonly PointEffector2D.get_forceMagnitudeDelegate get_forceMagnitudeDelegateField = IL2CPP.ResolveICall<PointEffector2D.get_forceMagnitudeDelegate>("UnityEngine.PointEffector2D::get_forceMagnitude");

		// Token: 0x04000299 RID: 665
		private static readonly PointEffector2D.set_forceMagnitudeDelegate set_forceMagnitudeDelegateField = IL2CPP.ResolveICall<PointEffector2D.set_forceMagnitudeDelegate>("UnityEngine.PointEffector2D::set_forceMagnitude");

		// Token: 0x0400029A RID: 666
		private static readonly PointEffector2D.get_forceVariationDelegate get_forceVariationDelegateField = IL2CPP.ResolveICall<PointEffector2D.get_forceVariationDelegate>("UnityEngine.PointEffector2D::get_forceVariation");

		// Token: 0x0400029B RID: 667
		private static readonly PointEffector2D.set_forceVariationDelegate set_forceVariationDelegateField = IL2CPP.ResolveICall<PointEffector2D.set_forceVariationDelegate>("UnityEngine.PointEffector2D::set_forceVariation");

		// Token: 0x0400029C RID: 668
		private static readonly PointEffector2D.get_distanceScaleDelegate get_distanceScaleDelegateField = IL2CPP.ResolveICall<PointEffector2D.get_distanceScaleDelegate>("UnityEngine.PointEffector2D::get_distanceScale");

		// Token: 0x0400029D RID: 669
		private static readonly PointEffector2D.set_distanceScaleDelegate set_distanceScaleDelegateField = IL2CPP.ResolveICall<PointEffector2D.set_distanceScaleDelegate>("UnityEngine.PointEffector2D::set_distanceScale");

		// Token: 0x0400029E RID: 670
		private static readonly PointEffector2D.get_dragDelegate get_dragDelegateField = IL2CPP.ResolveICall<PointEffector2D.get_dragDelegate>("UnityEngine.PointEffector2D::get_drag");

		// Token: 0x0400029F RID: 671
		private static readonly PointEffector2D.set_dragDelegate set_dragDelegateField = IL2CPP.ResolveICall<PointEffector2D.set_dragDelegate>("UnityEngine.PointEffector2D::set_drag");

		// Token: 0x040002A0 RID: 672
		private static readonly PointEffector2D.get_angularDragDelegate get_angularDragDelegateField = IL2CPP.ResolveICall<PointEffector2D.get_angularDragDelegate>("UnityEngine.PointEffector2D::get_angularDrag");

		// Token: 0x040002A1 RID: 673
		private static readonly PointEffector2D.set_angularDragDelegate set_angularDragDelegateField = IL2CPP.ResolveICall<PointEffector2D.set_angularDragDelegate>("UnityEngine.PointEffector2D::set_angularDrag");

		// Token: 0x040002A2 RID: 674
		private static readonly PointEffector2D.get_forceSourceDelegate get_forceSourceDelegateField = IL2CPP.ResolveICall<PointEffector2D.get_forceSourceDelegate>("UnityEngine.PointEffector2D::get_forceSource");

		// Token: 0x040002A3 RID: 675
		private static readonly PointEffector2D.set_forceSourceDelegate set_forceSourceDelegateField = IL2CPP.ResolveICall<PointEffector2D.set_forceSourceDelegate>("UnityEngine.PointEffector2D::set_forceSource");

		// Token: 0x040002A4 RID: 676
		private static readonly PointEffector2D.get_forceTargetDelegate get_forceTargetDelegateField = IL2CPP.ResolveICall<PointEffector2D.get_forceTargetDelegate>("UnityEngine.PointEffector2D::get_forceTarget");

		// Token: 0x040002A5 RID: 677
		private static readonly PointEffector2D.set_forceTargetDelegate set_forceTargetDelegateField = IL2CPP.ResolveICall<PointEffector2D.set_forceTargetDelegate>("UnityEngine.PointEffector2D::set_forceTarget");

		// Token: 0x040002A6 RID: 678
		private static readonly PointEffector2D.get_forceModeDelegate get_forceModeDelegateField = IL2CPP.ResolveICall<PointEffector2D.get_forceModeDelegate>("UnityEngine.PointEffector2D::get_forceMode");

		// Token: 0x040002A7 RID: 679
		private static readonly PointEffector2D.set_forceModeDelegate set_forceModeDelegateField = IL2CPP.ResolveICall<PointEffector2D.set_forceModeDelegate>("UnityEngine.PointEffector2D::set_forceMode");

		// Token: 0x020001E6 RID: 486
		// (Invoke) Token: 0x06000802 RID: 2050
		private delegate float get_forceMagnitudeDelegate(IntPtr @this);

		// Token: 0x020001E7 RID: 487
		// (Invoke) Token: 0x06000804 RID: 2052
		private delegate void set_forceMagnitudeDelegate(IntPtr @this, float value);

		// Token: 0x020001E8 RID: 488
		// (Invoke) Token: 0x06000806 RID: 2054
		private delegate float get_forceVariationDelegate(IntPtr @this);

		// Token: 0x020001E9 RID: 489
		// (Invoke) Token: 0x06000808 RID: 2056
		private delegate void set_forceVariationDelegate(IntPtr @this, float value);

		// Token: 0x020001EA RID: 490
		// (Invoke) Token: 0x0600080A RID: 2058
		private delegate float get_distanceScaleDelegate(IntPtr @this);

		// Token: 0x020001EB RID: 491
		// (Invoke) Token: 0x0600080C RID: 2060
		private delegate void set_distanceScaleDelegate(IntPtr @this, float value);

		// Token: 0x020001EC RID: 492
		// (Invoke) Token: 0x0600080E RID: 2062
		private delegate float get_dragDelegate(IntPtr @this);

		// Token: 0x020001ED RID: 493
		// (Invoke) Token: 0x06000810 RID: 2064
		private delegate void set_dragDelegate(IntPtr @this, float value);

		// Token: 0x020001EE RID: 494
		// (Invoke) Token: 0x06000812 RID: 2066
		private delegate float get_angularDragDelegate(IntPtr @this);

		// Token: 0x020001EF RID: 495
		// (Invoke) Token: 0x06000814 RID: 2068
		private delegate void set_angularDragDelegate(IntPtr @this, float value);

		// Token: 0x020001F0 RID: 496
		// (Invoke) Token: 0x06000816 RID: 2070
		private delegate EffectorSelection2D get_forceSourceDelegate(IntPtr @this);

		// Token: 0x020001F1 RID: 497
		// (Invoke) Token: 0x06000818 RID: 2072
		private delegate void set_forceSourceDelegate(IntPtr @this, EffectorSelection2D value);

		// Token: 0x020001F2 RID: 498
		// (Invoke) Token: 0x0600081A RID: 2074
		private delegate EffectorSelection2D get_forceTargetDelegate(IntPtr @this);

		// Token: 0x020001F3 RID: 499
		// (Invoke) Token: 0x0600081C RID: 2076
		private delegate void set_forceTargetDelegate(IntPtr @this, EffectorSelection2D value);

		// Token: 0x020001F4 RID: 500
		// (Invoke) Token: 0x0600081E RID: 2078
		private delegate EffectorForceMode2D get_forceModeDelegate(IntPtr @this);

		// Token: 0x020001F5 RID: 501
		// (Invoke) Token: 0x06000820 RID: 2080
		private delegate void set_forceModeDelegate(IntPtr @this, EffectorForceMode2D value);
	}
}
