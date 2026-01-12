using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace MoreLinq
{
	// Token: 0x02000002 RID: 2
	public static class MoreEnumerable : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185509, XrefRangeEnd = 1185521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception OnAssertCountFailure(int cmp, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cmp;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MoreEnumerable.NativeMethodInfoPtr_OnAssertCountFailure_Private_Static_Exception_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020BC File Offset: 0x000002BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185521, XrefRangeEnd = 1185537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception OnFolderSourceSizeError(int cmp, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cmp;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MoreEnumerable.NativeMethodInfoPtr_OnFolderSourceSizeError_Private_Static_Exception_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002128 File Offset: 0x00000328
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1185552, RefRangeEnd = 1185554, XrefRangeStart = 1185537, XrefRangeEnd = 1185552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MoreEnumerable.MethodInfoStoreGeneric_ForEach_Public_Static_Void_IEnumerable_1_T_Action_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000218C File Offset: 0x0000038C
		// Note: this type is marked as 'beforefieldinit'.
		static MoreEnumerable()
		{
			Il2CppClassPointerStore<MoreEnumerable>.NativeClassPtr = IL2CPP.GetIl2CppClass("MoreLinq.dll", "MoreLinq", "MoreEnumerable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MoreEnumerable>.NativeClassPtr);
			MoreEnumerable.NativeFieldInfoPtr_DefaultErrorSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MoreEnumerable>.NativeClassPtr, "DefaultErrorSelector");
			MoreEnumerable.NativeFieldInfoPtr_OrdinalNumbers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MoreEnumerable>.NativeClassPtr, "OrdinalNumbers");
			MoreEnumerable.NativeFieldInfoPtr_OnFolderSourceSizeErrorSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MoreEnumerable>.NativeClassPtr, "OnFolderSourceSizeErrorSelector");
			MoreEnumerable.NativeMethodInfoPtr_OnAssertCountFailure_Private_Static_Exception_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MoreEnumerable>.NativeClassPtr, 100663297);
			MoreEnumerable.NativeMethodInfoPtr_OnFolderSourceSizeError_Private_Static_Exception_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MoreEnumerable>.NativeClassPtr, 100663298);
			MoreEnumerable.NativeMethodInfoPtr_ForEach_Public_Static_Void_IEnumerable_1_T_Action_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MoreEnumerable>.NativeClassPtr, 100663299);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002234 File Offset: 0x00000434
		public MoreEnumerable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002240 File Offset: 0x00000440
		// (set) Token: 0x06000007 RID: 7 RVA: 0x0000226B File Offset: 0x0000046B
		public unsafe static Func<int, int, Exception> DefaultErrorSelector
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MoreEnumerable.NativeFieldInfoPtr_DefaultErrorSelector, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int, Exception>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MoreEnumerable.NativeFieldInfoPtr_DefaultErrorSelector, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002280 File Offset: 0x00000480
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000022AB File Offset: 0x000004AB
		public unsafe static Il2CppStringArray OrdinalNumbers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MoreEnumerable.NativeFieldInfoPtr_OrdinalNumbers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MoreEnumerable.NativeFieldInfoPtr_OrdinalNumbers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000022C0 File Offset: 0x000004C0
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000022EB File Offset: 0x000004EB
		public unsafe static Func<int, int, Exception> OnFolderSourceSizeErrorSelector
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MoreEnumerable.NativeFieldInfoPtr_OnFolderSourceSizeErrorSelector, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int, Exception>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MoreEnumerable.NativeFieldInfoPtr_OnFolderSourceSizeErrorSelector, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_DefaultErrorSelector;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_OrdinalNumbers;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_OnFolderSourceSizeErrorSelector;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_OnAssertCountFailure_Private_Static_Exception_Int32_Int32_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_OnFolderSourceSizeError_Private_Static_Exception_Int32_Int32_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_ForEach_Public_Static_Void_IEnumerable_1_T_Action_1_T_0;

		// Token: 0x02000003 RID: 3
		private sealed class MethodInfoStoreGeneric_ForEach_Public_Static_Void_IEnumerable_1_T_Action_1_T_0<T>
		{
			// Token: 0x04000007 RID: 7
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MoreEnumerable.NativeMethodInfoPtr_ForEach_Public_Static_Void_IEnumerable_1_T_Action_1_T_0, Il2CppClassPointerStore<MoreEnumerable>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
