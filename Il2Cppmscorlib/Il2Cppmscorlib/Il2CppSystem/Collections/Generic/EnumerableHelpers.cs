using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x02000721 RID: 1825
	public static class EnumerableHelpers : Object
	{
		// Token: 0x06005A03 RID: 23043 RVA: 0x001E93E8 File Offset: 0x001E75E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364236, XrefRangeEnd = 1364241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> ToArray<T>(IEnumerable<T> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableHelpers.MethodInfoStoreGeneric_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x06005A04 RID: 23044 RVA: 0x001E943C File Offset: 0x001E763C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1364241, XrefRangeEnd = 1364263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> ToArray<T>(IEnumerable<T> source, out int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumerableHelpers.MethodInfoStoreGeneric_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_byref_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x06005A05 RID: 23045 RVA: 0x001E94A4 File Offset: 0x001E76A4
		// Note: this type is marked as 'beforefieldinit'.
		static EnumerableHelpers()
		{
			Il2CppClassPointerStore<EnumerableHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Generic", "EnumerableHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumerableHelpers>.NativeClassPtr);
			EnumerableHelpers.NativeMethodInfoPtr_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableHelpers>.NativeClassPtr, 100675369);
			EnumerableHelpers.NativeMethodInfoPtr_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumerableHelpers>.NativeClassPtr, 100675370);
		}

		// Token: 0x06005A06 RID: 23046 RVA: 0x0000215C File Offset: 0x0000035C
		public EnumerableHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004B7E RID: 19326
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0;

		// Token: 0x04004B7F RID: 19327
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_byref_Int32_0;

		// Token: 0x02000722 RID: 1826
		private sealed class MethodInfoStoreGeneric_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0<T>
		{
			// Token: 0x04004B80 RID: 19328
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumerableHelpers.NativeMethodInfoPtr_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0, Il2CppClassPointerStore<EnumerableHelpers>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000723 RID: 1827
		private sealed class MethodInfoStoreGeneric_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_byref_Int32_0<T>
		{
			// Token: 0x04004B81 RID: 19329
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EnumerableHelpers.NativeMethodInfoPtr_ToArray_Internal_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_byref_Int32_0, Il2CppClassPointerStore<EnumerableHelpers>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
