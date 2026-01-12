using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200005E RID: 94
	public static class SerializationExtensions : Object
	{
		// Token: 0x0600039D RID: 925 RVA: 0x00012078 File Offset: 0x00010278
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1064525, RefRangeEnd = 1064532, XrefRangeStart = 1064517, XrefRangeEnd = 1064525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TryGetString(this Dictionary<string, Object> dic, string key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dic);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationExtensions.NativeMethodInfoPtr_TryGetString_Public_Static_String_Dictionary_2_String_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000120E3 File Offset: 0x000102E3
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationExtensions()
		{
			Il2CppClassPointerStore<SerializationExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "SerializationExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializationExtensions>.NativeClassPtr);
			SerializationExtensions.NativeMethodInfoPtr_TryGetString_Public_Static_String_Dictionary_2_String_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationExtensions>.NativeClassPtr, 100663618);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00002510 File Offset: 0x00000710
		public SerializationExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400021C RID: 540
		private static readonly IntPtr NativeMethodInfoPtr_TryGetString_Public_Static_String_Dictionary_2_String_Object_String_0;
	}
}
