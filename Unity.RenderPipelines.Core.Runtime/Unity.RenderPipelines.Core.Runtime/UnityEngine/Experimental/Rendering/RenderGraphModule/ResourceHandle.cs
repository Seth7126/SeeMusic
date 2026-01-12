using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x0200006F RID: 111
	[StructLayout(2)]
	public struct ResourceHandle
	{
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001E38C File Offset: 0x0001C58C
		public unsafe int index
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 927463, RefRangeEnd = 927465, XrefRangeStart = 927463, XrefRangeEnd = 927463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceHandle.NativeMethodInfoPtr_get_index_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0001E3D0 File Offset: 0x0001C5D0
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x0001E414 File Offset: 0x0001C614
		public unsafe RenderGraphResourceType type
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceHandle.NativeMethodInfoPtr_get_type_Public_get_RenderGraphResourceType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 760509, RefRangeEnd = 760527, XrefRangeStart = 760509, XrefRangeEnd = 760527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceHandle.NativeMethodInfoPtr_set_type_Private_set_Void_RenderGraphResourceType_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0001E45C File Offset: 0x0001C65C
		public unsafe int iType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927465, XrefRangeEnd = 927468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceHandle.NativeMethodInfoPtr_get_iType_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0001E4A0 File Offset: 0x0001C6A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 927477, RefRangeEnd = 927479, XrefRangeStart = 927468, XrefRangeEnd = 927477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceHandle(int value, RenderGraphResourceType type, bool shared)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shared;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceHandle.NativeMethodInfoPtr__ctor_Internal_Void_Int32_RenderGraphResourceType_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0001E50C File Offset: 0x0001C70C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 927482, RefRangeEnd = 927495, XrefRangeStart = 927479, XrefRangeEnd = 927482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator int(ResourceHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_ResourceHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0001E560 File Offset: 0x0001C760
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 927496, RefRangeEnd = 927506, XrefRangeStart = 927495, XrefRangeEnd = 927496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceHandle.NativeMethodInfoPtr_IsValid_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0001E5A4 File Offset: 0x0001C7A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927506, XrefRangeEnd = 927515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NewFrame(int executionIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref executionIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceHandle.NativeMethodInfoPtr_NewFrame_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0001E5EC File Offset: 0x0001C7EC
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceHandle()
		{
			Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "ResourceHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr);
			ResourceHandle.NativeFieldInfoPtr_kValidityMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, "kValidityMask");
			ResourceHandle.NativeFieldInfoPtr_kIndexMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, "kIndexMask");
			ResourceHandle.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, "m_Value");
			ResourceHandle.NativeFieldInfoPtr_s_CurrentValidBit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, "s_CurrentValidBit");
			ResourceHandle.NativeFieldInfoPtr_s_SharedResourceValidBit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, "s_SharedResourceValidBit");
			ResourceHandle.NativeFieldInfoPtr_field_Private_RenderGraphResourceType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, "<type>k__BackingField");
			ResourceHandle.NativeMethodInfoPtr_get_index_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, 100663901);
			ResourceHandle.NativeMethodInfoPtr_get_type_Public_get_RenderGraphResourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, 100663902);
			ResourceHandle.NativeMethodInfoPtr_set_type_Private_set_Void_RenderGraphResourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, 100663903);
			ResourceHandle.NativeMethodInfoPtr_get_iType_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, 100663904);
			ResourceHandle.NativeMethodInfoPtr__ctor_Internal_Void_Int32_RenderGraphResourceType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, 100663905);
			ResourceHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, 100663906);
			ResourceHandle.NativeMethodInfoPtr_IsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, 100663907);
			ResourceHandle.NativeMethodInfoPtr_NewFrame_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, 100663908);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001E734 File Offset: 0x0001C934
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ResourceHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0001E748 File Offset: 0x0001C948
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x0001E766 File Offset: 0x0001C966
		public unsafe static uint kValidityMask
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(ResourceHandle.NativeFieldInfoPtr_kValidityMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceHandle.NativeFieldInfoPtr_kValidityMask, (void*)(&value));
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0001E778 File Offset: 0x0001C978
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x0001E796 File Offset: 0x0001C996
		public unsafe static uint kIndexMask
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(ResourceHandle.NativeFieldInfoPtr_kIndexMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceHandle.NativeFieldInfoPtr_kIndexMask, (void*)(&value));
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0001E7A8 File Offset: 0x0001C9A8
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x0001E7C6 File Offset: 0x0001C9C6
		public unsafe static uint s_CurrentValidBit
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(ResourceHandle.NativeFieldInfoPtr_s_CurrentValidBit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceHandle.NativeFieldInfoPtr_s_CurrentValidBit, (void*)(&value));
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0001E7D8 File Offset: 0x0001C9D8
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x0001E7F6 File Offset: 0x0001C9F6
		public unsafe static uint s_SharedResourceValidBit
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(ResourceHandle.NativeFieldInfoPtr_s_SharedResourceValidBit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceHandle.NativeFieldInfoPtr_s_SharedResourceValidBit, (void*)(&value));
			}
		}

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeFieldInfoPtr_kValidityMask;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeFieldInfoPtr_kIndexMask;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeFieldInfoPtr_s_CurrentValidBit;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeFieldInfoPtr_s_SharedResourceValidBit;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderGraphResourceType_0;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeMethodInfoPtr_get_index_Public_get_Int32_0;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeMethodInfoPtr_get_type_Public_get_RenderGraphResourceType_0;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeMethodInfoPtr_set_type_Private_set_Void_RenderGraphResourceType_0;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeMethodInfoPtr_get_iType_Public_get_Int32_0;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_RenderGraphResourceType_Boolean_0;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_ResourceHandle_0;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_0;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeMethodInfoPtr_NewFrame_Public_Static_Void_Int32_0;

		// Token: 0x04000488 RID: 1160
		[FieldOffset(0)]
		public uint m_Value;

		// Token: 0x04000489 RID: 1161
		[FieldOffset(4)]
		public RenderGraphResourceType field_Private_RenderGraphResourceType_0;
	}
}
