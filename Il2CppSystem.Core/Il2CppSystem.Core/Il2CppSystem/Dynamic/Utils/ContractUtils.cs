using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Dynamic.Utils
{
	// Token: 0x02000353 RID: 851
	public static class ContractUtils : Object
	{
		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001C1C RID: 7196 RVA: 0x0009D75C File Offset: 0x0009B95C
		public unsafe static Exception Unreachable
		{
			[CallerCount(40)]
			[CachedScanResults(RefRangeStart = 874707, RefRangeEnd = 874747, XrefRangeStart = 874701, XrefRangeEnd = 874707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContractUtils.NativeMethodInfoPtr_get_Unreachable_Public_Static_get_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x0009D7A4 File Offset: 0x0009B9A4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 874747, RefRangeEnd = 874754, XrefRangeStart = 874747, XrefRangeEnd = 874747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Requires(bool precondition, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref precondition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContractUtils.NativeMethodInfoPtr_Requires_Public_Static_Void_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x0009D804 File Offset: 0x0009BA04
		[CallerCount(141)]
		[CachedScanResults(RefRangeStart = 874754, RefRangeEnd = 874895, XrefRangeStart = 874754, XrefRangeEnd = 874754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RequiresNotNull(Object value, string paramName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContractUtils.NativeMethodInfoPtr_RequiresNotNull_Public_Static_Void_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x0009D868 File Offset: 0x0009BA68
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 874895, RefRangeEnd = 874898, XrefRangeStart = 874895, XrefRangeEnd = 874895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RequiresNotNull(Object value, string paramName, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(paramName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContractUtils.NativeMethodInfoPtr_RequiresNotNull_Public_Static_Void_Object_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x0009D8E0 File Offset: 0x0009BAE0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 874903, RefRangeEnd = 874911, XrefRangeStart = 874898, XrefRangeEnd = 874903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RequiresNotNullItems<T>(IList<T> array, string arrayName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arrayName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContractUtils.MethodInfoStoreGeneric_RequiresNotNullItems_Public_Static_Void_IList_1_T_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x0009D944 File Offset: 0x0009BB44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874911, XrefRangeEnd = 874917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetParamName(string paramName, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(paramName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContractUtils.NativeMethodInfoPtr_GetParamName_Private_Static_String_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x0009D9AC File Offset: 0x0009BBAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 874919, RefRangeEnd = 874920, XrefRangeStart = 874917, XrefRangeEnd = 874919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RequiresArrayRange<T>(IList<T> array, int offset, int count, string offsetName, string countName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(offsetName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(countName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContractUtils.MethodInfoStoreGeneric_RequiresArrayRange_Public_Static_Void_IList_1_T_Int32_Int32_String_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x0009DA4C File Offset: 0x0009BC4C
		// Note: this type is marked as 'beforefieldinit'.
		static ContractUtils()
		{
			Il2CppClassPointerStore<ContractUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic.Utils", "ContractUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContractUtils>.NativeClassPtr);
			ContractUtils.NativeMethodInfoPtr_get_Unreachable_Public_Static_get_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContractUtils>.NativeClassPtr, 100666755);
			ContractUtils.NativeMethodInfoPtr_Requires_Public_Static_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContractUtils>.NativeClassPtr, 100666756);
			ContractUtils.NativeMethodInfoPtr_RequiresNotNull_Public_Static_Void_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContractUtils>.NativeClassPtr, 100666757);
			ContractUtils.NativeMethodInfoPtr_RequiresNotNull_Public_Static_Void_Object_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContractUtils>.NativeClassPtr, 100666758);
			ContractUtils.NativeMethodInfoPtr_RequiresNotNullItems_Public_Static_Void_IList_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContractUtils>.NativeClassPtr, 100666759);
			ContractUtils.NativeMethodInfoPtr_GetParamName_Private_Static_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContractUtils>.NativeClassPtr, 100666760);
			ContractUtils.NativeMethodInfoPtr_RequiresArrayRange_Public_Static_Void_IList_1_T_Int32_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContractUtils>.NativeClassPtr, 100666761);
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x00002075 File Offset: 0x00000275
		public ContractUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012EF RID: 4847
		private static readonly IntPtr NativeMethodInfoPtr_get_Unreachable_Public_Static_get_Exception_0;

		// Token: 0x040012F0 RID: 4848
		private static readonly IntPtr NativeMethodInfoPtr_Requires_Public_Static_Void_Boolean_String_0;

		// Token: 0x040012F1 RID: 4849
		private static readonly IntPtr NativeMethodInfoPtr_RequiresNotNull_Public_Static_Void_Object_String_0;

		// Token: 0x040012F2 RID: 4850
		private static readonly IntPtr NativeMethodInfoPtr_RequiresNotNull_Public_Static_Void_Object_String_Int32_0;

		// Token: 0x040012F3 RID: 4851
		private static readonly IntPtr NativeMethodInfoPtr_RequiresNotNullItems_Public_Static_Void_IList_1_T_String_0;

		// Token: 0x040012F4 RID: 4852
		private static readonly IntPtr NativeMethodInfoPtr_GetParamName_Private_Static_String_String_Int32_0;

		// Token: 0x040012F5 RID: 4853
		private static readonly IntPtr NativeMethodInfoPtr_RequiresArrayRange_Public_Static_Void_IList_1_T_Int32_Int32_String_String_0;

		// Token: 0x02000354 RID: 852
		private sealed class MethodInfoStoreGeneric_RequiresNotNullItems_Public_Static_Void_IList_1_T_String_0<T>
		{
			// Token: 0x040012F6 RID: 4854
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ContractUtils.NativeMethodInfoPtr_RequiresNotNullItems_Public_Static_Void_IList_1_T_String_0, Il2CppClassPointerStore<ContractUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000355 RID: 853
		private sealed class MethodInfoStoreGeneric_RequiresArrayRange_Public_Static_Void_IList_1_T_Int32_Int32_String_String_0<T>
		{
			// Token: 0x040012F7 RID: 4855
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ContractUtils.NativeMethodInfoPtr_RequiresArrayRange_Public_Static_Void_IList_1_T_Int32_Int32_String_String_0, Il2CppClassPointerStore<ContractUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
