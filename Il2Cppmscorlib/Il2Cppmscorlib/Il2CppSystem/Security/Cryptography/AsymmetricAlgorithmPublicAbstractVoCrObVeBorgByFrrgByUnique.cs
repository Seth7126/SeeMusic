using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003A6 RID: 934
	[ObfuscatedName("System.Security.Cryptography.DSA")]
	public class AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique : AsymmetricAlgorithm
	{
		// Token: 0x06002D5A RID: 11610 RVA: 0x001019DC File Offset: 0x000FFBDC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x00101A28 File Offset: 0x000FFC28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1312379, RefRangeEnd = 1312380, XrefRangeStart = 1312375, XrefRangeEnd = 1312379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_Create_Public_Static_AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>(intPtr3) : null;
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x00101A70 File Offset: 0x000FFC70
		[CallerCount(0)]
		public unsafe virtual bool VerifySignature(Il2CppStructArray<byte> rgbHash, Il2CppStructArray<byte> rgbSignature)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_VerifySignature_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002D5D RID: 11613 RVA: 0x00101AFC File Offset: 0x000FFCFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312380, XrefRangeEnd = 1312458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FromXmlString(string xmlString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_FromXmlString_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x00101B60 File Offset: 0x000FFD60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312458, XrefRangeEnd = 1312535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToXmlString(bool includePrivateParameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref includePrivateParameters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_ToXmlString_Public_Virtual_String_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x00101BC8 File Offset: 0x000FFDC8
		[CallerCount(0)]
		public unsafe virtual DSAParameters ExportParameters(bool includePrivateParameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref includePrivateParameters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_ExportParameters_Public_Abstract_Virtual_New_DSAParameters_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new DSAParameters(intPtr);
			}
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x00101C30 File Offset: 0x000FFE30
		[CallerCount(0)]
		public unsafe virtual void ImportParameters(DSAParameters parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parameters));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_ImportParameters_Public_Abstract_Virtual_New_Void_DSAParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x00101C9C File Offset: 0x000FFE9C
		// Note: this type is marked as 'beforefieldinit'.
		static AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique()
		{
			Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "DSA");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>.NativeClassPtr);
			AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>.NativeClassPtr, 100669743);
			AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_Create_Public_Static_AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>.NativeClassPtr, 100669744);
			AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_VerifySignature_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>.NativeClassPtr, 100669745);
			AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_FromXmlString_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>.NativeClassPtr, 100669746);
			AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_ToXmlString_Public_Virtual_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>.NativeClassPtr, 100669747);
			AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_ExportParameters_Public_Abstract_Virtual_New_DSAParameters_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>.NativeClassPtr, 100669748);
			AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique.NativeMethodInfoPtr_ImportParameters_Public_Abstract_Virtual_New_Void_DSAParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique>.NativeClassPtr, 100669749);
		}

		// Token: 0x06002D62 RID: 11618 RVA: 0x00101D58 File Offset: 0x000FFF58
		public AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002816 RID: 10262
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002817 RID: 10263
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AsymmetricAlgorithmPublicAbstractVoCrObVeBorgByFrrgByUnique_0;

		// Token: 0x04002818 RID: 10264
		private static readonly IntPtr NativeMethodInfoPtr_VerifySignature_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002819 RID: 10265
		private static readonly IntPtr NativeMethodInfoPtr_FromXmlString_Public_Virtual_Void_String_0;

		// Token: 0x0400281A RID: 10266
		private static readonly IntPtr NativeMethodInfoPtr_ToXmlString_Public_Virtual_String_Boolean_0;

		// Token: 0x0400281B RID: 10267
		private static readonly IntPtr NativeMethodInfoPtr_ExportParameters_Public_Abstract_Virtual_New_DSAParameters_Boolean_0;

		// Token: 0x0400281C RID: 10268
		private static readonly IntPtr NativeMethodInfoPtr_ImportParameters_Public_Abstract_Virtual_New_Void_DSAParameters_0;
	}
}
