using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200003F RID: 63
	public class ContentSizeFitter : UIBehaviour
	{
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0001825C File Offset: 0x0001645C
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x000182AC File Offset: 0x000164AC
		public unsafe ContentSizeFitter.FitMode horizontalFit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentSizeFitter.NativeMethodInfoPtr_get_horizontalFit_Public_get_FitMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997120, XrefRangeEnd = 997124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentSizeFitter.NativeMethodInfoPtr_set_horizontalFit_Public_set_Void_FitMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00018300 File Offset: 0x00016500
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x00018350 File Offset: 0x00016550
		public unsafe ContentSizeFitter.FitMode verticalFit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentSizeFitter.NativeMethodInfoPtr_get_verticalFit_Public_get_FitMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997124, XrefRangeEnd = 997128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentSizeFitter.NativeMethodInfoPtr_set_verticalFit_Public_set_Void_FitMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x000183A4 File Offset: 0x000165A4
		public unsafe RectTransform rectTransform
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 997136, RefRangeEnd = 997144, XrefRangeStart = 997128, XrefRangeEnd = 997136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentSizeFitter.NativeMethodInfoPtr_get_rectTransform_Private_get_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x000183FC File Offset: 0x000165FC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 105474, RefRangeEnd = 105482, XrefRangeStart = 105474, XrefRangeEnd = 105482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContentSizeFitter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentSizeFitter.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00018448 File Offset: 0x00016648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997144, XrefRangeEnd = 997146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentSizeFitter.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00018498 File Offset: 0x00016698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997146, XrefRangeEnd = 997153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentSizeFitter.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x000184E8 File Offset: 0x000166E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997153, XrefRangeEnd = 997154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnRectTransformDimensionsChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentSizeFitter.NativeMethodInfoPtr_OnRectTransformDimensionsChange_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00018538 File Offset: 0x00016738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997154, XrefRangeEnd = 997167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSelfFittingAlongAxis(int axis)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref axis;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentSizeFitter.NativeMethodInfoPtr_HandleSelfFittingAlongAxis_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001858C File Offset: 0x0001678C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997167, XrefRangeEnd = 997176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetLayoutHorizontal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentSizeFitter.NativeMethodInfoPtr_SetLayoutHorizontal_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x000185DC File Offset: 0x000167DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997176, XrefRangeEnd = 997184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetLayoutVertical()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentSizeFitter.NativeMethodInfoPtr_SetLayoutVertical_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0001862C File Offset: 0x0001682C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 997189, RefRangeEnd = 997193, XrefRangeStart = 997184, XrefRangeEnd = 997189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDirty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentSizeFitter.NativeMethodInfoPtr_SetDirty_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00018670 File Offset: 0x00016870
		// Note: this type is marked as 'beforefieldinit'.
		static ContentSizeFitter()
		{
			Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "ContentSizeFitter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr);
			ContentSizeFitter.NativeFieldInfoPtr_m_HorizontalFit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, "m_HorizontalFit");
			ContentSizeFitter.NativeFieldInfoPtr_m_VerticalFit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, "m_VerticalFit");
			ContentSizeFitter.NativeFieldInfoPtr_m_Rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, "m_Rect");
			ContentSizeFitter.NativeFieldInfoPtr_m_Tracker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, "m_Tracker");
			ContentSizeFitter.NativeMethodInfoPtr_get_horizontalFit_Public_get_FitMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663921);
			ContentSizeFitter.NativeMethodInfoPtr_set_horizontalFit_Public_set_Void_FitMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663922);
			ContentSizeFitter.NativeMethodInfoPtr_get_verticalFit_Public_get_FitMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663923);
			ContentSizeFitter.NativeMethodInfoPtr_set_verticalFit_Public_set_Void_FitMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663924);
			ContentSizeFitter.NativeMethodInfoPtr_get_rectTransform_Private_get_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663925);
			ContentSizeFitter.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663926);
			ContentSizeFitter.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663927);
			ContentSizeFitter.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663928);
			ContentSizeFitter.NativeMethodInfoPtr_OnRectTransformDimensionsChange_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663929);
			ContentSizeFitter.NativeMethodInfoPtr_HandleSelfFittingAlongAxis_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663930);
			ContentSizeFitter.NativeMethodInfoPtr_SetLayoutHorizontal_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663931);
			ContentSizeFitter.NativeMethodInfoPtr_SetLayoutVertical_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663932);
			ContentSizeFitter.NativeMethodInfoPtr_SetDirty_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentSizeFitter>.NativeClassPtr, 100663933);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0000BF88 File Offset: 0x0000A188
		public ContentSizeFitter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x000187F4 File Offset: 0x000169F4
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x0001881C File Offset: 0x00016A1C
		public unsafe ContentSizeFitter.FitMode m_HorizontalFit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentSizeFitter.NativeFieldInfoPtr_m_HorizontalFit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentSizeFitter.NativeFieldInfoPtr_m_HorizontalFit)) = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00018840 File Offset: 0x00016A40
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x00018868 File Offset: 0x00016A68
		public unsafe ContentSizeFitter.FitMode m_VerticalFit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentSizeFitter.NativeFieldInfoPtr_m_VerticalFit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentSizeFitter.NativeFieldInfoPtr_m_VerticalFit)) = value;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0001888C File Offset: 0x00016A8C
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x000188C0 File Offset: 0x00016AC0
		public unsafe RectTransform m_Rect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentSizeFitter.NativeFieldInfoPtr_m_Rect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentSizeFitter.NativeFieldInfoPtr_m_Rect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x000188E8 File Offset: 0x00016AE8
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x00018910 File Offset: 0x00016B10
		public unsafe DrivenRectTransformTracker m_Tracker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentSizeFitter.NativeFieldInfoPtr_m_Tracker);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentSizeFitter.NativeFieldInfoPtr_m_Tracker)) = value;
			}
		}

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalFit;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeFieldInfoPtr_m_VerticalFit;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeFieldInfoPtr_m_Rect;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeFieldInfoPtr_m_Tracker;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_get_horizontalFit_Public_get_FitMode_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_set_horizontalFit_Public_set_Void_FitMode_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_get_verticalFit_Public_get_FitMode_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_set_verticalFit_Public_set_Void_FitMode_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr_get_rectTransform_Private_get_RectTransform_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_OnRectTransformDimensionsChange_Protected_Virtual_Void_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_HandleSelfFittingAlongAxis_Private_Void_Int32_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_SetLayoutHorizontal_Public_Virtual_New_Void_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_SetLayoutVertical_Public_Virtual_New_Void_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_SetDirty_Protected_Void_0;

		// Token: 0x02000040 RID: 64
		public enum FitMode
		{
			// Token: 0x040003C8 RID: 968
			Unconstrained,
			// Token: 0x040003C9 RID: 969
			MinSize,
			// Token: 0x040003CA RID: 970
			PreferredSize
		}
	}
}
