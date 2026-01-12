using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x0200071B RID: 1819
	public static class KeyValuePair : Object
	{
		// Token: 0x0600597C RID: 22908 RVA: 0x001E5F18 File Offset: 0x001E4118
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1361347, RefRangeEnd = 1361349, XrefRangeStart = 1361337, XrefRangeEnd = 1361347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string PairToString(Object key, Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyValuePair.NativeMethodInfoPtr_PairToString_Internal_Static_String_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600597D RID: 22909 RVA: 0x001E5F83 File Offset: 0x001E4183
		// Note: this type is marked as 'beforefieldinit'.
		static KeyValuePair()
		{
			Il2CppClassPointerStore<KeyValuePair>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Generic", "KeyValuePair");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyValuePair>.NativeClassPtr);
			KeyValuePair.NativeMethodInfoPtr_PairToString_Internal_Static_String_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyValuePair>.NativeClassPtr, 100675283);
		}

		// Token: 0x0600597E RID: 22910 RVA: 0x0000215C File Offset: 0x0000035C
		public KeyValuePair(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004B18 RID: 19224
		private static readonly IntPtr NativeMethodInfoPtr_PairToString_Internal_Static_String_Object_Object_0;
	}
}
