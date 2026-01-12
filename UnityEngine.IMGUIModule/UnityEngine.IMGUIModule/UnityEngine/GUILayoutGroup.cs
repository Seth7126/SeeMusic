using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000071 RID: 113
	public class GUILayoutGroup : GUILayoutEntry
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x0001A0E8 File Offset: 0x000182E8
		public unsafe override int marginLeft
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutGroup.NativeMethodInfoPtr_get_marginLeft_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001A144 File Offset: 0x00018344
		public unsafe override int marginRight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutGroup.NativeMethodInfoPtr_get_marginRight_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0001A1A0 File Offset: 0x000183A0
		public unsafe override int marginTop
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutGroup.NativeMethodInfoPtr_get_marginTop_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001A1FC File Offset: 0x000183FC
		public unsafe override int marginBottom
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutGroup.NativeMethodInfoPtr_get_marginBottom_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001A258 File Offset: 0x00018458
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1089776, RefRangeEnd = 1089781, XrefRangeStart = 1089761, XrefRangeEnd = 1089776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUILayoutGroup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001A2A4 File Offset: 0x000184A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089781, XrefRangeEnd = 1089788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyOptions(Il2CppReferenceArray<GUILayoutOption> options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutGroup.NativeMethodInfoPtr_ApplyOptions_Public_Virtual_Void_Il2CppReferenceArray_1_GUILayoutOption_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001A308 File Offset: 0x00018508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089788, XrefRangeEnd = 1089799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyStyleSettings(GUIStyle style)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(style);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutGroup.NativeMethodInfoPtr_ApplyStyleSettings_Protected_Virtual_Void_GUIStyle_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001A36C File Offset: 0x0001856C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1089799, RefRangeEnd = 1089806, XrefRangeStart = 1089799, XrefRangeEnd = 1089799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetCursor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutGroup.NativeMethodInfoPtr_ResetCursor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001A3B0 File Offset: 0x000185B0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1089814, RefRangeEnd = 1089819, XrefRangeStart = 1089806, XrefRangeEnd = 1089814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GUILayoutEntry GetNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutGroup.NativeMethodInfoPtr_GetNext_Public_GUILayoutEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutEntry>(intPtr3) : null;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001A408 File Offset: 0x00018608
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1089819, XrefRangeEnd = 1089873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect GetLast()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutGroup.NativeMethodInfoPtr_GetLast_Public_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001A458 File Offset: 0x00018658
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1089878, RefRangeEnd = 1089882, XrefRangeStart = 1089873, XrefRangeEnd = 1089878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(GUILayoutEntry e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutGroup.NativeMethodInfoPtr_Add_Public_Void_GUILayoutEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001A4B4 File Offset: 0x000186B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1089929, RefRangeEnd = 1089930, XrefRangeStart = 1089882, XrefRangeEnd = 1089929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CalcWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutGroup.NativeMethodInfoPtr_CalcWidth_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001A504 File Offset: 0x00018704
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1089995, RefRangeEnd = 1089997, XrefRangeStart = 1089930, XrefRangeEnd = 1089995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetHorizontal(float x, float width)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutGroup.NativeMethodInfoPtr_SetHorizontal_Public_Virtual_Void_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001A578 File Offset: 0x00018778
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090042, RefRangeEnd = 1090043, XrefRangeStart = 1089997, XrefRangeEnd = 1090042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CalcHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutGroup.NativeMethodInfoPtr_CalcHeight_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001A5C8 File Offset: 0x000187C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1090084, RefRangeEnd = 1090085, XrefRangeStart = 1090043, XrefRangeEnd = 1090084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetVertical(float y, float height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref y;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutGroup.NativeMethodInfoPtr_SetVertical_Public_Virtual_Void_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0001A63C File Offset: 0x0001883C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1090085, XrefRangeEnd = 1090144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GUILayoutGroup.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001A694 File Offset: 0x00018894
		// Note: this type is marked as 'beforefieldinit'.
		static GUILayoutGroup()
		{
			Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUILayoutGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr);
			GUILayoutGroup.NativeFieldInfoPtr_entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "entries");
			GUILayoutGroup.NativeFieldInfoPtr_isVertical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "isVertical");
			GUILayoutGroup.NativeFieldInfoPtr_resetCoords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "resetCoords");
			GUILayoutGroup.NativeFieldInfoPtr_spacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "spacing");
			GUILayoutGroup.NativeFieldInfoPtr_sameSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "sameSize");
			GUILayoutGroup.NativeFieldInfoPtr_isWindow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "isWindow");
			GUILayoutGroup.NativeFieldInfoPtr_windowID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "windowID");
			GUILayoutGroup.NativeFieldInfoPtr_m_Cursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_Cursor");
			GUILayoutGroup.NativeFieldInfoPtr_m_StretchableCountX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_StretchableCountX");
			GUILayoutGroup.NativeFieldInfoPtr_m_StretchableCountY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_StretchableCountY");
			GUILayoutGroup.NativeFieldInfoPtr_m_UserSpecifiedWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_UserSpecifiedWidth");
			GUILayoutGroup.NativeFieldInfoPtr_m_UserSpecifiedHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_UserSpecifiedHeight");
			GUILayoutGroup.NativeFieldInfoPtr_m_ChildMinWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_ChildMinWidth");
			GUILayoutGroup.NativeFieldInfoPtr_m_ChildMaxWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_ChildMaxWidth");
			GUILayoutGroup.NativeFieldInfoPtr_m_ChildMinHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_ChildMinHeight");
			GUILayoutGroup.NativeFieldInfoPtr_m_ChildMaxHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_ChildMaxHeight");
			GUILayoutGroup.NativeFieldInfoPtr_m_MarginLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_MarginLeft");
			GUILayoutGroup.NativeFieldInfoPtr_m_MarginRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_MarginRight");
			GUILayoutGroup.NativeFieldInfoPtr_m_MarginTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_MarginTop");
			GUILayoutGroup.NativeFieldInfoPtr_m_MarginBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "m_MarginBottom");
			GUILayoutGroup.NativeFieldInfoPtr_none = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, "none");
			GUILayoutGroup.NativeMethodInfoPtr_get_marginLeft_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663864);
			GUILayoutGroup.NativeMethodInfoPtr_get_marginRight_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663865);
			GUILayoutGroup.NativeMethodInfoPtr_get_marginTop_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663866);
			GUILayoutGroup.NativeMethodInfoPtr_get_marginBottom_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663867);
			GUILayoutGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663868);
			GUILayoutGroup.NativeMethodInfoPtr_ApplyOptions_Public_Virtual_Void_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663869);
			GUILayoutGroup.NativeMethodInfoPtr_ApplyStyleSettings_Protected_Virtual_Void_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663870);
			GUILayoutGroup.NativeMethodInfoPtr_ResetCursor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663871);
			GUILayoutGroup.NativeMethodInfoPtr_GetNext_Public_GUILayoutEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663872);
			GUILayoutGroup.NativeMethodInfoPtr_GetLast_Public_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663873);
			GUILayoutGroup.NativeMethodInfoPtr_Add_Public_Void_GUILayoutEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663874);
			GUILayoutGroup.NativeMethodInfoPtr_CalcWidth_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663875);
			GUILayoutGroup.NativeMethodInfoPtr_SetHorizontal_Public_Virtual_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663876);
			GUILayoutGroup.NativeMethodInfoPtr_CalcHeight_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663877);
			GUILayoutGroup.NativeMethodInfoPtr_SetVertical_Public_Virtual_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663878);
			GUILayoutGroup.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutGroup>.NativeClassPtr, 100663879);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00019C5C File Offset: 0x00017E5C
		public GUILayoutGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0001A9A8 File Offset: 0x00018BA8
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0001A9DC File Offset: 0x00018BDC
		public unsafe List<GUILayoutEntry> entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_entries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GUILayoutEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0001AA04 File Offset: 0x00018C04
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0001AA2C File Offset: 0x00018C2C
		public unsafe bool isVertical
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_isVertical);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_isVertical)) = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0001AA50 File Offset: 0x00018C50
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x0001AA78 File Offset: 0x00018C78
		public unsafe bool resetCoords
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_resetCoords);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_resetCoords)) = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001AA9C File Offset: 0x00018C9C
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0001AAC4 File Offset: 0x00018CC4
		public unsafe float spacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_spacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_spacing)) = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x0001AAE8 File Offset: 0x00018CE8
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0001AB10 File Offset: 0x00018D10
		public unsafe bool sameSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_sameSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_sameSize)) = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x0001AB34 File Offset: 0x00018D34
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x0001AB5C File Offset: 0x00018D5C
		public unsafe bool isWindow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_isWindow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_isWindow)) = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0001AB80 File Offset: 0x00018D80
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x0001ABA8 File Offset: 0x00018DA8
		public unsafe int windowID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_windowID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_windowID)) = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0001ABCC File Offset: 0x00018DCC
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x0001ABF4 File Offset: 0x00018DF4
		public unsafe int m_Cursor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_Cursor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_Cursor)) = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0001AC18 File Offset: 0x00018E18
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x0001AC40 File Offset: 0x00018E40
		public unsafe int m_StretchableCountX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_StretchableCountX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_StretchableCountX)) = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0001AC64 File Offset: 0x00018E64
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x0001AC8C File Offset: 0x00018E8C
		public unsafe int m_StretchableCountY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_StretchableCountY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_StretchableCountY)) = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0001ACB0 File Offset: 0x00018EB0
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x0001ACD8 File Offset: 0x00018ED8
		public unsafe bool m_UserSpecifiedWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_UserSpecifiedWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_UserSpecifiedWidth)) = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0001ACFC File Offset: 0x00018EFC
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x0001AD24 File Offset: 0x00018F24
		public unsafe bool m_UserSpecifiedHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_UserSpecifiedHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_UserSpecifiedHeight)) = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0001AD48 File Offset: 0x00018F48
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x0001AD70 File Offset: 0x00018F70
		public unsafe float m_ChildMinWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_ChildMinWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_ChildMinWidth)) = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0001AD94 File Offset: 0x00018F94
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x0001ADBC File Offset: 0x00018FBC
		public unsafe float m_ChildMaxWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_ChildMaxWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_ChildMaxWidth)) = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0001ADE0 File Offset: 0x00018FE0
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x0001AE08 File Offset: 0x00019008
		public unsafe float m_ChildMinHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_ChildMinHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_ChildMinHeight)) = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0001AE2C File Offset: 0x0001902C
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x0001AE54 File Offset: 0x00019054
		public unsafe float m_ChildMaxHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_ChildMaxHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_ChildMaxHeight)) = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0001AE78 File Offset: 0x00019078
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x0001AEA0 File Offset: 0x000190A0
		public unsafe int m_MarginLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_MarginLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_MarginLeft)) = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0001AEC4 File Offset: 0x000190C4
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x0001AEEC File Offset: 0x000190EC
		public unsafe int m_MarginRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_MarginRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_MarginRight)) = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0001AF10 File Offset: 0x00019110
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x0001AF38 File Offset: 0x00019138
		public unsafe int m_MarginTop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_MarginTop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_MarginTop)) = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0001AF5C File Offset: 0x0001915C
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x0001AF84 File Offset: 0x00019184
		public unsafe int m_MarginBottom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_MarginBottom);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutGroup.NativeFieldInfoPtr_m_MarginBottom)) = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0001AFA8 File Offset: 0x000191A8
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x0001AFD3 File Offset: 0x000191D3
		public unsafe static GUILayoutEntry none
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUILayoutGroup.NativeFieldInfoPtr_none, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUILayoutEntry>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUILayoutGroup.NativeFieldInfoPtr_none, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00003D16 File Offset: 0x00001F16
		public Rect PeekNext()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeFieldInfoPtr_entries;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeFieldInfoPtr_isVertical;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeFieldInfoPtr_resetCoords;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeFieldInfoPtr_spacing;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeFieldInfoPtr_sameSize;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeFieldInfoPtr_isWindow;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeFieldInfoPtr_windowID;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeFieldInfoPtr_m_Cursor;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeFieldInfoPtr_m_StretchableCountX;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeFieldInfoPtr_m_StretchableCountY;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeFieldInfoPtr_m_UserSpecifiedWidth;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeFieldInfoPtr_m_UserSpecifiedHeight;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildMinWidth;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildMaxWidth;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildMinHeight;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildMaxHeight;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeFieldInfoPtr_m_MarginLeft;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeFieldInfoPtr_m_MarginRight;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeFieldInfoPtr_m_MarginTop;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeFieldInfoPtr_m_MarginBottom;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeFieldInfoPtr_none;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_get_marginLeft_Public_Virtual_get_Int32_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_get_marginRight_Public_Virtual_get_Int32_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_get_marginTop_Public_Virtual_get_Int32_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_get_marginBottom_Public_Virtual_get_Int32_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_ApplyOptions_Public_Virtual_Void_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleSettings_Protected_Virtual_Void_GUIStyle_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_ResetCursor_Public_Void_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_GetNext_Public_GUILayoutEntry_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_GetLast_Public_Rect_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_GUILayoutEntry_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeMethodInfoPtr_CalcWidth_Public_Virtual_Void_0;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr_SetHorizontal_Public_Virtual_Void_Single_Single_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_CalcHeight_Public_Virtual_Void_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_SetVertical_Public_Virtual_Void_Single_Single_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
