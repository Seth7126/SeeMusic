using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UI
{
	// Token: 0x02000046 RID: 70
	public class HorizontalOrVerticalLayoutGroup : LayoutGroup
	{
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x000194FC File Offset: 0x000176FC
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x0001954C File Offset: 0x0001774C
		public unsafe float spacing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_spacing_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 997300, RefRangeEnd = 997302, XrefRangeStart = 997297, XrefRangeEnd = 997300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_spacing_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x000195A0 File Offset: 0x000177A0
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x000195F0 File Offset: 0x000177F0
		public unsafe bool childForceExpandWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childForceExpandWidth_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 997305, RefRangeEnd = 997306, XrefRangeStart = 997302, XrefRangeEnd = 997305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childForceExpandWidth_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00019644 File Offset: 0x00017844
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x00019694 File Offset: 0x00017894
		public unsafe bool childForceExpandHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childForceExpandHeight_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 997309, RefRangeEnd = 997310, XrefRangeStart = 997306, XrefRangeEnd = 997309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childForceExpandHeight_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x000196E8 File Offset: 0x000178E8
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x00019738 File Offset: 0x00017938
		public unsafe bool childControlWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childControlWidth_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997310, XrefRangeEnd = 997313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childControlWidth_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0001978C File Offset: 0x0001798C
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x000197DC File Offset: 0x000179DC
		public unsafe bool childControlHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childControlHeight_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997313, XrefRangeEnd = 997316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childControlHeight_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00019830 File Offset: 0x00017A30
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00019880 File Offset: 0x00017A80
		public unsafe bool childScaleWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childScaleWidth_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997316, XrefRangeEnd = 997319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childScaleWidth_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x000198D4 File Offset: 0x00017AD4
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x00019924 File Offset: 0x00017B24
		public unsafe bool childScaleHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childScaleHeight_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997319, XrefRangeEnd = 997322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childScaleHeight_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00019978 File Offset: 0x00017B78
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x000199C8 File Offset: 0x00017BC8
		public unsafe bool reverseArrangement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_reverseArrangement_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997322, XrefRangeEnd = 997325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_reverseArrangement_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00019A1C File Offset: 0x00017C1C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 997354, RefRangeEnd = 997358, XrefRangeStart = 997325, XrefRangeEnd = 997354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CalcAlongAxis(int axis, bool isVertical)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref axis;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVertical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_CalcAlongAxis_Protected_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00019A84 File Offset: 0x00017C84
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 997431, RefRangeEnd = 997435, XrefRangeStart = 997358, XrefRangeEnd = 997431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetChildrenAlongAxis(int axis, bool isVertical)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref axis;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVertical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_SetChildrenAlongAxis_Protected_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00019AEC File Offset: 0x00017CEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997435, XrefRangeEnd = 997443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetChildSizes(RectTransform child, int axis, bool controlSize, bool childForceExpand, out float min, out float preferred, out float flexible)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controlSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref childForceExpand;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &min;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &preferred;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &flexible;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_GetChildSizes_Private_Void_RectTransform_Int32_Boolean_Boolean_byref_Single_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00019BBC File Offset: 0x00017DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HorizontalOrVerticalLayoutGroup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00019C08 File Offset: 0x00017E08
		// Note: this type is marked as 'beforefieldinit'.
		static HorizontalOrVerticalLayoutGroup()
		{
			Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "HorizontalOrVerticalLayoutGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr);
			HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_Spacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, "m_Spacing");
			HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildForceExpandWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, "m_ChildForceExpandWidth");
			HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildForceExpandHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, "m_ChildForceExpandHeight");
			HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildControlWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, "m_ChildControlWidth");
			HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildControlHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, "m_ChildControlHeight");
			HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildScaleWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, "m_ChildScaleWidth");
			HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildScaleHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, "m_ChildScaleHeight");
			HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ReverseArrangement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, "m_ReverseArrangement");
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_spacing_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663957);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_spacing_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663958);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childForceExpandWidth_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663959);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childForceExpandWidth_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663960);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childForceExpandHeight_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663961);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childForceExpandHeight_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663962);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childControlWidth_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663963);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childControlWidth_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663964);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childControlHeight_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663965);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childControlHeight_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663966);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childScaleWidth_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663967);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childScaleWidth_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663968);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_childScaleHeight_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663969);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_childScaleHeight_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663970);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_get_reverseArrangement_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663971);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_set_reverseArrangement_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663972);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_CalcAlongAxis_Protected_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663973);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_SetChildrenAlongAxis_Protected_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663974);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr_GetChildSizes_Private_Void_RectTransform_Int32_Boolean_Boolean_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663975);
			HorizontalOrVerticalLayoutGroup.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HorizontalOrVerticalLayoutGroup>.NativeClassPtr, 100663976);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x000190FC File Offset: 0x000172FC
		public HorizontalOrVerticalLayoutGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00019E68 File Offset: 0x00018068
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x00019E90 File Offset: 0x00018090
		public unsafe float m_Spacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_Spacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_Spacing)) = value;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00019EB4 File Offset: 0x000180B4
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x00019EDC File Offset: 0x000180DC
		public unsafe bool m_ChildForceExpandWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildForceExpandWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildForceExpandWidth)) = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x00019F00 File Offset: 0x00018100
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x00019F28 File Offset: 0x00018128
		public unsafe bool m_ChildForceExpandHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildForceExpandHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildForceExpandHeight)) = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x00019F4C File Offset: 0x0001814C
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x00019F74 File Offset: 0x00018174
		public unsafe bool m_ChildControlWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildControlWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildControlWidth)) = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x00019F98 File Offset: 0x00018198
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x00019FC0 File Offset: 0x000181C0
		public unsafe bool m_ChildControlHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildControlHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildControlHeight)) = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x00019FE4 File Offset: 0x000181E4
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0001A00C File Offset: 0x0001820C
		public unsafe bool m_ChildScaleWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildScaleWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildScaleWidth)) = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0001A030 File Offset: 0x00018230
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x0001A058 File Offset: 0x00018258
		public unsafe bool m_ChildScaleHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildScaleHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ChildScaleHeight)) = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0001A07C File Offset: 0x0001827C
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x0001A0A4 File Offset: 0x000182A4
		public unsafe bool m_ReverseArrangement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ReverseArrangement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HorizontalOrVerticalLayoutGroup.NativeFieldInfoPtr_m_ReverseArrangement)) = value;
			}
		}

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeFieldInfoPtr_m_Spacing;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildForceExpandWidth;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildForceExpandHeight;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildControlWidth;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildControlHeight;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildScaleWidth;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildScaleHeight;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeFieldInfoPtr_m_ReverseArrangement;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeMethodInfoPtr_get_spacing_Public_get_Single_0;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeMethodInfoPtr_set_spacing_Public_set_Void_Single_0;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeMethodInfoPtr_get_childForceExpandWidth_Public_get_Boolean_0;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeMethodInfoPtr_set_childForceExpandWidth_Public_set_Void_Boolean_0;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeMethodInfoPtr_get_childForceExpandHeight_Public_get_Boolean_0;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeMethodInfoPtr_set_childForceExpandHeight_Public_set_Void_Boolean_0;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeMethodInfoPtr_get_childControlWidth_Public_get_Boolean_0;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeMethodInfoPtr_set_childControlWidth_Public_set_Void_Boolean_0;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeMethodInfoPtr_get_childControlHeight_Public_get_Boolean_0;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeMethodInfoPtr_set_childControlHeight_Public_set_Void_Boolean_0;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeMethodInfoPtr_get_childScaleWidth_Public_get_Boolean_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeMethodInfoPtr_set_childScaleWidth_Public_set_Void_Boolean_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeMethodInfoPtr_get_childScaleHeight_Public_get_Boolean_0;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeMethodInfoPtr_set_childScaleHeight_Public_set_Void_Boolean_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeMethodInfoPtr_get_reverseArrangement_Public_get_Boolean_0;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeMethodInfoPtr_set_reverseArrangement_Public_set_Void_Boolean_0;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeMethodInfoPtr_CalcAlongAxis_Protected_Void_Int32_Boolean_0;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeMethodInfoPtr_SetChildrenAlongAxis_Protected_Void_Int32_Boolean_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeMethodInfoPtr_GetChildSizes_Private_Void_RectTransform_Int32_Boolean_Boolean_byref_Single_byref_Single_byref_Single_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
