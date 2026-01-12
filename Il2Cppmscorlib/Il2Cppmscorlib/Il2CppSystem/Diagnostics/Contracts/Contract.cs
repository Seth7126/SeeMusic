using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Diagnostics.Contracts
{
	// Token: 0x020006AD RID: 1709
	public static class Contract : Object
	{
		// Token: 0x06005330 RID: 21296 RVA: 0x001C0E70 File Offset: 0x001BF070
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1356165, RefRangeEnd = 1356166, XrefRangeStart = 1356155, XrefRangeEnd = 1356165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ForAll<T>(IEnumerable<T> collection, Predicate<T> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Contract.MethodInfoStoreGeneric_ForAll_Public_Static_Boolean_IEnumerable_1_T_Predicate_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005331 RID: 21297 RVA: 0x001C0EE0 File Offset: 0x001BF0E0
		// Note: this type is marked as 'beforefieldinit'.
		static Contract()
		{
			Il2CppClassPointerStore<Contract>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics.Contracts", "Contract");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Contract>.NativeClassPtr);
			Contract.NativeMethodInfoPtr_ForAll_Public_Static_Boolean_IEnumerable_1_T_Predicate_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Contract>.NativeClassPtr, 100674349);
		}

		// Token: 0x06005332 RID: 21298 RVA: 0x0000215C File Offset: 0x0000035C
		public Contract(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004651 RID: 18001
		private static readonly IntPtr NativeMethodInfoPtr_ForAll_Public_Static_Boolean_IEnumerable_1_T_Predicate_1_T_0;

		// Token: 0x020006AE RID: 1710
		private sealed class MethodInfoStoreGeneric_ForAll_Public_Static_Boolean_IEnumerable_1_T_Predicate_1_T_0<T>
		{
			// Token: 0x04004652 RID: 18002
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Contract.NativeMethodInfoPtr_ForAll_Public_Static_Boolean_IEnumerable_1_T_Predicate_1_T_0, Il2CppClassPointerStore<Contract>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
