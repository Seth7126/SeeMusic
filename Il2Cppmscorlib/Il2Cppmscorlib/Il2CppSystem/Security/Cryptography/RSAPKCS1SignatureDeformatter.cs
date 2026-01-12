using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003DA RID: 986
	public class RSAPKCS1SignatureDeformatter : AsymmetricSignatureDeformatter
	{
		// Token: 0x06003029 RID: 12329 RVA: 0x0010F210 File Offset: 0x0010D410
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RSAPKCS1SignatureDeformatter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RSAPKCS1SignatureDeformatter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RSAPKCS1SignatureDeformatter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x0010F25C File Offset: 0x0010D45C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1315500, RefRangeEnd = 1315503, XrefRangeStart = 1315499, XrefRangeEnd = 1315500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RSAPKCS1SignatureDeformatter(AsymmetricAlgorithm key)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RSAPKCS1SignatureDeformatter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RSAPKCS1SignatureDeformatter.NativeMethodInfoPtr__ctor_Public_Void_AsymmetricAlgorithm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x0010F2C0 File Offset: 0x0010D4C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315503, XrefRangeEnd = 1315511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetHashAlgorithm(string strName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RSAPKCS1SignatureDeformatter.NativeMethodInfoPtr_SetHashAlgorithm_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600302C RID: 12332 RVA: 0x0010F324 File Offset: 0x0010D524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315511, XrefRangeEnd = 1315524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetKey(AsymmetricAlgorithm key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RSAPKCS1SignatureDeformatter.NativeMethodInfoPtr_SetKey_Public_Virtual_Void_AsymmetricAlgorithm_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600302D RID: 12333 RVA: 0x0010F388 File Offset: 0x0010D588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315524, XrefRangeEnd = 1315528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool VerifySignature(Il2CppStructArray<byte> rgbHash, Il2CppStructArray<byte> rgbSignature)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgbHash);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgbSignature);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RSAPKCS1SignatureDeformatter.NativeMethodInfoPtr_VerifySignature_Public_Virtual_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600302E RID: 12334 RVA: 0x0010F414 File Offset: 0x0010D614
		// Note: this type is marked as 'beforefieldinit'.
		static RSAPKCS1SignatureDeformatter()
		{
			Il2CppClassPointerStore<RSAPKCS1SignatureDeformatter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RSAPKCS1SignatureDeformatter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RSAPKCS1SignatureDeformatter>.NativeClassPtr);
			RSAPKCS1SignatureDeformatter.NativeFieldInfoPtr_rsa = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RSAPKCS1SignatureDeformatter>.NativeClassPtr, "rsa");
			RSAPKCS1SignatureDeformatter.NativeFieldInfoPtr_hashName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RSAPKCS1SignatureDeformatter>.NativeClassPtr, "hashName");
			RSAPKCS1SignatureDeformatter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RSAPKCS1SignatureDeformatter>.NativeClassPtr, 100670081);
			RSAPKCS1SignatureDeformatter.NativeMethodInfoPtr__ctor_Public_Void_AsymmetricAlgorithm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RSAPKCS1SignatureDeformatter>.NativeClassPtr, 100670082);
			RSAPKCS1SignatureDeformatter.NativeMethodInfoPtr_SetHashAlgorithm_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RSAPKCS1SignatureDeformatter>.NativeClassPtr, 100670083);
			RSAPKCS1SignatureDeformatter.NativeMethodInfoPtr_SetKey_Public_Virtual_Void_AsymmetricAlgorithm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RSAPKCS1SignatureDeformatter>.NativeClassPtr, 100670084);
			RSAPKCS1SignatureDeformatter.NativeMethodInfoPtr_VerifySignature_Public_Virtual_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RSAPKCS1SignatureDeformatter>.NativeClassPtr, 100670085);
		}

		// Token: 0x0600302F RID: 12335 RVA: 0x00102024 File Offset: 0x00100224
		public RSAPKCS1SignatureDeformatter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x0010F4D0 File Offset: 0x0010D6D0
		// (set) Token: 0x06003031 RID: 12337 RVA: 0x0010F504 File Offset: 0x0010D704
		public unsafe AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique rsa
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAPKCS1SignatureDeformatter.NativeFieldInfoPtr_rsa);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAPKCS1SignatureDeformatter.NativeFieldInfoPtr_rsa), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06003032 RID: 12338 RVA: 0x0010F52C File Offset: 0x0010D72C
		// (set) Token: 0x06003033 RID: 12339 RVA: 0x0010F555 File Offset: 0x0010D755
		public unsafe string hashName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAPKCS1SignatureDeformatter.NativeFieldInfoPtr_hashName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RSAPKCS1SignatureDeformatter.NativeFieldInfoPtr_hashName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040029EF RID: 10735
		private static readonly IntPtr NativeFieldInfoPtr_rsa;

		// Token: 0x040029F0 RID: 10736
		private static readonly IntPtr NativeFieldInfoPtr_hashName;

		// Token: 0x040029F1 RID: 10737
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040029F2 RID: 10738
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AsymmetricAlgorithm_0;

		// Token: 0x040029F3 RID: 10739
		private static readonly IntPtr NativeMethodInfoPtr_SetHashAlgorithm_Public_Virtual_Void_String_0;

		// Token: 0x040029F4 RID: 10740
		private static readonly IntPtr NativeMethodInfoPtr_SetKey_Public_Virtual_Void_AsymmetricAlgorithm_0;

		// Token: 0x040029F5 RID: 10741
		private static readonly IntPtr NativeMethodInfoPtr_VerifySignature_Public_Virtual_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;
	}
}
