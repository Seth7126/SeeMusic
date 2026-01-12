using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003A3 RID: 931
	[ObfuscatedName("System.Security.Cryptography.DES")]
	public class SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique : SymmetricAlgorithm
	{
		// Token: 0x06002D32 RID: 11570 RVA: 0x00100F70 File Offset: 0x000FF170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312237, XrefRangeEnd = 1312245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06002D33 RID: 11571 RVA: 0x00100FBC File Offset: 0x000FF1BC
		// (set) Token: 0x06002D34 RID: 11572 RVA: 0x00101020 File Offset: 0x000FF220
		public unsafe override Il2CppStructArray<byte> Key
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312245, XrefRangeEnd = 1312255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_get_Key_Public_Virtual_get_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312255, XrefRangeEnd = 1312271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_set_Key_Public_Virtual_set_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x00101084 File Offset: 0x000FF284
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1312286, RefRangeEnd = 1312291, XrefRangeStart = 1312271, XrefRangeEnd = 1312286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_Create_Public_Static_SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>(intPtr3) : null;
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x001010CC File Offset: 0x000FF2CC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1312298, RefRangeEnd = 1312306, XrefRangeStart = 1312291, XrefRangeEnd = 1312298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsWeakKey(Il2CppStructArray<byte> rgbKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgbKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_IsWeakKey_Public_Static_Boolean_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x00101124 File Offset: 0x000FF324
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1312313, RefRangeEnd = 1312321, XrefRangeStart = 1312306, XrefRangeEnd = 1312313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSemiWeakKey(Il2CppStructArray<byte> rgbKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgbKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_IsSemiWeakKey_Public_Static_Boolean_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x0010117C File Offset: 0x000FF37C
		[CallerCount(0)]
		public unsafe static bool IsLegalKeySize(Il2CppStructArray<byte> rgbKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgbKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_IsLegalKeySize_Private_Static_Boolean_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x001011D4 File Offset: 0x000FF3D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1312321, RefRangeEnd = 1312323, XrefRangeStart = 1312321, XrefRangeEnd = 1312321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong QuadWordFromBigEndian(Il2CppStructArray<byte> block)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(block);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_QuadWordFromBigEndian_Private_Static_UInt64_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x0010122C File Offset: 0x000FF42C
		// Note: this type is marked as 'beforefieldinit'.
		static SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique()
		{
			Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "DES");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr);
			SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeFieldInfoPtr_s_legalBlockSizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr, "s_legalBlockSizes");
			SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeFieldInfoPtr_s_legalKeySizes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr, "s_legalKeySizes");
			SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr, 100669729);
			SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_get_Key_Public_Virtual_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr, 100669730);
			SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_set_Key_Public_Virtual_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr, 100669731);
			SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_Create_Public_Static_SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr, 100669732);
			SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_IsWeakKey_Public_Static_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr, 100669733);
			SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_IsSemiWeakKey_Public_Static_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr, 100669734);
			SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_IsLegalKeySize_Private_Static_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr, 100669735);
			SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeMethodInfoPtr_QuadWordFromBigEndian_Private_Static_UInt64_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique>.NativeClassPtr, 100669736);
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x000FF9F0 File Offset: 0x000FDBF0
		public SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06002D3C RID: 11580 RVA: 0x00101324 File Offset: 0x000FF524
		// (set) Token: 0x06002D3D RID: 11581 RVA: 0x0010134F File Offset: 0x000FF54F
		public unsafe static Il2CppReferenceArray<KeySizes> s_legalBlockSizes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeFieldInfoPtr_s_legalBlockSizes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeySizes>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeFieldInfoPtr_s_legalBlockSizes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06002D3E RID: 11582 RVA: 0x00101364 File Offset: 0x000FF564
		// (set) Token: 0x06002D3F RID: 11583 RVA: 0x0010138F File Offset: 0x000FF58F
		public unsafe static Il2CppReferenceArray<KeySizes> s_legalKeySizes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeFieldInfoPtr_s_legalKeySizes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeySizes>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique.NativeFieldInfoPtr_s_legalKeySizes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040027FF RID: 10239
		private static readonly IntPtr NativeFieldInfoPtr_s_legalBlockSizes;

		// Token: 0x04002800 RID: 10240
		private static readonly IntPtr NativeFieldInfoPtr_s_legalKeySizes;

		// Token: 0x04002801 RID: 10241
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002802 RID: 10242
		private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_Virtual_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002803 RID: 10243
		private static readonly IntPtr NativeMethodInfoPtr_set_Key_Public_Virtual_set_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002804 RID: 10244
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SymmetricAlgorithmPublicAbstractKes_ByKes_KeUnique_0;

		// Token: 0x04002805 RID: 10245
		private static readonly IntPtr NativeMethodInfoPtr_IsWeakKey_Public_Static_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002806 RID: 10246
		private static readonly IntPtr NativeMethodInfoPtr_IsSemiWeakKey_Public_Static_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002807 RID: 10247
		private static readonly IntPtr NativeMethodInfoPtr_IsLegalKeySize_Private_Static_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002808 RID: 10248
		private static readonly IntPtr NativeMethodInfoPtr_QuadWordFromBigEndian_Private_Static_UInt64_Il2CppStructArray_1_Byte_0;
	}
}
