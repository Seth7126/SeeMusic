using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Reflection;

namespace NJsonSchema
{
	// Token: 0x02000002 RID: 2
	public static class ObservableCollectionExtensions : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1070641, RefRangeEnd = 1070642, XrefRangeStart = 1070640, XrefRangeEnd = 1070641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Count<T>(this ObservableCollection<T> collection, Func<T, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollectionExtensions.MethodInfoStoreGeneric_Count_Public_Static_Int32_ObservableCollection_1_T_Func_2_T_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020C0 File Offset: 0x000002C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1070643, RefRangeEnd = 1070644, XrefRangeStart = 1070642, XrefRangeEnd = 1070643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T First<T>(this ObservableCollection<T> collection, Func<T, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollectionExtensions.MethodInfoStoreGeneric_First_Public_Static_T_ObservableCollection_1_T_Func_2_T_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002130 File Offset: 0x00000330
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1070645, RefRangeEnd = 1070647, XrefRangeStart = 1070644, XrefRangeEnd = 1070645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T FirstOrDefault<T>(this ObservableCollection<T> collection, Func<T, bool> predicate) where T : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollectionExtensions.MethodInfoStoreGeneric_FirstOrDefault_Public_Static_T_ObservableCollection_1_T_Func_2_T_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000021A0 File Offset: 0x000003A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1070647, RefRangeEnd = 1070648, XrefRangeStart = 1070647, XrefRangeEnd = 1070647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T FirstOrDefault<T>(this ObservableCollection<T> collection) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollectionExtensions.MethodInfoStoreGeneric_FirstOrDefault_Public_Static_T_ObservableCollection_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021F8 File Offset: 0x000003F8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1070649, RefRangeEnd = 1070653, XrefRangeStart = 1070648, XrefRangeEnd = 1070649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Any<T>(this ObservableCollection<T> collection, Func<T, bool> predicate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollectionExtensions.MethodInfoStoreGeneric_Any_Public_Static_Boolean_ObservableCollection_1_T_Func_2_T_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002268 File Offset: 0x00000468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070653, XrefRangeEnd = 1070660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowNoMatchingElement()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObservableCollectionExtensions.NativeMethodInfoPtr_ThrowNoMatchingElement_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000229C File Offset: 0x0000049C
		// Note: this type is marked as 'beforefieldinit'.
		static ObservableCollectionExtensions()
		{
			Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "ObservableCollectionExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr);
			ObservableCollectionExtensions.NativeMethodInfoPtr_Count_Public_Static_Int32_ObservableCollection_1_T_Func_2_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr, 100663297);
			ObservableCollectionExtensions.NativeMethodInfoPtr_First_Public_Static_T_ObservableCollection_1_T_Func_2_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr, 100663298);
			ObservableCollectionExtensions.NativeMethodInfoPtr_FirstOrDefault_Public_Static_T_ObservableCollection_1_T_Func_2_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr, 100663299);
			ObservableCollectionExtensions.NativeMethodInfoPtr_FirstOrDefault_Public_Static_T_ObservableCollection_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr, 100663300);
			ObservableCollectionExtensions.NativeMethodInfoPtr_Any_Public_Static_Boolean_ObservableCollection_1_T_Func_2_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr, 100663301);
			ObservableCollectionExtensions.NativeMethodInfoPtr_ThrowNoMatchingElement_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr, 100663302);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002344 File Offset: 0x00000544
		public ObservableCollectionExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr_Count_Public_Static_Int32_ObservableCollection_1_T_Func_2_T_Boolean_0;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_First_Public_Static_T_ObservableCollection_1_T_Func_2_T_Boolean_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_FirstOrDefault_Public_Static_T_ObservableCollection_1_T_Func_2_T_Boolean_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_FirstOrDefault_Public_Static_T_ObservableCollection_1_T_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_Any_Public_Static_Boolean_ObservableCollection_1_T_Func_2_T_Boolean_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_ThrowNoMatchingElement_Private_Static_Void_0;

		// Token: 0x02000003 RID: 3
		private sealed class MethodInfoStoreGeneric_Count_Public_Static_Int32_ObservableCollection_1_T_Func_2_T_Boolean_0<T>
		{
			// Token: 0x04000007 RID: 7
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObservableCollectionExtensions.NativeMethodInfoPtr_Count_Public_Static_Int32_ObservableCollection_1_T_Func_2_T_Boolean_0, Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000004 RID: 4
		private sealed class MethodInfoStoreGeneric_First_Public_Static_T_ObservableCollection_1_T_Func_2_T_Boolean_0<T>
		{
			// Token: 0x04000008 RID: 8
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObservableCollectionExtensions.NativeMethodInfoPtr_First_Public_Static_T_ObservableCollection_1_T_Func_2_T_Boolean_0, Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000005 RID: 5
		private sealed class MethodInfoStoreGeneric_FirstOrDefault_Public_Static_T_ObservableCollection_1_T_Func_2_T_Boolean_0<T>
		{
			// Token: 0x04000009 RID: 9
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObservableCollectionExtensions.NativeMethodInfoPtr_FirstOrDefault_Public_Static_T_ObservableCollection_1_T_Func_2_T_Boolean_0, Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000006 RID: 6
		private sealed class MethodInfoStoreGeneric_FirstOrDefault_Public_Static_T_ObservableCollection_1_T_0<T>
		{
			// Token: 0x0400000A RID: 10
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObservableCollectionExtensions.NativeMethodInfoPtr_FirstOrDefault_Public_Static_T_ObservableCollection_1_T_0, Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000007 RID: 7
		private sealed class MethodInfoStoreGeneric_Any_Public_Static_Boolean_ObservableCollection_1_T_Func_2_T_Boolean_0<T>
		{
			// Token: 0x0400000B RID: 11
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObservableCollectionExtensions.NativeMethodInfoPtr_Any_Public_Static_Boolean_ObservableCollection_1_T_Func_2_T_Boolean_0, Il2CppClassPointerStore<ObservableCollectionExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
