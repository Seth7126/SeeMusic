using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMono.Btls
{
	// Token: 0x0200006A RID: 106
	public class MonoBtlsBioMemory : MonoBtlsBio
	{
		// Token: 0x060003DD RID: 989 RVA: 0x000146E4 File Offset: 0x000128E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562763, XrefRangeEnd = 562765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr mono_btls_bio_mem_new()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMemory.NativeMethodInfoPtr_mono_btls_bio_mem_new_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00014728 File Offset: 0x00012928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562765, XrefRangeEnd = 562767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int mono_btls_bio_mem_get_data(IntPtr handle, out IntPtr data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMemory.NativeMethodInfoPtr_mono_btls_bio_mem_get_data_Private_Static_Int32_IntPtr_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00014790 File Offset: 0x00012990
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562776, RefRangeEnd = 562777, XrefRangeStart = 562767, XrefRangeEnd = 562776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsBioMemory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsBioMemory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMemory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x000147DC File Offset: 0x000129DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562797, RefRangeEnd = 562798, XrefRangeStart = 562777, XrefRangeEnd = 562797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBioMemory.NativeMethodInfoPtr_GetData_Public_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00014834 File Offset: 0x00012A34
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsBioMemory()
		{
			Il2CppClassPointerStore<MonoBtlsBioMemory>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsBioMemory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsBioMemory>.NativeClassPtr);
			MonoBtlsBioMemory.NativeMethodInfoPtr_mono_btls_bio_mem_new_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMemory>.NativeClassPtr, 100663684);
			MonoBtlsBioMemory.NativeMethodInfoPtr_mono_btls_bio_mem_get_data_Private_Static_Int32_IntPtr_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMemory>.NativeClassPtr, 100663685);
			MonoBtlsBioMemory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMemory>.NativeClassPtr, 100663686);
			MonoBtlsBioMemory.NativeMethodInfoPtr_GetData_Public_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBioMemory>.NativeClassPtr, 100663687);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x000148B4 File Offset: 0x00012AB4
		public MonoBtlsBioMemory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_bio_mem_new_Private_Static_IntPtr_0;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_bio_mem_get_data_Private_Static_Int32_IntPtr_byref_IntPtr_0;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeMethodInfoPtr_GetData_Public_Il2CppStructArray_1_Byte_0;
	}
}
