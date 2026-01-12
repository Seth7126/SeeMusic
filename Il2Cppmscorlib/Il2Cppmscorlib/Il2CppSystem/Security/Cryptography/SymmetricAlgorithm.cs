using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003D0 RID: 976
	public class SymmetricAlgorithm : Object
	{
		// Token: 0x06002F50 RID: 12112 RVA: 0x0010B0B0 File Offset: 0x001092B0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1314368, RefRangeEnd = 1314376, XrefRangeStart = 1314367, XrefRangeEnd = 1314368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SymmetricAlgorithm()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymmetricAlgorithm.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x0010B0FC File Offset: 0x001092FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1314376, XrefRangeEnd = 1314380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymmetricAlgorithm.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x0010B140 File Offset: 0x00109340
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1314383, RefRangeEnd = 1314388, XrefRangeStart = 1314380, XrefRangeEnd = 1314383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymmetricAlgorithm.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x0010B184 File Offset: 0x00109384
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1314392, RefRangeEnd = 1314395, XrefRangeStart = 1314388, XrefRangeEnd = 1314392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06002F54 RID: 12116 RVA: 0x0010B1E4 File Offset: 0x001093E4
		// (set) Token: 0x06002F55 RID: 12117 RVA: 0x0010B240 File Offset: 0x00109440
		public unsafe virtual int BlockSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_get_BlockSize_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1314395, XrefRangeEnd = 1314398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_set_BlockSize_Public_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06002F56 RID: 12118 RVA: 0x0010B2A0 File Offset: 0x001094A0
		public unsafe virtual int FeedbackSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_get_FeedbackSize_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06002F57 RID: 12119 RVA: 0x0010B2FC File Offset: 0x001094FC
		// (set) Token: 0x06002F58 RID: 12120 RVA: 0x0010B360 File Offset: 0x00109560
		public unsafe virtual Il2CppStructArray<byte> IV
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1314401, RefRangeEnd = 1314402, XrefRangeStart = 1314398, XrefRangeEnd = 1314401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_get_IV_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1314427, RefRangeEnd = 1314428, XrefRangeStart = 1314402, XrefRangeEnd = 1314427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_set_IV_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06002F59 RID: 12121 RVA: 0x0010B3C4 File Offset: 0x001095C4
		// (set) Token: 0x06002F5A RID: 12122 RVA: 0x0010B428 File Offset: 0x00109628
		public unsafe virtual Il2CppStructArray<byte> Key
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1314431, RefRangeEnd = 1314432, XrefRangeStart = 1314428, XrefRangeEnd = 1314431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_get_Key_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1314441, RefRangeEnd = 1314442, XrefRangeStart = 1314432, XrefRangeEnd = 1314441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_set_Key_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06002F5B RID: 12123 RVA: 0x0010B48C File Offset: 0x0010968C
		public unsafe virtual Il2CppReferenceArray<KeySizes> LegalKeySizes
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1314442, XrefRangeEnd = 1314445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_get_LegalKeySizes_Public_Virtual_New_get_Il2CppReferenceArray_1_KeySizes_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeySizes>>(intPtr3) : null;
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06002F5C RID: 12124 RVA: 0x0010B4F0 File Offset: 0x001096F0
		// (set) Token: 0x06002F5D RID: 12125 RVA: 0x0010B54C File Offset: 0x0010974C
		public unsafe virtual int KeySize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_get_KeySize_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1314455, RefRangeEnd = 1314457, XrefRangeStart = 1314445, XrefRangeEnd = 1314455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_set_KeySize_Public_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06002F5E RID: 12126 RVA: 0x0010B5AC File Offset: 0x001097AC
		// (set) Token: 0x06002F5F RID: 12127 RVA: 0x0010B608 File Offset: 0x00109808
		public unsafe virtual CipherMode Mode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_get_Mode_Public_Virtual_New_get_CipherMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1314457, RefRangeEnd = 1314458, XrefRangeStart = 1314457, XrefRangeEnd = 1314457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_set_Mode_Public_Virtual_New_set_Void_CipherMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06002F60 RID: 12128 RVA: 0x0010B668 File Offset: 0x00109868
		// (set) Token: 0x06002F61 RID: 12129 RVA: 0x0010B6C4 File Offset: 0x001098C4
		public unsafe virtual PaddingMode Padding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_get_Padding_Public_Virtual_New_get_PaddingMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1314458, RefRangeEnd = 1314459, XrefRangeStart = 1314458, XrefRangeEnd = 1314458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_set_Padding_Public_Virtual_New_set_Void_PaddingMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x0010B724 File Offset: 0x00109924
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1314461, RefRangeEnd = 1314467, XrefRangeStart = 1314459, XrefRangeEnd = 1314461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidKeySize(int bitLength)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bitLength;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymmetricAlgorithm.NativeMethodInfoPtr_ValidKeySize_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x0010B788 File Offset: 0x00109988
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1314476, RefRangeEnd = 1314477, XrefRangeStart = 1314467, XrefRangeEnd = 1314476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SymmetricAlgorithm Create(string algName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(algName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymmetricAlgorithm.NativeMethodInfoPtr_Create_Public_Static_SymmetricAlgorithm_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SymmetricAlgorithm>(intPtr3) : null;
			}
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x0010B7E8 File Offset: 0x001099E8
		[CallerCount(0)]
		public unsafe virtual ICryptoTransform CreateEncryptor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_CreateEncryptor_Public_Virtual_New_ICryptoTransform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICryptoTransform>(intPtr3) : null;
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x0010B84C File Offset: 0x00109A4C
		[CallerCount(0)]
		public unsafe virtual ICryptoTransform CreateEncryptor(Il2CppStructArray<byte> rgbKey, Il2CppStructArray<byte> rgbIV)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgbKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgbIV);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_CreateEncryptor_Public_Abstract_Virtual_New_ICryptoTransform_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICryptoTransform>(intPtr3) : null;
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x0010B8DC File Offset: 0x00109ADC
		[CallerCount(0)]
		public unsafe virtual ICryptoTransform CreateDecryptor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_CreateDecryptor_Public_Virtual_New_ICryptoTransform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICryptoTransform>(intPtr3) : null;
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x0010B940 File Offset: 0x00109B40
		[CallerCount(0)]
		public unsafe virtual ICryptoTransform CreateDecryptor(Il2CppStructArray<byte> rgbKey, Il2CppStructArray<byte> rgbIV)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgbKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgbIV);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_CreateDecryptor_Public_Abstract_Virtual_New_ICryptoTransform_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICryptoTransform>(intPtr3) : null;
		}

		// Token: 0x06002F68 RID: 12136 RVA: 0x0010B9D0 File Offset: 0x00109BD0
		[CallerCount(0)]
		public unsafe virtual void GenerateKey()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_GenerateKey_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x0010BA20 File Offset: 0x00109C20
		[CallerCount(0)]
		public unsafe virtual void GenerateIV()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SymmetricAlgorithm.NativeMethodInfoPtr_GenerateIV_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F6A RID: 12138 RVA: 0x0010BA70 File Offset: 0x00109C70
		// Note: this type is marked as 'beforefieldinit'.
		static SymmetricAlgorithm()
		{
			Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "SymmetricAlgorithm");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr);
			SymmetricAlgorithm.NativeFieldInfoPtr_BlockSizeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, "BlockSizeValue");
			SymmetricAlgorithm.NativeFieldInfoPtr_FeedbackSizeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, "FeedbackSizeValue");
			SymmetricAlgorithm.NativeFieldInfoPtr_IVValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, "IVValue");
			SymmetricAlgorithm.NativeFieldInfoPtr_KeyValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, "KeyValue");
			SymmetricAlgorithm.NativeFieldInfoPtr_LegalBlockSizesValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, "LegalBlockSizesValue");
			SymmetricAlgorithm.NativeFieldInfoPtr_LegalKeySizesValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, "LegalKeySizesValue");
			SymmetricAlgorithm.NativeFieldInfoPtr_KeySizeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, "KeySizeValue");
			SymmetricAlgorithm.NativeFieldInfoPtr_ModeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, "ModeValue");
			SymmetricAlgorithm.NativeFieldInfoPtr_PaddingValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, "PaddingValue");
			SymmetricAlgorithm.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669977);
			SymmetricAlgorithm.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669978);
			SymmetricAlgorithm.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669979);
			SymmetricAlgorithm.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669980);
			SymmetricAlgorithm.NativeMethodInfoPtr_get_BlockSize_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669981);
			SymmetricAlgorithm.NativeMethodInfoPtr_set_BlockSize_Public_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669982);
			SymmetricAlgorithm.NativeMethodInfoPtr_get_FeedbackSize_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669983);
			SymmetricAlgorithm.NativeMethodInfoPtr_get_IV_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669984);
			SymmetricAlgorithm.NativeMethodInfoPtr_set_IV_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669985);
			SymmetricAlgorithm.NativeMethodInfoPtr_get_Key_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669986);
			SymmetricAlgorithm.NativeMethodInfoPtr_set_Key_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669987);
			SymmetricAlgorithm.NativeMethodInfoPtr_get_LegalKeySizes_Public_Virtual_New_get_Il2CppReferenceArray_1_KeySizes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669988);
			SymmetricAlgorithm.NativeMethodInfoPtr_get_KeySize_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669989);
			SymmetricAlgorithm.NativeMethodInfoPtr_set_KeySize_Public_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669990);
			SymmetricAlgorithm.NativeMethodInfoPtr_get_Mode_Public_Virtual_New_get_CipherMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669991);
			SymmetricAlgorithm.NativeMethodInfoPtr_set_Mode_Public_Virtual_New_set_Void_CipherMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669992);
			SymmetricAlgorithm.NativeMethodInfoPtr_get_Padding_Public_Virtual_New_get_PaddingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669993);
			SymmetricAlgorithm.NativeMethodInfoPtr_set_Padding_Public_Virtual_New_set_Void_PaddingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669994);
			SymmetricAlgorithm.NativeMethodInfoPtr_ValidKeySize_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669995);
			SymmetricAlgorithm.NativeMethodInfoPtr_Create_Public_Static_SymmetricAlgorithm_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669996);
			SymmetricAlgorithm.NativeMethodInfoPtr_CreateEncryptor_Public_Virtual_New_ICryptoTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669997);
			SymmetricAlgorithm.NativeMethodInfoPtr_CreateEncryptor_Public_Abstract_Virtual_New_ICryptoTransform_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669998);
			SymmetricAlgorithm.NativeMethodInfoPtr_CreateDecryptor_Public_Virtual_New_ICryptoTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100669999);
			SymmetricAlgorithm.NativeMethodInfoPtr_CreateDecryptor_Public_Abstract_Virtual_New_ICryptoTransform_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100670000);
			SymmetricAlgorithm.NativeMethodInfoPtr_GenerateKey_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100670001);
			SymmetricAlgorithm.NativeMethodInfoPtr_GenerateIV_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymmetricAlgorithm>.NativeClassPtr, 100670002);
		}

		// Token: 0x06002F6B RID: 12139 RVA: 0x0000215C File Offset: 0x0000035C
		public SymmetricAlgorithm(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06002F6C RID: 12140 RVA: 0x0010BD5C File Offset: 0x00109F5C
		// (set) Token: 0x06002F6D RID: 12141 RVA: 0x0010BD84 File Offset: 0x00109F84
		public unsafe int BlockSizeValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_BlockSizeValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_BlockSizeValue)) = value;
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06002F6E RID: 12142 RVA: 0x0010BDA8 File Offset: 0x00109FA8
		// (set) Token: 0x06002F6F RID: 12143 RVA: 0x0010BDD0 File Offset: 0x00109FD0
		public unsafe int FeedbackSizeValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_FeedbackSizeValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_FeedbackSizeValue)) = value;
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06002F70 RID: 12144 RVA: 0x0010BDF4 File Offset: 0x00109FF4
		// (set) Token: 0x06002F71 RID: 12145 RVA: 0x0010BE28 File Offset: 0x0010A028
		public unsafe Il2CppStructArray<byte> IVValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_IVValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_IVValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06002F72 RID: 12146 RVA: 0x0010BE50 File Offset: 0x0010A050
		// (set) Token: 0x06002F73 RID: 12147 RVA: 0x0010BE84 File Offset: 0x0010A084
		public unsafe Il2CppStructArray<byte> KeyValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_KeyValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_KeyValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06002F74 RID: 12148 RVA: 0x0010BEAC File Offset: 0x0010A0AC
		// (set) Token: 0x06002F75 RID: 12149 RVA: 0x0010BEE0 File Offset: 0x0010A0E0
		public unsafe Il2CppReferenceArray<KeySizes> LegalBlockSizesValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_LegalBlockSizesValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeySizes>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_LegalBlockSizesValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06002F76 RID: 12150 RVA: 0x0010BF08 File Offset: 0x0010A108
		// (set) Token: 0x06002F77 RID: 12151 RVA: 0x0010BF3C File Offset: 0x0010A13C
		public unsafe Il2CppReferenceArray<KeySizes> LegalKeySizesValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_LegalKeySizesValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<KeySizes>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_LegalKeySizesValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06002F78 RID: 12152 RVA: 0x0010BF64 File Offset: 0x0010A164
		// (set) Token: 0x06002F79 RID: 12153 RVA: 0x0010BF8C File Offset: 0x0010A18C
		public unsafe int KeySizeValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_KeySizeValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_KeySizeValue)) = value;
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06002F7A RID: 12154 RVA: 0x0010BFB0 File Offset: 0x0010A1B0
		// (set) Token: 0x06002F7B RID: 12155 RVA: 0x0010BFD8 File Offset: 0x0010A1D8
		public unsafe CipherMode ModeValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_ModeValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_ModeValue)) = value;
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06002F7C RID: 12156 RVA: 0x0010BFFC File Offset: 0x0010A1FC
		// (set) Token: 0x06002F7D RID: 12157 RVA: 0x0010C024 File Offset: 0x0010A224
		public unsafe PaddingMode PaddingValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_PaddingValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SymmetricAlgorithm.NativeFieldInfoPtr_PaddingValue)) = value;
			}
		}

		// Token: 0x0400295C RID: 10588
		private static readonly IntPtr NativeFieldInfoPtr_BlockSizeValue;

		// Token: 0x0400295D RID: 10589
		private static readonly IntPtr NativeFieldInfoPtr_FeedbackSizeValue;

		// Token: 0x0400295E RID: 10590
		private static readonly IntPtr NativeFieldInfoPtr_IVValue;

		// Token: 0x0400295F RID: 10591
		private static readonly IntPtr NativeFieldInfoPtr_KeyValue;

		// Token: 0x04002960 RID: 10592
		private static readonly IntPtr NativeFieldInfoPtr_LegalBlockSizesValue;

		// Token: 0x04002961 RID: 10593
		private static readonly IntPtr NativeFieldInfoPtr_LegalKeySizesValue;

		// Token: 0x04002962 RID: 10594
		private static readonly IntPtr NativeFieldInfoPtr_KeySizeValue;

		// Token: 0x04002963 RID: 10595
		private static readonly IntPtr NativeFieldInfoPtr_ModeValue;

		// Token: 0x04002964 RID: 10596
		private static readonly IntPtr NativeFieldInfoPtr_PaddingValue;

		// Token: 0x04002965 RID: 10597
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002966 RID: 10598
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04002967 RID: 10599
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04002968 RID: 10600
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04002969 RID: 10601
		private static readonly IntPtr NativeMethodInfoPtr_get_BlockSize_Public_Virtual_New_get_Int32_0;

		// Token: 0x0400296A RID: 10602
		private static readonly IntPtr NativeMethodInfoPtr_set_BlockSize_Public_Virtual_New_set_Void_Int32_0;

		// Token: 0x0400296B RID: 10603
		private static readonly IntPtr NativeMethodInfoPtr_get_FeedbackSize_Public_Virtual_New_get_Int32_0;

		// Token: 0x0400296C RID: 10604
		private static readonly IntPtr NativeMethodInfoPtr_get_IV_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400296D RID: 10605
		private static readonly IntPtr NativeMethodInfoPtr_set_IV_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400296E RID: 10606
		private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_Virtual_New_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400296F RID: 10607
		private static readonly IntPtr NativeMethodInfoPtr_set_Key_Public_Virtual_New_set_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002970 RID: 10608
		private static readonly IntPtr NativeMethodInfoPtr_get_LegalKeySizes_Public_Virtual_New_get_Il2CppReferenceArray_1_KeySizes_0;

		// Token: 0x04002971 RID: 10609
		private static readonly IntPtr NativeMethodInfoPtr_get_KeySize_Public_Virtual_New_get_Int32_0;

		// Token: 0x04002972 RID: 10610
		private static readonly IntPtr NativeMethodInfoPtr_set_KeySize_Public_Virtual_New_set_Void_Int32_0;

		// Token: 0x04002973 RID: 10611
		private static readonly IntPtr NativeMethodInfoPtr_get_Mode_Public_Virtual_New_get_CipherMode_0;

		// Token: 0x04002974 RID: 10612
		private static readonly IntPtr NativeMethodInfoPtr_set_Mode_Public_Virtual_New_set_Void_CipherMode_0;

		// Token: 0x04002975 RID: 10613
		private static readonly IntPtr NativeMethodInfoPtr_get_Padding_Public_Virtual_New_get_PaddingMode_0;

		// Token: 0x04002976 RID: 10614
		private static readonly IntPtr NativeMethodInfoPtr_set_Padding_Public_Virtual_New_set_Void_PaddingMode_0;

		// Token: 0x04002977 RID: 10615
		private static readonly IntPtr NativeMethodInfoPtr_ValidKeySize_Public_Boolean_Int32_0;

		// Token: 0x04002978 RID: 10616
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SymmetricAlgorithm_String_0;

		// Token: 0x04002979 RID: 10617
		private static readonly IntPtr NativeMethodInfoPtr_CreateEncryptor_Public_Virtual_New_ICryptoTransform_0;

		// Token: 0x0400297A RID: 10618
		private static readonly IntPtr NativeMethodInfoPtr_CreateEncryptor_Public_Abstract_Virtual_New_ICryptoTransform_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400297B RID: 10619
		private static readonly IntPtr NativeMethodInfoPtr_CreateDecryptor_Public_Virtual_New_ICryptoTransform_0;

		// Token: 0x0400297C RID: 10620
		private static readonly IntPtr NativeMethodInfoPtr_CreateDecryptor_Public_Abstract_Virtual_New_ICryptoTransform_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400297D RID: 10621
		private static readonly IntPtr NativeMethodInfoPtr_GenerateKey_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400297E RID: 10622
		private static readonly IntPtr NativeMethodInfoPtr_GenerateIV_Public_Abstract_Virtual_New_Void_0;
	}
}
