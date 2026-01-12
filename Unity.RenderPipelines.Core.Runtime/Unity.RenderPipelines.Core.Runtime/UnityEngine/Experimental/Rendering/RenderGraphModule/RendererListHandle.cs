using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x0200006C RID: 108
	[StructLayout(2)]
	public struct RendererListHandle
	{
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x0001DF4C File Offset: 0x0001C14C
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x0001DF90 File Offset: 0x0001C190
		public unsafe int handle
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListHandle.NativeMethodInfoPtr_get_handle_Internal_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListHandle.NativeMethodInfoPtr_set_handle_Private_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001DFD8 File Offset: 0x0001C1D8
		[CallerCount(90)]
		[CachedScanResults(RefRangeStart = 709240, RefRangeEnd = 709330, XrefRangeStart = 709240, XrefRangeEnd = 709330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RendererListHandle(int handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListHandle.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001E020 File Offset: 0x0001C220
		[CallerCount(0)]
		public unsafe static implicit operator int(RendererListHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_RendererListHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001E074 File Offset: 0x0001C274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927449, XrefRangeEnd = 927461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator RendererList(RendererListHandle rendererList)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rendererList;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RendererList_RendererListHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001E0C8 File Offset: 0x0001C2C8
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 576869, RefRangeEnd = 576901, XrefRangeStart = 576869, XrefRangeEnd = 576901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RendererListHandle.NativeMethodInfoPtr_IsValid_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0001E10C File Offset: 0x0001C30C
		// Note: this type is marked as 'beforefieldinit'.
		static RendererListHandle()
		{
			Il2CppClassPointerStore<RendererListHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RendererListHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RendererListHandle>.NativeClassPtr);
			RendererListHandle.NativeFieldInfoPtr_m_IsValid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListHandle>.NativeClassPtr, "m_IsValid");
			RendererListHandle.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RendererListHandle>.NativeClassPtr, "<handle>k__BackingField");
			RendererListHandle.NativeMethodInfoPtr_get_handle_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListHandle>.NativeClassPtr, 100663894);
			RendererListHandle.NativeMethodInfoPtr_set_handle_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListHandle>.NativeClassPtr, 100663895);
			RendererListHandle.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListHandle>.NativeClassPtr, 100663896);
			RendererListHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_RendererListHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListHandle>.NativeClassPtr, 100663897);
			RendererListHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_RendererList_RendererListHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListHandle>.NativeClassPtr, 100663898);
			RendererListHandle.NativeMethodInfoPtr_IsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RendererListHandle>.NativeClassPtr, 100663899);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0001E1DC File Offset: 0x0001C3DC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RendererListHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x04000469 RID: 1129
		private static readonly IntPtr NativeFieldInfoPtr_m_IsValid;

		// Token: 0x0400046A RID: 1130
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400046B RID: 1131
		private static readonly IntPtr NativeMethodInfoPtr_get_handle_Internal_get_Int32_0;

		// Token: 0x0400046C RID: 1132
		private static readonly IntPtr NativeMethodInfoPtr_set_handle_Private_set_Void_Int32_0;

		// Token: 0x0400046D RID: 1133
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x0400046E RID: 1134
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Int32_RendererListHandle_0;

		// Token: 0x0400046F RID: 1135
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_RendererList_RendererListHandle_0;

		// Token: 0x04000470 RID: 1136
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_0;

		// Token: 0x04000471 RID: 1137
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool m_IsValid;

		// Token: 0x04000472 RID: 1138
		[FieldOffset(4)]
		public int field_Private_Int32_0;
	}
}
