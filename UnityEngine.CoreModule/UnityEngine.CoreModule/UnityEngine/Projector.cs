using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000B2A RID: 2858
	public sealed class Projector : Behaviour
	{
		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x060038BC RID: 14524 RVA: 0x000B14B4 File Offset: 0x000AF6B4
		// (set) Token: 0x060038BE RID: 14526 RVA: 0x000B15C5 File Offset: 0x000AF7C5
		public float nearClipPlane
		{
			get
			{
				return Projector.get_nearClipPlaneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Projector.set_nearClipPlaneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x060038BF RID: 14527 RVA: 0x000B15DB File Offset: 0x000AF7DB
		// (set) Token: 0x060038C0 RID: 14528 RVA: 0x000B15ED File Offset: 0x000AF7ED
		public float farClipPlane
		{
			get
			{
				return Projector.get_farClipPlaneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Projector.set_farClipPlaneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060038C1 RID: 14529 RVA: 0x000B1603 File Offset: 0x000AF803
		// (set) Token: 0x060038C2 RID: 14530 RVA: 0x000B1615 File Offset: 0x000AF815
		public float fieldOfView
		{
			get
			{
				return Projector.get_fieldOfViewDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Projector.set_fieldOfViewDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060038C3 RID: 14531 RVA: 0x000B162B File Offset: 0x000AF82B
		// (set) Token: 0x060038C4 RID: 14532 RVA: 0x000B163D File Offset: 0x000AF83D
		public float aspectRatio
		{
			get
			{
				return Projector.get_aspectRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Projector.set_aspectRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060038C5 RID: 14533 RVA: 0x000B1653 File Offset: 0x000AF853
		// (set) Token: 0x060038C6 RID: 14534 RVA: 0x000B1665 File Offset: 0x000AF865
		public bool orthographic
		{
			get
			{
				return Projector.get_orthographicDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Projector.set_orthographicDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060038C7 RID: 14535 RVA: 0x000B167B File Offset: 0x000AF87B
		// (set) Token: 0x060038C8 RID: 14536 RVA: 0x000B168D File Offset: 0x000AF88D
		public float orthographicSize
		{
			get
			{
				return Projector.get_orthographicSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Projector.set_orthographicSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060038C9 RID: 14537 RVA: 0x000B16A3 File Offset: 0x000AF8A3
		// (set) Token: 0x060038CA RID: 14538 RVA: 0x000B16B5 File Offset: 0x000AF8B5
		public int ignoreLayers
		{
			get
			{
				return Projector.get_ignoreLayersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Projector.set_ignoreLayersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060038CB RID: 14539 RVA: 0x000B16CC File Offset: 0x000AF8CC
		// (set) Token: 0x060038CC RID: 14540 RVA: 0x000B1701 File Offset: 0x000AF901
		public Material material
		{
			get
			{
				IntPtr intPtr = Projector.get_materialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				Projector.set_materialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040024EB RID: 9451
		private static readonly Projector.get_nearClipPlaneDelegate get_nearClipPlaneDelegateField = IL2CPP.ResolveICall<Projector.get_nearClipPlaneDelegate>("UnityEngine.Projector::get_nearClipPlane");

		// Token: 0x040024EC RID: 9452
		private static readonly Projector.set_nearClipPlaneDelegate set_nearClipPlaneDelegateField = IL2CPP.ResolveICall<Projector.set_nearClipPlaneDelegate>("UnityEngine.Projector::set_nearClipPlane");

		// Token: 0x040024ED RID: 9453
		private static readonly Projector.get_farClipPlaneDelegate get_farClipPlaneDelegateField = IL2CPP.ResolveICall<Projector.get_farClipPlaneDelegate>("UnityEngine.Projector::get_farClipPlane");

		// Token: 0x040024EE RID: 9454
		private static readonly Projector.set_farClipPlaneDelegate set_farClipPlaneDelegateField = IL2CPP.ResolveICall<Projector.set_farClipPlaneDelegate>("UnityEngine.Projector::set_farClipPlane");

		// Token: 0x040024EF RID: 9455
		private static readonly Projector.get_fieldOfViewDelegate get_fieldOfViewDelegateField = IL2CPP.ResolveICall<Projector.get_fieldOfViewDelegate>("UnityEngine.Projector::get_fieldOfView");

		// Token: 0x040024F0 RID: 9456
		private static readonly Projector.set_fieldOfViewDelegate set_fieldOfViewDelegateField = IL2CPP.ResolveICall<Projector.set_fieldOfViewDelegate>("UnityEngine.Projector::set_fieldOfView");

		// Token: 0x040024F1 RID: 9457
		private static readonly Projector.get_aspectRatioDelegate get_aspectRatioDelegateField = IL2CPP.ResolveICall<Projector.get_aspectRatioDelegate>("UnityEngine.Projector::get_aspectRatio");

		// Token: 0x040024F2 RID: 9458
		private static readonly Projector.set_aspectRatioDelegate set_aspectRatioDelegateField = IL2CPP.ResolveICall<Projector.set_aspectRatioDelegate>("UnityEngine.Projector::set_aspectRatio");

		// Token: 0x040024F3 RID: 9459
		private static readonly Projector.get_orthographicDelegate get_orthographicDelegateField = IL2CPP.ResolveICall<Projector.get_orthographicDelegate>("UnityEngine.Projector::get_orthographic");

		// Token: 0x040024F4 RID: 9460
		private static readonly Projector.set_orthographicDelegate set_orthographicDelegateField = IL2CPP.ResolveICall<Projector.set_orthographicDelegate>("UnityEngine.Projector::set_orthographic");

		// Token: 0x040024F5 RID: 9461
		private static readonly Projector.get_orthographicSizeDelegate get_orthographicSizeDelegateField = IL2CPP.ResolveICall<Projector.get_orthographicSizeDelegate>("UnityEngine.Projector::get_orthographicSize");

		// Token: 0x040024F6 RID: 9462
		private static readonly Projector.set_orthographicSizeDelegate set_orthographicSizeDelegateField = IL2CPP.ResolveICall<Projector.set_orthographicSizeDelegate>("UnityEngine.Projector::set_orthographicSize");

		// Token: 0x040024F7 RID: 9463
		private static readonly Projector.get_ignoreLayersDelegate get_ignoreLayersDelegateField = IL2CPP.ResolveICall<Projector.get_ignoreLayersDelegate>("UnityEngine.Projector::get_ignoreLayers");

		// Token: 0x040024F8 RID: 9464
		private static readonly Projector.set_ignoreLayersDelegate set_ignoreLayersDelegateField = IL2CPP.ResolveICall<Projector.set_ignoreLayersDelegate>("UnityEngine.Projector::set_ignoreLayers");

		// Token: 0x040024F9 RID: 9465
		private static readonly Projector.get_materialDelegate get_materialDelegateField = IL2CPP.ResolveICall<Projector.get_materialDelegate>("UnityEngine.Projector::get_material");

		// Token: 0x040024FA RID: 9466
		private static readonly Projector.set_materialDelegate set_materialDelegateField = IL2CPP.ResolveICall<Projector.set_materialDelegate>("UnityEngine.Projector::set_material");

		// Token: 0x02000B2B RID: 2859
		// (Invoke) Token: 0x060038CE RID: 14542
		private delegate float get_nearClipPlaneDelegate(IntPtr @this);

		// Token: 0x02000B2C RID: 2860
		// (Invoke) Token: 0x060038D0 RID: 14544
		private delegate void set_nearClipPlaneDelegate(IntPtr @this, float value);

		// Token: 0x02000B2D RID: 2861
		// (Invoke) Token: 0x060038D2 RID: 14546
		private delegate float get_farClipPlaneDelegate(IntPtr @this);

		// Token: 0x02000B2E RID: 2862
		// (Invoke) Token: 0x060038D4 RID: 14548
		private delegate void set_farClipPlaneDelegate(IntPtr @this, float value);

		// Token: 0x02000B2F RID: 2863
		// (Invoke) Token: 0x060038D6 RID: 14550
		private delegate float get_fieldOfViewDelegate(IntPtr @this);

		// Token: 0x02000B30 RID: 2864
		// (Invoke) Token: 0x060038D8 RID: 14552
		private delegate void set_fieldOfViewDelegate(IntPtr @this, float value);

		// Token: 0x02000B31 RID: 2865
		// (Invoke) Token: 0x060038DA RID: 14554
		private delegate float get_aspectRatioDelegate(IntPtr @this);

		// Token: 0x02000B32 RID: 2866
		// (Invoke) Token: 0x060038DC RID: 14556
		private delegate void set_aspectRatioDelegate(IntPtr @this, float value);

		// Token: 0x02000B33 RID: 2867
		// (Invoke) Token: 0x060038DE RID: 14558
		private delegate bool get_orthographicDelegate(IntPtr @this);

		// Token: 0x02000B34 RID: 2868
		// (Invoke) Token: 0x060038E0 RID: 14560
		private delegate void set_orthographicDelegate(IntPtr @this, bool value);

		// Token: 0x02000B35 RID: 2869
		// (Invoke) Token: 0x060038E2 RID: 14562
		private delegate float get_orthographicSizeDelegate(IntPtr @this);

		// Token: 0x02000B36 RID: 2870
		// (Invoke) Token: 0x060038E4 RID: 14564
		private delegate void set_orthographicSizeDelegate(IntPtr @this, float value);

		// Token: 0x02000B37 RID: 2871
		// (Invoke) Token: 0x060038E6 RID: 14566
		private delegate int get_ignoreLayersDelegate(IntPtr @this);

		// Token: 0x02000B38 RID: 2872
		// (Invoke) Token: 0x060038E8 RID: 14568
		private delegate void set_ignoreLayersDelegate(IntPtr @this, int value);

		// Token: 0x02000B39 RID: 2873
		// (Invoke) Token: 0x060038EA RID: 14570
		private delegate IntPtr get_materialDelegate(IntPtr @this);

		// Token: 0x02000B3A RID: 2874
		// (Invoke) Token: 0x060038EC RID: 14572
		private delegate void set_materialDelegate(IntPtr @this, IntPtr value);
	}
}
