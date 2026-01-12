using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200000B RID: 11
	public static class ListExtension : Object
	{
		// Token: 0x06000028 RID: 40 RVA: 0x000029A0 File Offset: 0x00000BA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061747, RefRangeEnd = 1061748, XrefRangeStart = 1061746, XrefRangeEnd = 1061747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaObject ToJava(this List<string> values)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListExtension.NativeMethodInfoPtr_ToJava_Internal_Static_AndroidJavaObject_List_1_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002A00 File Offset: 0x00000C00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061781, RefRangeEnd = 1061782, XrefRangeStart = 1061748, XrefRangeEnd = 1061781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AndroidJavaObject ToJavaArray(List<string> values)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListExtension.NativeMethodInfoPtr_ToJavaArray_Private_Static_AndroidJavaObject_List_1_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AndroidJavaObject>(intPtr3) : null;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002A60 File Offset: 0x00000C60
		// Note: this type is marked as 'beforefieldinit'.
		static ListExtension()
		{
			Il2CppClassPointerStore<ListExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "ListExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListExtension>.NativeClassPtr);
			ListExtension.NativeMethodInfoPtr_ToJava_Internal_Static_AndroidJavaObject_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListExtension>.NativeClassPtr, 100663310);
			ListExtension.NativeMethodInfoPtr_ToJavaArray_Private_Static_AndroidJavaObject_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListExtension>.NativeClassPtr, 100663311);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002510 File Offset: 0x00000710
		public ListExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_ToJava_Internal_Static_AndroidJavaObject_List_1_String_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_ToJavaArray_Private_Static_AndroidJavaObject_List_1_String_0;
	}
}
