using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Function.Types
{
	// Token: 0x02000011 RID: 17
	public static class DtypeExtensions : Object
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x000045A0 File Offset: 0x000027A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140560, XrefRangeEnd = 1140602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type ToType(this Dtype dtype)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dtype;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtypeExtensions.NativeMethodInfoPtr_ToType_Public_Static_Type_Dtype_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000045FC File Offset: 0x000027FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1140602, XrefRangeEnd = 1140663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dtype ToDtype(this Type dtype)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dtype);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DtypeExtensions.NativeMethodInfoPtr_ToDtype_Public_Static_Dtype_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004654 File Offset: 0x00002854
		// Note: this type is marked as 'beforefieldinit'.
		static DtypeExtensions()
		{
			Il2CppClassPointerStore<DtypeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Types", "DtypeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DtypeExtensions>.NativeClassPtr);
			DtypeExtensions.NativeMethodInfoPtr_ToType_Public_Static_Type_Dtype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtypeExtensions>.NativeClassPtr, 100663329);
			DtypeExtensions.NativeMethodInfoPtr_ToDtype_Public_Static_Dtype_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DtypeExtensions>.NativeClassPtr, 100663330);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000025B8 File Offset: 0x000007B8
		public DtypeExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_ToType_Public_Static_Type_Dtype_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_ToDtype_Public_Static_Dtype_Type_0;
	}
}
