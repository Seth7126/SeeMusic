using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x0200024D RID: 589
	public class UIRAtlasAllocator : Object
	{
		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06001DD6 RID: 7638 RVA: 0x0008CC14 File Offset: 0x0008AE14
		public unsafe int maxAtlasSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_get_maxAtlasSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06001DD7 RID: 7639 RVA: 0x0008CC64 File Offset: 0x0008AE64
		public unsafe int maxImageWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_get_maxImageWidth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06001DD8 RID: 7640 RVA: 0x0008CCB4 File Offset: 0x0008AEB4
		public unsafe int maxImageHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_get_maxImageHeight_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06001DD9 RID: 7641 RVA: 0x0008CD04 File Offset: 0x0008AF04
		// (set) Token: 0x06001DDA RID: 7642 RVA: 0x0008CD54 File Offset: 0x0008AF54
		public unsafe int virtualWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_get_virtualWidth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_set_virtualWidth_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06001DDB RID: 7643 RVA: 0x0008CDA8 File Offset: 0x0008AFA8
		// (set) Token: 0x06001DDC RID: 7644 RVA: 0x0008CDF8 File Offset: 0x0008AFF8
		public unsafe int virtualHeight
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_get_virtualHeight_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_set_virtualHeight_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06001DDD RID: 7645 RVA: 0x0008CE4C File Offset: 0x0008B04C
		// (set) Token: 0x06001DDE RID: 7646 RVA: 0x0008CE9C File Offset: 0x0008B09C
		public unsafe int physicalWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_get_physicalWidth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_set_physicalWidth_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06001DDF RID: 7647 RVA: 0x0008CEF0 File Offset: 0x0008B0F0
		// (set) Token: 0x06001DE0 RID: 7648 RVA: 0x0008CF40 File Offset: 0x0008B140
		public unsafe int physicalHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_get_physicalHeight_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_set_physicalHeight_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06001DE1 RID: 7649 RVA: 0x0008CF94 File Offset: 0x0008B194
		// (set) Token: 0x06001DE2 RID: 7650 RVA: 0x0008CFE4 File Offset: 0x0008B1E4
		public unsafe bool disposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x0008D038 File Offset: 0x0008B238
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 653339, RefRangeEnd = 653340, XrefRangeStart = 653335, XrefRangeEnd = 653339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x0008D07C File Offset: 0x0008B27C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653340, XrefRangeEnd = 653351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UIRAtlasAllocator.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x0008D0DC File Offset: 0x0008B2DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 653357, RefRangeEnd = 653358, XrefRangeStart = 653351, XrefRangeEnd = 653357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLog2OfNextPower(int n)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_GetLog2OfNextPower_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x0008D130 File Offset: 0x0008B330
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 653396, RefRangeEnd = 653398, XrefRangeStart = 653358, XrefRangeEnd = 653396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIRAtlasAllocator(int initialAtlasSize, int maxAtlasSize, int sidePadding = 1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialAtlasSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxAtlasSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sidePadding;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x0008D1B4 File Offset: 0x0008B3B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 653434, RefRangeEnd = 653436, XrefRangeStart = 653398, XrefRangeEnd = 653434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryAllocate(int width, int height, out RectInt location)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &location;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_TryAllocate_Public_Boolean_Int32_Int32_byref_RectInt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x0008D240 File Offset: 0x0008B440
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 653466, RefRangeEnd = 653467, XrefRangeStart = 653436, XrefRangeEnd = 653466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryPartitionArea(UIRAtlasAllocator.AreaNode areaNode, int rowIndex, int rowHeight, int minWidth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(areaNode);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rowIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rowHeight;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minWidth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_TryPartitionArea_Private_Boolean_AreaNode_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x0008D2E0 File Offset: 0x0008B4E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653467, XrefRangeEnd = 653476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildAreas()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.NativeMethodInfoPtr_BuildAreas_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x0008D324 File Offset: 0x0008B524
		// Note: this type is marked as 'beforefieldinit'.
		static UIRAtlasAllocator()
		{
			Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UIRAtlasAllocator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr);
			UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "<maxAtlasSize>k__BackingField");
			UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "<maxImageWidth>k__BackingField");
			UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "<maxImageHeight>k__BackingField");
			UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "<virtualWidth>k__BackingField");
			UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "<virtualHeight>k__BackingField");
			UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "<physicalWidth>k__BackingField");
			UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "<physicalHeight>k__BackingField");
			UIRAtlasAllocator.NativeFieldInfoPtr_m_FirstUnpartitionedArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "m_FirstUnpartitionedArea");
			UIRAtlasAllocator.NativeFieldInfoPtr_m_OpenRows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "m_OpenRows");
			UIRAtlasAllocator.NativeFieldInfoPtr_m_1SidePadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "m_1SidePadding");
			UIRAtlasAllocator.NativeFieldInfoPtr_m_2SidePadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "m_2SidePadding");
			UIRAtlasAllocator.NativeFieldInfoPtr_s_MarkerTryAllocate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "s_MarkerTryAllocate");
			UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "<disposed>k__BackingField");
			UIRAtlasAllocator.NativeMethodInfoPtr_get_maxAtlasSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666776);
			UIRAtlasAllocator.NativeMethodInfoPtr_get_maxImageWidth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666777);
			UIRAtlasAllocator.NativeMethodInfoPtr_get_maxImageHeight_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666778);
			UIRAtlasAllocator.NativeMethodInfoPtr_get_virtualWidth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666779);
			UIRAtlasAllocator.NativeMethodInfoPtr_set_virtualWidth_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666780);
			UIRAtlasAllocator.NativeMethodInfoPtr_get_virtualHeight_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666781);
			UIRAtlasAllocator.NativeMethodInfoPtr_set_virtualHeight_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666782);
			UIRAtlasAllocator.NativeMethodInfoPtr_get_physicalWidth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666783);
			UIRAtlasAllocator.NativeMethodInfoPtr_set_physicalWidth_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666784);
			UIRAtlasAllocator.NativeMethodInfoPtr_get_physicalHeight_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666785);
			UIRAtlasAllocator.NativeMethodInfoPtr_set_physicalHeight_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666786);
			UIRAtlasAllocator.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666787);
			UIRAtlasAllocator.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666788);
			UIRAtlasAllocator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666789);
			UIRAtlasAllocator.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666790);
			UIRAtlasAllocator.NativeMethodInfoPtr_GetLog2OfNextPower_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666791);
			UIRAtlasAllocator.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666792);
			UIRAtlasAllocator.NativeMethodInfoPtr_TryAllocate_Public_Boolean_Int32_Int32_byref_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666793);
			UIRAtlasAllocator.NativeMethodInfoPtr_TryPartitionArea_Private_Boolean_AreaNode_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666794);
			UIRAtlasAllocator.NativeMethodInfoPtr_BuildAreas_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, 100666795);
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x000022B4 File Offset: 0x000004B4
		public UIRAtlasAllocator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x0008D5E8 File Offset: 0x0008B7E8
		// (set) Token: 0x06001DED RID: 7661 RVA: 0x0008D610 File Offset: 0x0008B810
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x0008D634 File Offset: 0x0008B834
		// (set) Token: 0x06001DEF RID: 7663 RVA: 0x0008D65C File Offset: 0x0008B85C
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06001DF0 RID: 7664 RVA: 0x0008D680 File Offset: 0x0008B880
		// (set) Token: 0x06001DF1 RID: 7665 RVA: 0x0008D6A8 File Offset: 0x0008B8A8
		public unsafe int field_Private_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06001DF2 RID: 7666 RVA: 0x0008D6CC File Offset: 0x0008B8CC
		// (set) Token: 0x06001DF3 RID: 7667 RVA: 0x0008D6F4 File Offset: 0x0008B8F4
		public unsafe int field_Private_Int32_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x0008D718 File Offset: 0x0008B918
		// (set) Token: 0x06001DF5 RID: 7669 RVA: 0x0008D740 File Offset: 0x0008B940
		public unsafe int field_Private_Int32_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_4)) = value;
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x0008D764 File Offset: 0x0008B964
		// (set) Token: 0x06001DF7 RID: 7671 RVA: 0x0008D78C File Offset: 0x0008B98C
		public unsafe int field_Private_Int32_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_5)) = value;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x0008D7B0 File Offset: 0x0008B9B0
		// (set) Token: 0x06001DF9 RID: 7673 RVA: 0x0008D7D8 File Offset: 0x0008B9D8
		public unsafe int field_Private_Int32_6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_6);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Int32_6)) = value;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x0008D7FC File Offset: 0x0008B9FC
		// (set) Token: 0x06001DFB RID: 7675 RVA: 0x0008D830 File Offset: 0x0008BA30
		public unsafe UIRAtlasAllocator.AreaNode m_FirstUnpartitionedArea
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_m_FirstUnpartitionedArea);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIRAtlasAllocator.AreaNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_m_FirstUnpartitionedArea), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x0008D858 File Offset: 0x0008BA58
		// (set) Token: 0x06001DFD RID: 7677 RVA: 0x0008D88C File Offset: 0x0008BA8C
		public unsafe Il2CppReferenceArray<UIRAtlasAllocator.Row> m_OpenRows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_m_OpenRows);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<UIRAtlasAllocator.Row>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_m_OpenRows), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06001DFE RID: 7678 RVA: 0x0008D8B4 File Offset: 0x0008BAB4
		// (set) Token: 0x06001DFF RID: 7679 RVA: 0x0008D8DC File Offset: 0x0008BADC
		public unsafe int m_1SidePadding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_m_1SidePadding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_m_1SidePadding)) = value;
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06001E00 RID: 7680 RVA: 0x0008D900 File Offset: 0x0008BB00
		// (set) Token: 0x06001E01 RID: 7681 RVA: 0x0008D928 File Offset: 0x0008BB28
		public unsafe int m_2SidePadding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_m_2SidePadding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_m_2SidePadding)) = value;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06001E02 RID: 7682 RVA: 0x0008D94C File Offset: 0x0008BB4C
		// (set) Token: 0x06001E03 RID: 7683 RVA: 0x0008D96A File Offset: 0x0008BB6A
		public unsafe static ProfilerMarker s_MarkerTryAllocate
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(UIRAtlasAllocator.NativeFieldInfoPtr_s_MarkerTryAllocate, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIRAtlasAllocator.NativeFieldInfoPtr_s_MarkerTryAllocate, (void*)(&value));
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06001E04 RID: 7684 RVA: 0x0008D97C File Offset: 0x0008BB7C
		// (set) Token: 0x06001E05 RID: 7685 RVA: 0x0008D9A4 File Offset: 0x0008BBA4
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x0400147D RID: 5245
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400147E RID: 5246
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x0400147F RID: 5247
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x04001480 RID: 5248
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

		// Token: 0x04001481 RID: 5249
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_4;

		// Token: 0x04001482 RID: 5250
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_5;

		// Token: 0x04001483 RID: 5251
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_6;

		// Token: 0x04001484 RID: 5252
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstUnpartitionedArea;

		// Token: 0x04001485 RID: 5253
		private static readonly IntPtr NativeFieldInfoPtr_m_OpenRows;

		// Token: 0x04001486 RID: 5254
		private static readonly IntPtr NativeFieldInfoPtr_m_1SidePadding;

		// Token: 0x04001487 RID: 5255
		private static readonly IntPtr NativeFieldInfoPtr_m_2SidePadding;

		// Token: 0x04001488 RID: 5256
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerTryAllocate;

		// Token: 0x04001489 RID: 5257
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400148A RID: 5258
		private static readonly IntPtr NativeMethodInfoPtr_get_maxAtlasSize_Public_get_Int32_0;

		// Token: 0x0400148B RID: 5259
		private static readonly IntPtr NativeMethodInfoPtr_get_maxImageWidth_Public_get_Int32_0;

		// Token: 0x0400148C RID: 5260
		private static readonly IntPtr NativeMethodInfoPtr_get_maxImageHeight_Public_get_Int32_0;

		// Token: 0x0400148D RID: 5261
		private static readonly IntPtr NativeMethodInfoPtr_get_virtualWidth_Public_get_Int32_0;

		// Token: 0x0400148E RID: 5262
		private static readonly IntPtr NativeMethodInfoPtr_set_virtualWidth_Private_set_Void_Int32_0;

		// Token: 0x0400148F RID: 5263
		private static readonly IntPtr NativeMethodInfoPtr_get_virtualHeight_Public_get_Int32_0;

		// Token: 0x04001490 RID: 5264
		private static readonly IntPtr NativeMethodInfoPtr_set_virtualHeight_Private_set_Void_Int32_0;

		// Token: 0x04001491 RID: 5265
		private static readonly IntPtr NativeMethodInfoPtr_get_physicalWidth_Public_get_Int32_0;

		// Token: 0x04001492 RID: 5266
		private static readonly IntPtr NativeMethodInfoPtr_set_physicalWidth_Private_set_Void_Int32_0;

		// Token: 0x04001493 RID: 5267
		private static readonly IntPtr NativeMethodInfoPtr_get_physicalHeight_Public_get_Int32_0;

		// Token: 0x04001494 RID: 5268
		private static readonly IntPtr NativeMethodInfoPtr_set_physicalHeight_Private_set_Void_Int32_0;

		// Token: 0x04001495 RID: 5269
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

		// Token: 0x04001496 RID: 5270
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x04001497 RID: 5271
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001498 RID: 5272
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001499 RID: 5273
		private static readonly IntPtr NativeMethodInfoPtr_GetLog2OfNextPower_Private_Static_Int32_Int32_0;

		// Token: 0x0400149A RID: 5274
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x0400149B RID: 5275
		private static readonly IntPtr NativeMethodInfoPtr_TryAllocate_Public_Boolean_Int32_Int32_byref_RectInt_0;

		// Token: 0x0400149C RID: 5276
		private static readonly IntPtr NativeMethodInfoPtr_TryPartitionArea_Private_Boolean_AreaNode_Int32_Int32_Int32_0;

		// Token: 0x0400149D RID: 5277
		private static readonly IntPtr NativeMethodInfoPtr_BuildAreas_Private_Void_0;

		// Token: 0x0200024E RID: 590
		public class Row : Object
		{
			// Token: 0x17000919 RID: 2329
			// (get) Token: 0x06001E06 RID: 7686 RVA: 0x0008D9C8 File Offset: 0x0008BBC8
			// (set) Token: 0x06001E07 RID: 7687 RVA: 0x0008DA18 File Offset: 0x0008BC18
			public unsafe int offsetX
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.Row.NativeMethodInfoPtr_get_offsetX_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.Row.NativeMethodInfoPtr_set_offsetX_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700091A RID: 2330
			// (get) Token: 0x06001E08 RID: 7688 RVA: 0x0008DA6C File Offset: 0x0008BC6C
			// (set) Token: 0x06001E09 RID: 7689 RVA: 0x0008DABC File Offset: 0x0008BCBC
			public unsafe int offsetY
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.Row.NativeMethodInfoPtr_get_offsetY_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.Row.NativeMethodInfoPtr_set_offsetY_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700091B RID: 2331
			// (get) Token: 0x06001E0A RID: 7690 RVA: 0x0008DB10 File Offset: 0x0008BD10
			// (set) Token: 0x06001E0B RID: 7691 RVA: 0x0008DB60 File Offset: 0x0008BD60
			public unsafe int width
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.Row.NativeMethodInfoPtr_get_width_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.Row.NativeMethodInfoPtr_set_width_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700091C RID: 2332
			// (set) Token: 0x06001E0C RID: 7692 RVA: 0x0008DBB4 File Offset: 0x0008BDB4
			public unsafe int height
			{
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.Row.NativeMethodInfoPtr_set_height_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06001E0D RID: 7693 RVA: 0x0008DC08 File Offset: 0x0008BE08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653269, XrefRangeEnd = 653276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static UIRAtlasAllocator.Row Acquire(int offsetX, int offsetY, int width, int height)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref offsetX;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetY;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.Row.NativeMethodInfoPtr_Acquire_Public_Static_Row_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UIRAtlasAllocator.Row>(intPtr3) : null;
			}

			// Token: 0x06001E0E RID: 7694 RVA: 0x0008DC9C File Offset: 0x0008BE9C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 653283, RefRangeEnd = 653285, XrefRangeStart = 653276, XrefRangeEnd = 653283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Release()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.Row.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E0F RID: 7695 RVA: 0x0008DCE0 File Offset: 0x0008BEE0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Row()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.Row.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E10 RID: 7696 RVA: 0x0008DD2C File Offset: 0x0008BF2C
			// Note: this type is marked as 'beforefieldinit'.
			static Row()
			{
				Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "Row");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr);
				UIRAtlasAllocator.Row.NativeFieldInfoPtr_s_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, "s_Pool");
				UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, "<offsetX>k__BackingField");
				UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, "<offsetY>k__BackingField");
				UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, "<width>k__BackingField");
				UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, "<height>k__BackingField");
				UIRAtlasAllocator.Row.NativeFieldInfoPtr_Cursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, "Cursor");
				UIRAtlasAllocator.Row.NativeMethodInfoPtr_get_offsetX_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, 100666797);
				UIRAtlasAllocator.Row.NativeMethodInfoPtr_set_offsetX_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, 100666798);
				UIRAtlasAllocator.Row.NativeMethodInfoPtr_get_offsetY_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, 100666799);
				UIRAtlasAllocator.Row.NativeMethodInfoPtr_set_offsetY_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, 100666800);
				UIRAtlasAllocator.Row.NativeMethodInfoPtr_get_width_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, 100666801);
				UIRAtlasAllocator.Row.NativeMethodInfoPtr_set_width_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, 100666802);
				UIRAtlasAllocator.Row.NativeMethodInfoPtr_set_height_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, 100666803);
				UIRAtlasAllocator.Row.NativeMethodInfoPtr_Acquire_Public_Static_Row_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, 100666804);
				UIRAtlasAllocator.Row.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, 100666805);
				UIRAtlasAllocator.Row.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.Row>.NativeClassPtr, 100666806);
			}

			// Token: 0x06001E11 RID: 7697 RVA: 0x000022B4 File Offset: 0x000004B4
			public Row(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000913 RID: 2323
			// (get) Token: 0x06001E12 RID: 7698 RVA: 0x0008DE98 File Offset: 0x0008C098
			// (set) Token: 0x06001E13 RID: 7699 RVA: 0x0008DEC3 File Offset: 0x0008C0C3
			public unsafe static ObjectPool<UIRAtlasAllocator.Row> s_Pool
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIRAtlasAllocator.Row.NativeFieldInfoPtr_s_Pool, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<UIRAtlasAllocator.Row>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIRAtlasAllocator.Row.NativeFieldInfoPtr_s_Pool, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000914 RID: 2324
			// (get) Token: 0x06001E14 RID: 7700 RVA: 0x0008DED8 File Offset: 0x0008C0D8
			// (set) Token: 0x06001E15 RID: 7701 RVA: 0x0008DF00 File Offset: 0x0008C100
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000915 RID: 2325
			// (get) Token: 0x06001E16 RID: 7702 RVA: 0x0008DF24 File Offset: 0x0008C124
			// (set) Token: 0x06001E17 RID: 7703 RVA: 0x0008DF4C File Offset: 0x0008C14C
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000916 RID: 2326
			// (get) Token: 0x06001E18 RID: 7704 RVA: 0x0008DF70 File Offset: 0x0008C170
			// (set) Token: 0x06001E19 RID: 7705 RVA: 0x0008DF98 File Offset: 0x0008C198
			public unsafe int field_Private_Int32_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
				}
			}

			// Token: 0x17000917 RID: 2327
			// (get) Token: 0x06001E1A RID: 7706 RVA: 0x0008DFBC File Offset: 0x0008C1BC
			// (set) Token: 0x06001E1B RID: 7707 RVA: 0x0008DFE4 File Offset: 0x0008C1E4
			public unsafe int field_Private_Int32_3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.Row.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
				}
			}

			// Token: 0x17000918 RID: 2328
			// (get) Token: 0x06001E1C RID: 7708 RVA: 0x0008E008 File Offset: 0x0008C208
			// (set) Token: 0x06001E1D RID: 7709 RVA: 0x0008E030 File Offset: 0x0008C230
			public unsafe int Cursor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.Row.NativeFieldInfoPtr_Cursor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.Row.NativeFieldInfoPtr_Cursor)) = value;
				}
			}

			// Token: 0x0400149E RID: 5278
			private static readonly IntPtr NativeFieldInfoPtr_s_Pool;

			// Token: 0x0400149F RID: 5279
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040014A0 RID: 5280
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040014A1 RID: 5281
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

			// Token: 0x040014A2 RID: 5282
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

			// Token: 0x040014A3 RID: 5283
			private static readonly IntPtr NativeFieldInfoPtr_Cursor;

			// Token: 0x040014A4 RID: 5284
			private static readonly IntPtr NativeMethodInfoPtr_get_offsetX_Public_get_Int32_0;

			// Token: 0x040014A5 RID: 5285
			private static readonly IntPtr NativeMethodInfoPtr_set_offsetX_Private_set_Void_Int32_0;

			// Token: 0x040014A6 RID: 5286
			private static readonly IntPtr NativeMethodInfoPtr_get_offsetY_Public_get_Int32_0;

			// Token: 0x040014A7 RID: 5287
			private static readonly IntPtr NativeMethodInfoPtr_set_offsetY_Private_set_Void_Int32_0;

			// Token: 0x040014A8 RID: 5288
			private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_get_Int32_0;

			// Token: 0x040014A9 RID: 5289
			private static readonly IntPtr NativeMethodInfoPtr_set_width_Private_set_Void_Int32_0;

			// Token: 0x040014AA RID: 5290
			private static readonly IntPtr NativeMethodInfoPtr_set_height_Private_set_Void_Int32_0;

			// Token: 0x040014AB RID: 5291
			private static readonly IntPtr NativeMethodInfoPtr_Acquire_Public_Static_Row_Int32_Int32_Int32_Int32_0;

			// Token: 0x040014AC RID: 5292
			private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

			// Token: 0x040014AD RID: 5293
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200024F RID: 591
		public class AreaNode : Object
		{
			// Token: 0x06001E1E RID: 7710 RVA: 0x0008E054 File Offset: 0x0008C254
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 653294, RefRangeEnd = 653297, XrefRangeStart = 653285, XrefRangeEnd = 653294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static UIRAtlasAllocator.AreaNode Acquire(RectInt rect)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref rect;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.AreaNode.NativeMethodInfoPtr_Acquire_Public_Static_AreaNode_RectInt_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<UIRAtlasAllocator.AreaNode>(intPtr3) : null;
				}
			}

			// Token: 0x06001E1F RID: 7711 RVA: 0x0008E0B0 File Offset: 0x0008C2B0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 653305, RefRangeEnd = 653306, XrefRangeStart = 653297, XrefRangeEnd = 653305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Release()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.AreaNode.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E20 RID: 7712 RVA: 0x0008E0F4 File Offset: 0x0008C2F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653306, XrefRangeEnd = 653321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RemoveFromChain()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.AreaNode.NativeMethodInfoPtr_RemoveFromChain_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E21 RID: 7713 RVA: 0x0008E138 File Offset: 0x0008C338
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 653333, RefRangeEnd = 653335, XrefRangeStart = 653321, XrefRangeEnd = 653333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void AddAfter(UIRAtlasAllocator.AreaNode previous)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(previous);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.AreaNode.NativeMethodInfoPtr_AddAfter_Public_Void_AreaNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001E22 RID: 7714 RVA: 0x0008E194 File Offset: 0x0008C394
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AreaNode()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIRAtlasAllocator.AreaNode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E23 RID: 7715 RVA: 0x0008E1E0 File Offset: 0x0008C3E0
			// Note: this type is marked as 'beforefieldinit'.
			static AreaNode()
			{
				Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIRAtlasAllocator>.NativeClassPtr, "AreaNode");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr);
				UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_s_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr, "s_Pool");
				UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr, "rect");
				UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_previous = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr, "previous");
				UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr, "next");
				UIRAtlasAllocator.AreaNode.NativeMethodInfoPtr_Acquire_Public_Static_AreaNode_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr, 100666808);
				UIRAtlasAllocator.AreaNode.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr, 100666809);
				UIRAtlasAllocator.AreaNode.NativeMethodInfoPtr_RemoveFromChain_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr, 100666810);
				UIRAtlasAllocator.AreaNode.NativeMethodInfoPtr_AddAfter_Public_Void_AreaNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr, 100666811);
				UIRAtlasAllocator.AreaNode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIRAtlasAllocator.AreaNode>.NativeClassPtr, 100666812);
			}

			// Token: 0x06001E24 RID: 7716 RVA: 0x000022B4 File Offset: 0x000004B4
			public AreaNode(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700091D RID: 2333
			// (get) Token: 0x06001E25 RID: 7717 RVA: 0x0008E2C0 File Offset: 0x0008C4C0
			// (set) Token: 0x06001E26 RID: 7718 RVA: 0x0008E2EB File Offset: 0x0008C4EB
			public unsafe static ObjectPool<UIRAtlasAllocator.AreaNode> s_Pool
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_s_Pool, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<UIRAtlasAllocator.AreaNode>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_s_Pool, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700091E RID: 2334
			// (get) Token: 0x06001E27 RID: 7719 RVA: 0x0008E300 File Offset: 0x0008C500
			// (set) Token: 0x06001E28 RID: 7720 RVA: 0x0008E328 File Offset: 0x0008C528
			public unsafe RectInt rect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_rect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_rect)) = value;
				}
			}

			// Token: 0x1700091F RID: 2335
			// (get) Token: 0x06001E29 RID: 7721 RVA: 0x0008E34C File Offset: 0x0008C54C
			// (set) Token: 0x06001E2A RID: 7722 RVA: 0x0008E380 File Offset: 0x0008C580
			public unsafe UIRAtlasAllocator.AreaNode previous
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_previous);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIRAtlasAllocator.AreaNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_previous), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000920 RID: 2336
			// (get) Token: 0x06001E2B RID: 7723 RVA: 0x0008E3A8 File Offset: 0x0008C5A8
			// (set) Token: 0x06001E2C RID: 7724 RVA: 0x0008E3DC File Offset: 0x0008C5DC
			public unsafe UIRAtlasAllocator.AreaNode next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIRAtlasAllocator.AreaNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIRAtlasAllocator.AreaNode.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040014AE RID: 5294
			private static readonly IntPtr NativeFieldInfoPtr_s_Pool;

			// Token: 0x040014AF RID: 5295
			private static readonly IntPtr NativeFieldInfoPtr_rect;

			// Token: 0x040014B0 RID: 5296
			private static readonly IntPtr NativeFieldInfoPtr_previous;

			// Token: 0x040014B1 RID: 5297
			private static readonly IntPtr NativeFieldInfoPtr_next;

			// Token: 0x040014B2 RID: 5298
			private static readonly IntPtr NativeMethodInfoPtr_Acquire_Public_Static_AreaNode_RectInt_0;

			// Token: 0x040014B3 RID: 5299
			private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

			// Token: 0x040014B4 RID: 5300
			private static readonly IntPtr NativeMethodInfoPtr_RemoveFromChain_Public_Void_0;

			// Token: 0x040014B5 RID: 5301
			private static readonly IntPtr NativeMethodInfoPtr_AddAfter_Public_Void_AreaNode_0;

			// Token: 0x040014B6 RID: 5302
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
