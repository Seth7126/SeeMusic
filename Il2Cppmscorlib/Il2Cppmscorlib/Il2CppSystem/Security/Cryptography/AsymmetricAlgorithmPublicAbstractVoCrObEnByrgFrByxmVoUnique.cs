using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003BF RID: 959
	[ObfuscatedName("System.Security.Cryptography.RSA")]
	public class AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique : AsymmetricAlgorithm
	{
		// Token: 0x06002E8C RID: 11916 RVA: 0x00107468 File Offset: 0x00105668
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x001074B4 File Offset: 0x001056B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1313490, RefRangeEnd = 1313491, XrefRangeStart = 1313485, XrefRangeEnd = 1313490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_Create_Public_Static_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>(intPtr3) : null;
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x001074FC File Offset: 0x001056FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313491, XrefRangeEnd = 1313499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<byte> EncryptValue(Il2CppStructArray<byte> rgb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_EncryptValue_Public_Virtual_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x00107574 File Offset: 0x00105774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313499, XrefRangeEnd = 1313569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FromXmlString(string xmlString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_FromXmlString_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E90 RID: 11920 RVA: 0x001075D8 File Offset: 0x001057D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1313569, XrefRangeEnd = 1313641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToXmlString(bool includePrivateParameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref includePrivateParameters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_ToXmlString_Public_Virtual_String_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002E91 RID: 11921 RVA: 0x00107640 File Offset: 0x00105840
		[CallerCount(0)]
		public unsafe virtual RSAParameters ExportParameters(bool includePrivateParameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref includePrivateParameters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_ExportParameters_Public_Abstract_Virtual_New_RSAParameters_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new RSAParameters(intPtr);
			}
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x001076A8 File Offset: 0x001058A8
		[CallerCount(0)]
		public unsafe virtual void ImportParameters(RSAParameters parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parameters));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_ImportParameters_Public_Abstract_Virtual_New_Void_RSAParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x00107714 File Offset: 0x00105914
		// Note: this type is marked as 'beforefieldinit'.
		static AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique()
		{
			Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RSA");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>.NativeClassPtr);
			AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>.NativeClassPtr, 100669874);
			AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_Create_Public_Static_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>.NativeClassPtr, 100669875);
			AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_EncryptValue_Public_Virtual_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>.NativeClassPtr, 100669876);
			AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_FromXmlString_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>.NativeClassPtr, 100669877);
			AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_ToXmlString_Public_Virtual_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>.NativeClassPtr, 100669878);
			AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_ExportParameters_Public_Abstract_Virtual_New_RSAParameters_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>.NativeClassPtr, 100669879);
			AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique.NativeMethodInfoPtr_ImportParameters_Public_Abstract_Virtual_New_Void_RSAParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique>.NativeClassPtr, 100669880);
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x00101D58 File Offset: 0x000FFF58
		public AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040028D9 RID: 10457
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040028DA RID: 10458
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AsymmetricAlgorithmPublicAbstractVoCrObEnByrgFrByxmVoUnique_0;

		// Token: 0x040028DB RID: 10459
		private static readonly IntPtr NativeMethodInfoPtr_EncryptValue_Public_Virtual_New_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040028DC RID: 10460
		private static readonly IntPtr NativeMethodInfoPtr_FromXmlString_Public_Virtual_Void_String_0;

		// Token: 0x040028DD RID: 10461
		private static readonly IntPtr NativeMethodInfoPtr_ToXmlString_Public_Virtual_String_Boolean_0;

		// Token: 0x040028DE RID: 10462
		private static readonly IntPtr NativeMethodInfoPtr_ExportParameters_Public_Abstract_Virtual_New_RSAParameters_Boolean_0;

		// Token: 0x040028DF RID: 10463
		private static readonly IntPtr NativeMethodInfoPtr_ImportParameters_Public_Abstract_Virtual_New_Void_RSAParameters_0;
	}
}
