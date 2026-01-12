using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing.MiniJSON
{
	// Token: 0x02000009 RID: 9
	public static class MiniJsonExtensions : Object
	{
		// Token: 0x06000033 RID: 51 RVA: 0x0000304C File Offset: 0x0000124C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1185160, RefRangeEnd = 1185161, XrefRangeStart = 1185156, XrefRangeEnd = 1185160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetString(this Dictionary<string, Object> dic, string key, string defaultValue = "")
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dic);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiniJsonExtensions.NativeMethodInfoPtr_GetString_Public_Static_String_Dictionary_2_String_Object_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000030D0 File Offset: 0x000012D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1185162, RefRangeEnd = 1185163, XrefRangeStart = 1185161, XrefRangeEnd = 1185162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string toJson(this Dictionary<string, Object> obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiniJsonExtensions.NativeMethodInfoPtr_toJson_Public_Static_String_Dictionary_2_String_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003124 File Offset: 0x00001324
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1185162, RefRangeEnd = 1185163, XrefRangeStart = 1185162, XrefRangeEnd = 1185163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string toJson(this Dictionary<string, string> obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiniJsonExtensions.NativeMethodInfoPtr_toJson_Public_Static_String_Dictionary_2_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003178 File Offset: 0x00001378
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1185166, RefRangeEnd = 1185168, XrefRangeStart = 1185163, XrefRangeEnd = 1185166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<Object> ArrayListFromJson(this string json)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiniJsonExtensions.NativeMethodInfoPtr_ArrayListFromJson_Public_Static_List_1_Object_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000031D8 File Offset: 0x000013D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1185171, RefRangeEnd = 1185172, XrefRangeStart = 1185168, XrefRangeEnd = 1185171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<string, Object> HashtableFromJson(this string json)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MiniJsonExtensions.NativeMethodInfoPtr_HashtableFromJson_Public_Static_Dictionary_2_String_Object_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003238 File Offset: 0x00001438
		// Note: this type is marked as 'beforefieldinit'.
		static MiniJsonExtensions()
		{
			Il2CppClassPointerStore<MiniJsonExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Purchasing.Common.dll", "UnityEngine.Purchasing.MiniJSON", "MiniJsonExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MiniJsonExtensions>.NativeClassPtr);
			MiniJsonExtensions.NativeMethodInfoPtr_GetString_Public_Static_String_Dictionary_2_String_Object_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiniJsonExtensions>.NativeClassPtr, 100663328);
			MiniJsonExtensions.NativeMethodInfoPtr_toJson_Public_Static_String_Dictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiniJsonExtensions>.NativeClassPtr, 100663329);
			MiniJsonExtensions.NativeMethodInfoPtr_toJson_Public_Static_String_Dictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiniJsonExtensions>.NativeClassPtr, 100663330);
			MiniJsonExtensions.NativeMethodInfoPtr_ArrayListFromJson_Public_Static_List_1_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiniJsonExtensions>.NativeClassPtr, 100663331);
			MiniJsonExtensions.NativeMethodInfoPtr_HashtableFromJson_Public_Static_Dictionary_2_String_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MiniJsonExtensions>.NativeClassPtr, 100663332);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000024E8 File Offset: 0x000006E8
		public MiniJsonExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_Static_String_Dictionary_2_String_Object_String_String_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_toJson_Public_Static_String_Dictionary_2_String_Object_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_toJson_Public_Static_String_Dictionary_2_String_String_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_ArrayListFromJson_Public_Static_List_1_Object_String_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_HashtableFromJson_Public_Static_Dictionary_2_String_Object_String_0;
	}
}
