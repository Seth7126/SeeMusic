using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Collections.ObjectModel
{
	// Token: 0x02000702 RID: 1794
	public static class ReadOnlyDictionaryHelpers : Object
	{
		// Token: 0x0600587E RID: 22654 RVA: 0x001DFAFC File Offset: 0x001DDCFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1360487, XrefRangeEnd = 1360519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyToNonGenericICollectionHelper<T>(ICollection<T> collection, Array array, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadOnlyDictionaryHelpers.MethodInfoStoreGeneric_CopyToNonGenericICollectionHelper_Internal_Static_Void_ICollection_1_T_Array_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600587F RID: 22655 RVA: 0x001DFB71 File Offset: 0x001DDD71
		// Note: this type is marked as 'beforefieldinit'.
		static ReadOnlyDictionaryHelpers()
		{
			Il2CppClassPointerStore<ReadOnlyDictionaryHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.ObjectModel", "ReadOnlyDictionaryHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReadOnlyDictionaryHelpers>.NativeClassPtr);
			ReadOnlyDictionaryHelpers.NativeMethodInfoPtr_CopyToNonGenericICollectionHelper_Internal_Static_Void_ICollection_1_T_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadOnlyDictionaryHelpers>.NativeClassPtr, 100675146);
		}

		// Token: 0x06005880 RID: 22656 RVA: 0x0000215C File Offset: 0x0000035C
		public ReadOnlyDictionaryHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004A69 RID: 19049
		private static readonly IntPtr NativeMethodInfoPtr_CopyToNonGenericICollectionHelper_Internal_Static_Void_ICollection_1_T_Array_Int32_0;

		// Token: 0x02000703 RID: 1795
		private sealed class MethodInfoStoreGeneric_CopyToNonGenericICollectionHelper_Internal_Static_Void_ICollection_1_T_Array_Int32_0<T>
		{
			// Token: 0x04004A6A RID: 19050
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReadOnlyDictionaryHelpers.NativeMethodInfoPtr_CopyToNonGenericICollectionHelper_Internal_Static_Void_ICollection_1_T_Array_Int32_0, Il2CppClassPointerStore<ReadOnlyDictionaryHelpers>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
