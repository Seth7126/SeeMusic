using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000248 RID: 584
	public static class LazyInitializer : Object
	{
		// Token: 0x06001CEF RID: 7407 RVA: 0x000AD934 File Offset: 0x000ABB34
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1289057, RefRangeEnd = 1289062, XrefRangeStart = 1289056, XrefRangeEnd = 1289057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T EnsureInitialized<T>(ref T target) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(target);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LazyInitializer.MethodInfoStoreGeneric_EnsureInitialized_Public_Static_T_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				target = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
			}
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x000AD9AC File Offset: 0x000ABBAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289062, XrefRangeEnd = 1289063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T EnsureInitializedCore<T>(ref T target) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(target);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LazyInitializer.MethodInfoStoreGeneric_EnsureInitializedCore_Private_Static_T_byref_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				target = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
				return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
			}
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x000ADA24 File Offset: 0x000ABC24
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1289065, RefRangeEnd = 1289080, XrefRangeStart = 1289063, XrefRangeEnd = 1289065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T EnsureInitialized<T>(ref T target, Func<T> valueFactory) where T : class
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(target);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueFactory);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LazyInitializer.MethodInfoStoreGeneric_EnsureInitialized_Public_Static_T_byref_T_Func_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			target = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x000ADAB4 File Offset: 0x000ABCB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289080, XrefRangeEnd = 1289081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T EnsureInitializedCore<T>(ref T target, Func<T> valueFactory) where T : class
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(target);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueFactory);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LazyInitializer.MethodInfoStoreGeneric_EnsureInitializedCore_Private_Static_T_byref_T_Func_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			target = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x000ADB44 File Offset: 0x000ABD44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289083, RefRangeEnd = 1289084, XrefRangeStart = 1289081, XrefRangeEnd = 1289083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T EnsureInitialized<T>(ref T target, ref Object syncLock, Func<T> valueFactory) where T : class
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(target);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(syncLock);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueFactory);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(LazyInitializer.MethodInfoStoreGeneric_EnsureInitialized_Public_Static_T_byref_T_byref_Object_Func_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			target = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			IntPtr intPtr6 = intPtr2;
			syncLock = ((intPtr6 == 0) ? null : new Object(intPtr6));
			return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x000ADC0C File Offset: 0x000ABE0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289084, XrefRangeEnd = 1289092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T EnsureInitializedCore<T>(ref T target, ref Object syncLock, Func<T> valueFactory) where T : class
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(target);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(syncLock);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueFactory);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(LazyInitializer.MethodInfoStoreGeneric_EnsureInitializedCore_Private_Static_T_byref_T_byref_Object_Func_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			target = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			IntPtr intPtr6 = intPtr2;
			syncLock = ((intPtr6 == 0) ? null : new Object(intPtr6));
			return IL2CPP.PointerToValueGeneric<T>(intPtr3, false, true);
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x000ADCD4 File Offset: 0x000ABED4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1289097, RefRangeEnd = 1289098, XrefRangeStart = 1289092, XrefRangeEnd = 1289097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object EnsureLockInitialized(ref Object syncLock)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(syncLock);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LazyInitializer.NativeMethodInfoPtr_EnsureLockInitialized_Private_Static_Object_byref_Object_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				syncLock = ((intPtr4 == 0) ? null : new Object(intPtr4));
				IntPtr intPtr5 = intPtr2;
				return (intPtr5 != 0) ? Il2CppObjectPool.Get<Object>(intPtr5) : null;
			}
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x000ADD54 File Offset: 0x000ABF54
		// Note: this type is marked as 'beforefieldinit'.
		static LazyInitializer()
		{
			Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "LazyInitializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr);
			LazyInitializer.NativeMethodInfoPtr_EnsureInitialized_Public_Static_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr, 100667780);
			LazyInitializer.NativeMethodInfoPtr_EnsureInitializedCore_Private_Static_T_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr, 100667781);
			LazyInitializer.NativeMethodInfoPtr_EnsureInitialized_Public_Static_T_byref_T_Func_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr, 100667782);
			LazyInitializer.NativeMethodInfoPtr_EnsureInitializedCore_Private_Static_T_byref_T_Func_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr, 100667783);
			LazyInitializer.NativeMethodInfoPtr_EnsureInitialized_Public_Static_T_byref_T_byref_Object_Func_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr, 100667784);
			LazyInitializer.NativeMethodInfoPtr_EnsureInitializedCore_Private_Static_T_byref_T_byref_Object_Func_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr, 100667785);
			LazyInitializer.NativeMethodInfoPtr_EnsureLockInitialized_Private_Static_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr, 100667786);
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x0000215C File Offset: 0x0000035C
		public LazyInitializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001C83 RID: 7299
		private static readonly IntPtr NativeMethodInfoPtr_EnsureInitialized_Public_Static_T_byref_T_0;

		// Token: 0x04001C84 RID: 7300
		private static readonly IntPtr NativeMethodInfoPtr_EnsureInitializedCore_Private_Static_T_byref_T_0;

		// Token: 0x04001C85 RID: 7301
		private static readonly IntPtr NativeMethodInfoPtr_EnsureInitialized_Public_Static_T_byref_T_Func_1_T_0;

		// Token: 0x04001C86 RID: 7302
		private static readonly IntPtr NativeMethodInfoPtr_EnsureInitializedCore_Private_Static_T_byref_T_Func_1_T_0;

		// Token: 0x04001C87 RID: 7303
		private static readonly IntPtr NativeMethodInfoPtr_EnsureInitialized_Public_Static_T_byref_T_byref_Object_Func_1_T_0;

		// Token: 0x04001C88 RID: 7304
		private static readonly IntPtr NativeMethodInfoPtr_EnsureInitializedCore_Private_Static_T_byref_T_byref_Object_Func_1_T_0;

		// Token: 0x04001C89 RID: 7305
		private static readonly IntPtr NativeMethodInfoPtr_EnsureLockInitialized_Private_Static_Object_byref_Object_0;

		// Token: 0x02000249 RID: 585
		private sealed class MethodInfoStoreGeneric_EnsureInitialized_Public_Static_T_byref_T_0<T>
		{
			// Token: 0x04001C8A RID: 7306
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LazyInitializer.NativeMethodInfoPtr_EnsureInitialized_Public_Static_T_byref_T_0, Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200024A RID: 586
		private sealed class MethodInfoStoreGeneric_EnsureInitializedCore_Private_Static_T_byref_T_0<T>
		{
			// Token: 0x04001C8B RID: 7307
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LazyInitializer.NativeMethodInfoPtr_EnsureInitializedCore_Private_Static_T_byref_T_0, Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200024B RID: 587
		private sealed class MethodInfoStoreGeneric_EnsureInitialized_Public_Static_T_byref_T_Func_1_T_0<T>
		{
			// Token: 0x04001C8C RID: 7308
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LazyInitializer.NativeMethodInfoPtr_EnsureInitialized_Public_Static_T_byref_T_Func_1_T_0, Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200024C RID: 588
		private sealed class MethodInfoStoreGeneric_EnsureInitializedCore_Private_Static_T_byref_T_Func_1_T_0<T>
		{
			// Token: 0x04001C8D RID: 7309
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LazyInitializer.NativeMethodInfoPtr_EnsureInitializedCore_Private_Static_T_byref_T_Func_1_T_0, Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200024D RID: 589
		private sealed class MethodInfoStoreGeneric_EnsureInitialized_Public_Static_T_byref_T_byref_Object_Func_1_T_0<T>
		{
			// Token: 0x04001C8E RID: 7310
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LazyInitializer.NativeMethodInfoPtr_EnsureInitialized_Public_Static_T_byref_T_byref_Object_Func_1_T_0, Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200024E RID: 590
		private sealed class MethodInfoStoreGeneric_EnsureInitializedCore_Private_Static_T_byref_T_byref_Object_Func_1_T_0<T>
		{
			// Token: 0x04001C8F RID: 7311
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LazyInitializer.NativeMethodInfoPtr_EnsureInitializedCore_Private_Static_T_byref_T_byref_Object_Func_1_T_0, Il2CppClassPointerStore<LazyInitializer>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
