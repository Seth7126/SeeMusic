using System;
using CodeStage.AntiCheat.Genuine.CodeHash;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace CodeStage.AntiCheat.Examples.Genuine
{
	// Token: 0x02000002 RID: 2
	public class GenuineValidatorExample : MonoBehaviour
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185809, XrefRangeEnd = 1185821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetHash(string firstBuildHash)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(firstBuildHash);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenuineValidatorExample.NativeMethodInfoPtr_GetHash_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A4 File Offset: 0x000002A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185821, XrefRangeEnd = 1185833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenuineValidatorExample.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020E8 File Offset: 0x000002E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185833, XrefRangeEnd = 1185847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGUI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenuineValidatorExample.NativeMethodInfoPtr_OnGUI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000212C File Offset: 0x0000032C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185847, XrefRangeEnd = 1185852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCheckHashClick()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenuineValidatorExample.NativeMethodInfoPtr_OnCheckHashClick_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002170 File Offset: 0x00000370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185852, XrefRangeEnd = 1185926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGotHash(HashGeneratorResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenuineValidatorExample.NativeMethodInfoPtr_OnGotHash_Private_Void_HashGeneratorResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021CC File Offset: 0x000003CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185926, XrefRangeEnd = 1185930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> BytesToUnicodeChars(Il2CppStructArray<byte> input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenuineValidatorExample.NativeMethodInfoPtr_BytesToUnicodeChars_Public_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000222C File Offset: 0x0000042C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185930, XrefRangeEnd = 1185934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> UnicodeCharsToBytes(Il2CppStructArray<char> input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenuineValidatorExample.NativeMethodInfoPtr_UnicodeCharsToBytes_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000228C File Offset: 0x0000048C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenuineValidatorExample()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenuineValidatorExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022D8 File Offset: 0x000004D8
		// Note: this type is marked as 'beforefieldinit'.
		static GenuineValidatorExample()
		{
			Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Examples.Genuine.Runtime.dll", "CodeStage.AntiCheat.Examples.Genuine", "GenuineValidatorExample");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr);
			GenuineValidatorExample.NativeFieldInfoPtr_StringKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, "StringKey");
			GenuineValidatorExample.NativeFieldInfoPtr_FileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, "FileName");
			GenuineValidatorExample.NativeFieldInfoPtr_Separator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, "Separator");
			GenuineValidatorExample.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, "status");
			GenuineValidatorExample.NativeMethodInfoPtr_GetHash_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, 100663297);
			GenuineValidatorExample.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, 100663298);
			GenuineValidatorExample.NativeMethodInfoPtr_OnGUI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, 100663299);
			GenuineValidatorExample.NativeMethodInfoPtr_OnCheckHashClick_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, 100663300);
			GenuineValidatorExample.NativeMethodInfoPtr_OnGotHash_Private_Void_HashGeneratorResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, 100663301);
			GenuineValidatorExample.NativeMethodInfoPtr_BytesToUnicodeChars_Public_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, 100663302);
			GenuineValidatorExample.NativeMethodInfoPtr_UnicodeCharsToBytes_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, 100663303);
			GenuineValidatorExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenuineValidatorExample>.NativeClassPtr, 100663304);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000023F8 File Offset: 0x000005F8
		public GenuineValidatorExample(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002404 File Offset: 0x00000604
		// (set) Token: 0x0600000C RID: 12 RVA: 0x0000242F File Offset: 0x0000062F
		public unsafe static Il2CppStructArray<char> StringKey
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenuineValidatorExample.NativeFieldInfoPtr_StringKey, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenuineValidatorExample.NativeFieldInfoPtr_StringKey, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002444 File Offset: 0x00000644
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002464 File Offset: 0x00000664
		public unsafe static string FileName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenuineValidatorExample.NativeFieldInfoPtr_FileName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenuineValidatorExample.NativeFieldInfoPtr_FileName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000F RID: 15 RVA: 0x0000247C File Offset: 0x0000067C
		// (set) Token: 0x06000010 RID: 16 RVA: 0x0000249C File Offset: 0x0000069C
		public unsafe static string Separator
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenuineValidatorExample.NativeFieldInfoPtr_Separator, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenuineValidatorExample.NativeFieldInfoPtr_Separator, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000024B4 File Offset: 0x000006B4
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000024DD File Offset: 0x000006DD
		public unsafe string status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenuineValidatorExample.NativeFieldInfoPtr_status);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenuineValidatorExample.NativeFieldInfoPtr_status), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_StringKey;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_FileName;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_Separator;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_status;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_GetHash_Public_Static_String_String_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_OnGUI_Private_Void_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_OnCheckHashClick_Private_Void_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_OnGotHash_Private_Void_HashGeneratorResult_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_BytesToUnicodeChars_Public_Static_Il2CppStructArray_1_Char_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_UnicodeCharsToBytes_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Char_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
