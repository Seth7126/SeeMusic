using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NatML.API.Types
{
	// Token: 0x0200004A RID: 74
	public static class TypeExtensions : Object
	{
		// Token: 0x060003A7 RID: 935 RVA: 0x0001231C File Offset: 0x0001051C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1122545, RefRangeEnd = 1122546, XrefRangeStart = 1122503, XrefRangeEnd = 1122545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type ToType(this Dtype dtype)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dtype;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_ToType_Public_Static_Type_Dtype_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00012378 File Offset: 0x00010578
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1122607, RefRangeEnd = 1122611, XrefRangeStart = 1122546, XrefRangeEnd = 1122607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dtype ToDtype(this Type dtype)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dtype);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeExtensions.NativeMethodInfoPtr_ToDtype_Public_Static_Dtype_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000123D0 File Offset: 0x000105D0
		// Note: this type is marked as 'beforefieldinit'.
		static TypeExtensions()
		{
			Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Types", "TypeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr);
			TypeExtensions.NativeMethodInfoPtr_ToType_Public_Static_Type_Dtype_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100663621);
			TypeExtensions.NativeMethodInfoPtr_ToDtype_Public_Static_Dtype_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeExtensions>.NativeClassPtr, 100663622);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00002833 File Offset: 0x00000A33
		public TypeExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr_ToType_Public_Static_Type_Dtype_0;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeMethodInfoPtr_ToDtype_Public_Static_Dtype_Type_0;
	}
}
