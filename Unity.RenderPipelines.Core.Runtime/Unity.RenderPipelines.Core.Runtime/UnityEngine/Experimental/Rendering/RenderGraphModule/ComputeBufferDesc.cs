using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000061 RID: 97
	public sealed class ComputeBufferDesc : ValueType
	{
		// Token: 0x0600058E RID: 1422 RVA: 0x00019F64 File Offset: 0x00018164
		[CallerCount(0)]
		public unsafe ComputeBufferDesc(int count, int stride)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stride;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeBufferDesc.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00019FDC File Offset: 0x000181DC
		[CallerCount(0)]
		public unsafe ComputeBufferDesc(int count, int stride, ComputeBufferType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stride;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeBufferDesc.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_ComputeBufferType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0001A064 File Offset: 0x00018264
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputeBufferDesc.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0001A0BC File Offset: 0x000182BC
		// Note: this type is marked as 'beforefieldinit'.
		static ComputeBufferDesc()
		{
			Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "ComputeBufferDesc");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr);
			ComputeBufferDesc.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr, "count");
			ComputeBufferDesc.NativeFieldInfoPtr_stride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr, "stride");
			ComputeBufferDesc.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr, "type");
			ComputeBufferDesc.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr, "name");
			ComputeBufferDesc.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr, 100663793);
			ComputeBufferDesc.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_ComputeBufferType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr, 100663794);
			ComputeBufferDesc.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr, 100663795);
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0000415B File Offset: 0x0000235B
		public ComputeBufferDesc(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001A178 File Offset: 0x00018378
		public ComputeBufferDesc()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComputeBufferDesc>.NativeClassPtr))
		{
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0001A18C File Offset: 0x0001838C
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x0001A1B4 File Offset: 0x000183B4
		public unsafe int count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputeBufferDesc.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputeBufferDesc.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0001A1D8 File Offset: 0x000183D8
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x0001A200 File Offset: 0x00018400
		public unsafe int stride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputeBufferDesc.NativeFieldInfoPtr_stride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputeBufferDesc.NativeFieldInfoPtr_stride)) = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0001A224 File Offset: 0x00018424
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x0001A24C File Offset: 0x0001844C
		public unsafe ComputeBufferType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputeBufferDesc.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputeBufferDesc.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x0001A270 File Offset: 0x00018470
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x0001A299 File Offset: 0x00018499
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputeBufferDesc.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputeBufferDesc.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeFieldInfoPtr_stride;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_ComputeBufferType_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
