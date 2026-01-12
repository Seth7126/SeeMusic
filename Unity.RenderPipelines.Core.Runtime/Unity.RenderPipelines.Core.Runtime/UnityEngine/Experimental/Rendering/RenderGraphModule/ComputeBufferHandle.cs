using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000060 RID: 96
	[StructLayout(2)]
	public struct ComputeBufferHandle
	{
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00019D3C File Offset: 0x00017F3C
		public unsafe static ComputeBufferHandle nullHandle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926476, XrefRangeEnd = 926480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeBufferHandle.NativeMethodInfoPtr_get_nullHandle_Public_Static_get_ComputeBufferHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00019D80 File Offset: 0x00017F80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926480, XrefRangeEnd = 926481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferHandle(int handle, bool shared = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shared;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeBufferHandle.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00019DD8 File Offset: 0x00017FD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926481, XrefRangeEnd = 926491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ComputeBuffer(ComputeBufferHandle buffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref buffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeBufferHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_ComputeBuffer_ComputeBufferHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00019E34 File Offset: 0x00018034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926491, XrefRangeEnd = 926495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeBufferHandle.NativeMethodInfoPtr_IsValid_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00019E78 File Offset: 0x00018078
		// Note: this type is marked as 'beforefieldinit'.
		static ComputeBufferHandle()
		{
			Il2CppClassPointerStore<ComputeBufferHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "ComputeBufferHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComputeBufferHandle>.NativeClassPtr);
			ComputeBufferHandle.NativeFieldInfoPtr_s_NullHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputeBufferHandle>.NativeClassPtr, "s_NullHandle");
			ComputeBufferHandle.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputeBufferHandle>.NativeClassPtr, "handle");
			ComputeBufferHandle.NativeMethodInfoPtr_get_nullHandle_Public_Static_get_ComputeBufferHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeBufferHandle>.NativeClassPtr, 100663788);
			ComputeBufferHandle.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeBufferHandle>.NativeClassPtr, 100663789);
			ComputeBufferHandle.NativeMethodInfoPtr_op_Implicit_Public_Static_ComputeBuffer_ComputeBufferHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeBufferHandle>.NativeClassPtr, 100663790);
			ComputeBufferHandle.NativeMethodInfoPtr_IsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeBufferHandle>.NativeClassPtr, 100663791);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00019F20 File Offset: 0x00018120
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ComputeBufferHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x00019F34 File Offset: 0x00018134
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x00019F52 File Offset: 0x00018152
		public unsafe static ComputeBufferHandle s_NullHandle
		{
			get
			{
				ComputeBufferHandle computeBufferHandle;
				IL2CPP.il2cpp_field_static_get_value(ComputeBufferHandle.NativeFieldInfoPtr_s_NullHandle, (void*)(&computeBufferHandle));
				return computeBufferHandle;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ComputeBufferHandle.NativeFieldInfoPtr_s_NullHandle, (void*)(&value));
			}
		}

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeFieldInfoPtr_s_NullHandle;

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeMethodInfoPtr_get_nullHandle_Public_Static_get_ComputeBufferHandle_0;

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Boolean_0;

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ComputeBuffer_ComputeBufferHandle_0;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_0;

		// Token: 0x040003E5 RID: 997
		[FieldOffset(0)]
		public ResourceHandle handle;
	}
}
