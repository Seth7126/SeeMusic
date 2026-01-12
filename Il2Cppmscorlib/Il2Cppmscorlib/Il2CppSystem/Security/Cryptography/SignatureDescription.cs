using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003C9 RID: 969
	public class SignatureDescription : Object
	{
		// Token: 0x06002F2D RID: 12077 RVA: 0x0010A900 File Offset: 0x00108B00
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SignatureDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170009F5 RID: 2549
		// (set) Token: 0x06002F2E RID: 12078 RVA: 0x0010A94C File Offset: 0x00108B4C
		public unsafe string KeyAlgorithm
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureDescription.NativeMethodInfoPtr_set_KeyAlgorithm_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170009F6 RID: 2550
		// (set) Token: 0x06002F2F RID: 12079 RVA: 0x0010A9A8 File Offset: 0x00108BA8
		public unsafe string DigestAlgorithm
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureDescription.NativeMethodInfoPtr_set_DigestAlgorithm_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (set) Token: 0x06002F30 RID: 12080 RVA: 0x0010AA04 File Offset: 0x00108C04
		public unsafe string FormatterAlgorithm
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureDescription.NativeMethodInfoPtr_set_FormatterAlgorithm_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (set) Token: 0x06002F31 RID: 12081 RVA: 0x0010AA60 File Offset: 0x00108C60
		public unsafe string DeformatterAlgorithm
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SignatureDescription.NativeMethodInfoPtr_set_DeformatterAlgorithm_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x0010AABC File Offset: 0x00108CBC
		// Note: this type is marked as 'beforefieldinit'.
		static SignatureDescription()
		{
			Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "SignatureDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr);
			SignatureDescription.NativeFieldInfoPtr__strKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr, "_strKey");
			SignatureDescription.NativeFieldInfoPtr__strDigest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr, "_strDigest");
			SignatureDescription.NativeFieldInfoPtr__strFormatter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr, "_strFormatter");
			SignatureDescription.NativeFieldInfoPtr__strDeformatter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr, "_strDeformatter");
			SignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr, 100669966);
			SignatureDescription.NativeMethodInfoPtr_set_KeyAlgorithm_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr, 100669967);
			SignatureDescription.NativeMethodInfoPtr_set_DigestAlgorithm_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr, 100669968);
			SignatureDescription.NativeMethodInfoPtr_set_FormatterAlgorithm_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr, 100669969);
			SignatureDescription.NativeMethodInfoPtr_set_DeformatterAlgorithm_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SignatureDescription>.NativeClassPtr, 100669970);
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x0000215C File Offset: 0x0000035C
		public SignatureDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002F34 RID: 12084 RVA: 0x0010ABA0 File Offset: 0x00108DA0
		// (set) Token: 0x06002F35 RID: 12085 RVA: 0x0010ABC9 File Offset: 0x00108DC9
		public unsafe string _strKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SignatureDescription.NativeFieldInfoPtr__strKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SignatureDescription.NativeFieldInfoPtr__strKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06002F36 RID: 12086 RVA: 0x0010ABF0 File Offset: 0x00108DF0
		// (set) Token: 0x06002F37 RID: 12087 RVA: 0x0010AC19 File Offset: 0x00108E19
		public unsafe string _strDigest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SignatureDescription.NativeFieldInfoPtr__strDigest);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SignatureDescription.NativeFieldInfoPtr__strDigest), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06002F38 RID: 12088 RVA: 0x0010AC40 File Offset: 0x00108E40
		// (set) Token: 0x06002F39 RID: 12089 RVA: 0x0010AC69 File Offset: 0x00108E69
		public unsafe string _strFormatter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SignatureDescription.NativeFieldInfoPtr__strFormatter);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SignatureDescription.NativeFieldInfoPtr__strFormatter), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06002F3A RID: 12090 RVA: 0x0010AC90 File Offset: 0x00108E90
		// (set) Token: 0x06002F3B RID: 12091 RVA: 0x0010ACB9 File Offset: 0x00108EB9
		public unsafe string _strDeformatter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SignatureDescription.NativeFieldInfoPtr__strDeformatter);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SignatureDescription.NativeFieldInfoPtr__strDeformatter), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400294C RID: 10572
		private static readonly IntPtr NativeFieldInfoPtr__strKey;

		// Token: 0x0400294D RID: 10573
		private static readonly IntPtr NativeFieldInfoPtr__strDigest;

		// Token: 0x0400294E RID: 10574
		private static readonly IntPtr NativeFieldInfoPtr__strFormatter;

		// Token: 0x0400294F RID: 10575
		private static readonly IntPtr NativeFieldInfoPtr__strDeformatter;

		// Token: 0x04002950 RID: 10576
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002951 RID: 10577
		private static readonly IntPtr NativeMethodInfoPtr_set_KeyAlgorithm_Public_set_Void_String_0;

		// Token: 0x04002952 RID: 10578
		private static readonly IntPtr NativeMethodInfoPtr_set_DigestAlgorithm_Public_set_Void_String_0;

		// Token: 0x04002953 RID: 10579
		private static readonly IntPtr NativeMethodInfoPtr_set_FormatterAlgorithm_Public_set_Void_String_0;

		// Token: 0x04002954 RID: 10580
		private static readonly IntPtr NativeMethodInfoPtr_set_DeformatterAlgorithm_Public_set_Void_String_0;
	}
}
