using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Utils
{
	// Token: 0x02000002 RID: 2
	public static class Base64Utils : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091948, XrefRangeEnd = 1091957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FromBase64ToString(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Base64Utils.NativeMethodInfoPtr_FromBase64ToString_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A4 File Offset: 0x000002A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1091957, XrefRangeEnd = 1091966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> FromBase64ToChars(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Base64Utils.NativeMethodInfoPtr_FromBase64ToChars_Public_Static_Il2CppStructArray_1_Char_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002104 File Offset: 0x00000304
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1091975, RefRangeEnd = 1091978, XrefRangeStart = 1091966, XrefRangeEnd = 1091975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToBase64(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Base64Utils.NativeMethodInfoPtr_ToBase64_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002158 File Offset: 0x00000358
		[CallerCount(50)]
		[CachedScanResults(RefRangeStart = 1091987, RefRangeEnd = 1092037, XrefRangeStart = 1091978, XrefRangeEnd = 1091987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToBase64(Il2CppStructArray<char> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Base64Utils.NativeMethodInfoPtr_ToBase64_Public_Static_String_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021AC File Offset: 0x000003AC
		// Note: this type is marked as 'beforefieldinit'.
		static Base64Utils()
		{
			Il2CppClassPointerStore<Base64Utils>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Utils", "Base64Utils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Base64Utils>.NativeClassPtr);
			Base64Utils.NativeMethodInfoPtr_FromBase64ToString_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Base64Utils>.NativeClassPtr, 100663297);
			Base64Utils.NativeMethodInfoPtr_FromBase64ToChars_Public_Static_Il2CppStructArray_1_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Base64Utils>.NativeClassPtr, 100663298);
			Base64Utils.NativeMethodInfoPtr_ToBase64_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Base64Utils>.NativeClassPtr, 100663299);
			Base64Utils.NativeMethodInfoPtr_ToBase64_Public_Static_String_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Base64Utils>.NativeClassPtr, 100663300);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000222C File Offset: 0x0000042C
		public Base64Utils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr_FromBase64ToString_Public_Static_String_String_0;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_FromBase64ToChars_Public_Static_Il2CppStructArray_1_Char_String_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_ToBase64_Public_Static_String_String_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_ToBase64_Public_Static_String_Il2CppStructArray_1_Char_0;
	}
}
