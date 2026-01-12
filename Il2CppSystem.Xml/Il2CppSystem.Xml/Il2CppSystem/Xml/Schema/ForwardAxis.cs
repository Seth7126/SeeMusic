using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000150 RID: 336
	public class ForwardAxis : Object
	{
		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06001A99 RID: 6809 RVA: 0x000939F8 File Offset: 0x00091BF8
		public unsafe DoubleLinkAxis RootNode
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardAxis.NativeMethodInfoPtr_get_RootNode_Internal_get_DoubleLinkAxis_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DoubleLinkAxis>(intPtr3) : null;
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06001A9A RID: 6810 RVA: 0x00093A50 File Offset: 0x00091C50
		public unsafe DoubleLinkAxis TopNode
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardAxis.NativeMethodInfoPtr_get_TopNode_Internal_get_DoubleLinkAxis_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DoubleLinkAxis>(intPtr3) : null;
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x00093AA8 File Offset: 0x00091CA8
		public unsafe bool IsAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardAxis.NativeMethodInfoPtr_get_IsAttribute_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001A9C RID: 6812 RVA: 0x00093AF8 File Offset: 0x00091CF8
		public unsafe bool IsDss
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardAxis.NativeMethodInfoPtr_get_IsDss_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x00093B48 File Offset: 0x00091D48
		public unsafe bool IsSelfAxis
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardAxis.NativeMethodInfoPtr_get_IsSelfAxis_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x00093B98 File Offset: 0x00091D98
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 522132, RefRangeEnd = 522135, XrefRangeStart = 522121, XrefRangeEnd = 522132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForwardAxis(DoubleLinkAxis axis, bool isdesorself)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(axis);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isdesorself;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForwardAxis.NativeMethodInfoPtr__ctor_Public_Void_DoubleLinkAxis_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x00093C10 File Offset: 0x00091E10
		// Note: this type is marked as 'beforefieldinit'.
		static ForwardAxis()
		{
			Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "ForwardAxis");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr);
			ForwardAxis.NativeFieldInfoPtr__topNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr, "_topNode");
			ForwardAxis.NativeFieldInfoPtr__rootNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr, "_rootNode");
			ForwardAxis.NativeFieldInfoPtr__isAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr, "_isAttribute");
			ForwardAxis.NativeFieldInfoPtr__isDss = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr, "_isDss");
			ForwardAxis.NativeFieldInfoPtr__isSelfAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr, "_isSelfAxis");
			ForwardAxis.NativeMethodInfoPtr_get_RootNode_Internal_get_DoubleLinkAxis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr, 100667026);
			ForwardAxis.NativeMethodInfoPtr_get_TopNode_Internal_get_DoubleLinkAxis_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr, 100667027);
			ForwardAxis.NativeMethodInfoPtr_get_IsAttribute_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr, 100667028);
			ForwardAxis.NativeMethodInfoPtr_get_IsDss_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr, 100667029);
			ForwardAxis.NativeMethodInfoPtr_get_IsSelfAxis_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr, 100667030);
			ForwardAxis.NativeMethodInfoPtr__ctor_Public_Void_DoubleLinkAxis_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForwardAxis>.NativeClassPtr, 100667031);
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x000021EC File Offset: 0x000003EC
		public ForwardAxis(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x00093D1C File Offset: 0x00091F1C
		// (set) Token: 0x06001AA2 RID: 6818 RVA: 0x00093D50 File Offset: 0x00091F50
		public unsafe DoubleLinkAxis _topNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardAxis.NativeFieldInfoPtr__topNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DoubleLinkAxis>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardAxis.NativeFieldInfoPtr__topNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x00093D78 File Offset: 0x00091F78
		// (set) Token: 0x06001AA4 RID: 6820 RVA: 0x00093DAC File Offset: 0x00091FAC
		public unsafe DoubleLinkAxis _rootNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardAxis.NativeFieldInfoPtr__rootNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DoubleLinkAxis>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardAxis.NativeFieldInfoPtr__rootNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x00093DD4 File Offset: 0x00091FD4
		// (set) Token: 0x06001AA6 RID: 6822 RVA: 0x00093DFC File Offset: 0x00091FFC
		public unsafe bool _isAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardAxis.NativeFieldInfoPtr__isAttribute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardAxis.NativeFieldInfoPtr__isAttribute)) = value;
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x00093E20 File Offset: 0x00092020
		// (set) Token: 0x06001AA8 RID: 6824 RVA: 0x00093E48 File Offset: 0x00092048
		public unsafe bool _isDss
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardAxis.NativeFieldInfoPtr__isDss);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardAxis.NativeFieldInfoPtr__isDss)) = value;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06001AA9 RID: 6825 RVA: 0x00093E6C File Offset: 0x0009206C
		// (set) Token: 0x06001AAA RID: 6826 RVA: 0x00093E94 File Offset: 0x00092094
		public unsafe bool _isSelfAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardAxis.NativeFieldInfoPtr__isSelfAxis);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForwardAxis.NativeFieldInfoPtr__isSelfAxis)) = value;
			}
		}

		// Token: 0x04001594 RID: 5524
		private static readonly IntPtr NativeFieldInfoPtr__topNode;

		// Token: 0x04001595 RID: 5525
		private static readonly IntPtr NativeFieldInfoPtr__rootNode;

		// Token: 0x04001596 RID: 5526
		private static readonly IntPtr NativeFieldInfoPtr__isAttribute;

		// Token: 0x04001597 RID: 5527
		private static readonly IntPtr NativeFieldInfoPtr__isDss;

		// Token: 0x04001598 RID: 5528
		private static readonly IntPtr NativeFieldInfoPtr__isSelfAxis;

		// Token: 0x04001599 RID: 5529
		private static readonly IntPtr NativeMethodInfoPtr_get_RootNode_Internal_get_DoubleLinkAxis_0;

		// Token: 0x0400159A RID: 5530
		private static readonly IntPtr NativeMethodInfoPtr_get_TopNode_Internal_get_DoubleLinkAxis_0;

		// Token: 0x0400159B RID: 5531
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAttribute_Internal_get_Boolean_0;

		// Token: 0x0400159C RID: 5532
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDss_Internal_get_Boolean_0;

		// Token: 0x0400159D RID: 5533
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSelfAxis_Internal_get_Boolean_0;

		// Token: 0x0400159E RID: 5534
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DoubleLinkAxis_Boolean_0;
	}
}
