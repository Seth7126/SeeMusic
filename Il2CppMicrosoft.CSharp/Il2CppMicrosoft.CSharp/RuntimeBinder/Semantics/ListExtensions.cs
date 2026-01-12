using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000052 RID: 82
	public static class ListExtensions : Object
	{
		// Token: 0x06000445 RID: 1093 RVA: 0x0001C814 File Offset: 0x0001AA14
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 970082, RefRangeEnd = 970096, XrefRangeStart = 970082, XrefRangeEnd = 970082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEmpty<T>(this List<T> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListExtensions.MethodInfoStoreGeneric_IsEmpty_Public_Static_Boolean_List_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0001C86C File Offset: 0x0001AA6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970097, RefRangeEnd = 970099, XrefRangeStart = 970096, XrefRangeEnd = 970097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T Head<T>(this List<T> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListExtensions.MethodInfoStoreGeneric_Head_Public_Static_T_List_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0001C8C4 File Offset: 0x0001AAC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970103, RefRangeEnd = 970104, XrefRangeStart = 970099, XrefRangeEnd = 970103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<T> Tail<T>(this List<T> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListExtensions.MethodInfoStoreGeneric_Tail_Public_Static_List_1_T_List_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0001C924 File Offset: 0x0001AB24
		// Note: this type is marked as 'beforefieldinit'.
		static ListExtensions()
		{
			Il2CppClassPointerStore<ListExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ListExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListExtensions>.NativeClassPtr);
			ListExtensions.NativeMethodInfoPtr_IsEmpty_Public_Static_Boolean_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListExtensions>.NativeClassPtr, 100663922);
			ListExtensions.NativeMethodInfoPtr_Head_Public_Static_T_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListExtensions>.NativeClassPtr, 100663923);
			ListExtensions.NativeMethodInfoPtr_Tail_Public_Static_List_1_T_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListExtensions>.NativeClassPtr, 100663924);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x000020F4 File Offset: 0x000002F4
		public ListExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Public_Static_Boolean_List_1_T_0;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeMethodInfoPtr_Head_Public_Static_T_List_1_T_0;

		// Token: 0x040004A9 RID: 1193
		private static readonly IntPtr NativeMethodInfoPtr_Tail_Public_Static_List_1_T_List_1_T_0;

		// Token: 0x02000053 RID: 83
		private sealed class MethodInfoStoreGeneric_IsEmpty_Public_Static_Boolean_List_1_T_0<T>
		{
			// Token: 0x040004AA RID: 1194
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ListExtensions.NativeMethodInfoPtr_IsEmpty_Public_Static_Boolean_List_1_T_0, Il2CppClassPointerStore<ListExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000054 RID: 84
		private sealed class MethodInfoStoreGeneric_Head_Public_Static_T_List_1_T_0<T>
		{
			// Token: 0x040004AB RID: 1195
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ListExtensions.NativeMethodInfoPtr_Head_Public_Static_T_List_1_T_0, Il2CppClassPointerStore<ListExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000055 RID: 85
		private sealed class MethodInfoStoreGeneric_Tail_Public_Static_List_1_T_List_1_T_0<T>
		{
			// Token: 0x040004AC RID: 1196
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ListExtensions.NativeMethodInfoPtr_Tail_Public_Static_List_1_T_List_1_T_0, Il2CppClassPointerStore<ListExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
