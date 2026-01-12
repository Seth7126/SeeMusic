using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020001C7 RID: 455
	public class AreaEffector2D : Effector2D
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0000D8DA File Offset: 0x0000BADA
		// (set) Token: 0x0600079C RID: 1948 RVA: 0x0000D9CB File Offset: 0x0000BBCB
		public float forceAngle
		{
			get
			{
				return AreaEffector2D.get_forceAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AreaEffector2D.set_forceAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x0000D9E1 File Offset: 0x0000BBE1
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x0000D9F3 File Offset: 0x0000BBF3
		public bool useGlobalAngle
		{
			get
			{
				return AreaEffector2D.get_useGlobalAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AreaEffector2D.set_useGlobalAngleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x0000DA09 File Offset: 0x0000BC09
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x0000DA1B File Offset: 0x0000BC1B
		public float forceMagnitude
		{
			get
			{
				return AreaEffector2D.get_forceMagnitudeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AreaEffector2D.set_forceMagnitudeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x0000DA31 File Offset: 0x0000BC31
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x0000DA43 File Offset: 0x0000BC43
		public float forceVariation
		{
			get
			{
				return AreaEffector2D.get_forceVariationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AreaEffector2D.set_forceVariationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x0000DA59 File Offset: 0x0000BC59
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x0000DA6B File Offset: 0x0000BC6B
		public float drag
		{
			get
			{
				return AreaEffector2D.get_dragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AreaEffector2D.set_dragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0000DA81 File Offset: 0x0000BC81
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x0000DA93 File Offset: 0x0000BC93
		public float angularDrag
		{
			get
			{
				return AreaEffector2D.get_angularDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AreaEffector2D.set_angularDragDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x0000DAA9 File Offset: 0x0000BCA9
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x0000DABB File Offset: 0x0000BCBB
		public EffectorSelection2D forceTarget
		{
			get
			{
				return AreaEffector2D.get_forceTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AreaEffector2D.set_forceTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0400027C RID: 636
		private static readonly AreaEffector2D.get_forceAngleDelegate get_forceAngleDelegateField = IL2CPP.ResolveICall<AreaEffector2D.get_forceAngleDelegate>("UnityEngine.AreaEffector2D::get_forceAngle");

		// Token: 0x0400027D RID: 637
		private static readonly AreaEffector2D.set_forceAngleDelegate set_forceAngleDelegateField = IL2CPP.ResolveICall<AreaEffector2D.set_forceAngleDelegate>("UnityEngine.AreaEffector2D::set_forceAngle");

		// Token: 0x0400027E RID: 638
		private static readonly AreaEffector2D.get_useGlobalAngleDelegate get_useGlobalAngleDelegateField = IL2CPP.ResolveICall<AreaEffector2D.get_useGlobalAngleDelegate>("UnityEngine.AreaEffector2D::get_useGlobalAngle");

		// Token: 0x0400027F RID: 639
		private static readonly AreaEffector2D.set_useGlobalAngleDelegate set_useGlobalAngleDelegateField = IL2CPP.ResolveICall<AreaEffector2D.set_useGlobalAngleDelegate>("UnityEngine.AreaEffector2D::set_useGlobalAngle");

		// Token: 0x04000280 RID: 640
		private static readonly AreaEffector2D.get_forceMagnitudeDelegate get_forceMagnitudeDelegateField = IL2CPP.ResolveICall<AreaEffector2D.get_forceMagnitudeDelegate>("UnityEngine.AreaEffector2D::get_forceMagnitude");

		// Token: 0x04000281 RID: 641
		private static readonly AreaEffector2D.set_forceMagnitudeDelegate set_forceMagnitudeDelegateField = IL2CPP.ResolveICall<AreaEffector2D.set_forceMagnitudeDelegate>("UnityEngine.AreaEffector2D::set_forceMagnitude");

		// Token: 0x04000282 RID: 642
		private static readonly AreaEffector2D.get_forceVariationDelegate get_forceVariationDelegateField = IL2CPP.ResolveICall<AreaEffector2D.get_forceVariationDelegate>("UnityEngine.AreaEffector2D::get_forceVariation");

		// Token: 0x04000283 RID: 643
		private static readonly AreaEffector2D.set_forceVariationDelegate set_forceVariationDelegateField = IL2CPP.ResolveICall<AreaEffector2D.set_forceVariationDelegate>("UnityEngine.AreaEffector2D::set_forceVariation");

		// Token: 0x04000284 RID: 644
		private static readonly AreaEffector2D.get_dragDelegate get_dragDelegateField = IL2CPP.ResolveICall<AreaEffector2D.get_dragDelegate>("UnityEngine.AreaEffector2D::get_drag");

		// Token: 0x04000285 RID: 645
		private static readonly AreaEffector2D.set_dragDelegate set_dragDelegateField = IL2CPP.ResolveICall<AreaEffector2D.set_dragDelegate>("UnityEngine.AreaEffector2D::set_drag");

		// Token: 0x04000286 RID: 646
		private static readonly AreaEffector2D.get_angularDragDelegate get_angularDragDelegateField = IL2CPP.ResolveICall<AreaEffector2D.get_angularDragDelegate>("UnityEngine.AreaEffector2D::get_angularDrag");

		// Token: 0x04000287 RID: 647
		private static readonly AreaEffector2D.set_angularDragDelegate set_angularDragDelegateField = IL2CPP.ResolveICall<AreaEffector2D.set_angularDragDelegate>("UnityEngine.AreaEffector2D::set_angularDrag");

		// Token: 0x04000288 RID: 648
		private static readonly AreaEffector2D.get_forceTargetDelegate get_forceTargetDelegateField = IL2CPP.ResolveICall<AreaEffector2D.get_forceTargetDelegate>("UnityEngine.AreaEffector2D::get_forceTarget");

		// Token: 0x04000289 RID: 649
		private static readonly AreaEffector2D.set_forceTargetDelegate set_forceTargetDelegateField = IL2CPP.ResolveICall<AreaEffector2D.set_forceTargetDelegate>("UnityEngine.AreaEffector2D::set_forceTarget");

		// Token: 0x020001C8 RID: 456
		// (Invoke) Token: 0x060007AA RID: 1962
		private delegate float get_forceAngleDelegate(IntPtr @this);

		// Token: 0x020001C9 RID: 457
		// (Invoke) Token: 0x060007AC RID: 1964
		private delegate void set_forceAngleDelegate(IntPtr @this, float value);

		// Token: 0x020001CA RID: 458
		// (Invoke) Token: 0x060007AE RID: 1966
		private delegate bool get_useGlobalAngleDelegate(IntPtr @this);

		// Token: 0x020001CB RID: 459
		// (Invoke) Token: 0x060007B0 RID: 1968
		private delegate void set_useGlobalAngleDelegate(IntPtr @this, bool value);

		// Token: 0x020001CC RID: 460
		// (Invoke) Token: 0x060007B2 RID: 1970
		private delegate float get_forceMagnitudeDelegate(IntPtr @this);

		// Token: 0x020001CD RID: 461
		// (Invoke) Token: 0x060007B4 RID: 1972
		private delegate void set_forceMagnitudeDelegate(IntPtr @this, float value);

		// Token: 0x020001CE RID: 462
		// (Invoke) Token: 0x060007B6 RID: 1974
		private delegate float get_forceVariationDelegate(IntPtr @this);

		// Token: 0x020001CF RID: 463
		// (Invoke) Token: 0x060007B8 RID: 1976
		private delegate void set_forceVariationDelegate(IntPtr @this, float value);

		// Token: 0x020001D0 RID: 464
		// (Invoke) Token: 0x060007BA RID: 1978
		private delegate float get_dragDelegate(IntPtr @this);

		// Token: 0x020001D1 RID: 465
		// (Invoke) Token: 0x060007BC RID: 1980
		private delegate void set_dragDelegate(IntPtr @this, float value);

		// Token: 0x020001D2 RID: 466
		// (Invoke) Token: 0x060007BE RID: 1982
		private delegate float get_angularDragDelegate(IntPtr @this);

		// Token: 0x020001D3 RID: 467
		// (Invoke) Token: 0x060007C0 RID: 1984
		private delegate void set_angularDragDelegate(IntPtr @this, float value);

		// Token: 0x020001D4 RID: 468
		// (Invoke) Token: 0x060007C2 RID: 1986
		private delegate EffectorSelection2D get_forceTargetDelegate(IntPtr @this);

		// Token: 0x020001D5 RID: 469
		// (Invoke) Token: 0x060007C4 RID: 1988
		private delegate void set_forceTargetDelegate(IntPtr @this, EffectorSelection2D value);
	}
}
