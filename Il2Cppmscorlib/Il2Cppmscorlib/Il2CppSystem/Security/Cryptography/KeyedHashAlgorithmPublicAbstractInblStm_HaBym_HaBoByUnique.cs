using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003A9 RID: 937
	[ObfuscatedName("System.Security.Cryptography.HMAC")]
	public class KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique : KeyedHashAlgorithm
	{
		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06002D73 RID: 11635 RVA: 0x001021DC File Offset: 0x001003DC
		// (set) Token: 0x06002D74 RID: 11636 RVA: 0x0010222C File Offset: 0x0010042C
		public unsafe int BlockSizeValue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_get_BlockSizeValue_Protected_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_set_BlockSizeValue_Protected_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002D75 RID: 11637 RVA: 0x00102280 File Offset: 0x00100480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312614, XrefRangeEnd = 1312622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateIOPadBuffers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_UpdateIOPadBuffers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x001022C4 File Offset: 0x001004C4
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1312642, RefRangeEnd = 1312657, XrefRangeStart = 1312622, XrefRangeEnd = 1312642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeKey(Il2CppStructArray<byte> key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_InitializeKey_Internal_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06002D77 RID: 11639 RVA: 0x00102320 File Offset: 0x00100520
		// (set) Token: 0x06002D78 RID: 11640 RVA: 0x00102384 File Offset: 0x00100584
		public unsafe override Il2CppStructArray<byte> Key
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312657, XrefRangeEnd = 1312660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_get_Key_Public_Virtual_get_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312660, XrefRangeEnd = 1312669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_set_Key_Public_Virtual_set_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002D79 RID: 11641 RVA: 0x001023E8 File Offset: 0x001005E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1312688, RefRangeEnd = 1312689, XrefRangeStart = 1312669, XrefRangeEnd = 1312688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_Create_Public_Static_KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>(intPtr3) : null;
		}

		// Token: 0x06002D7A RID: 11642 RVA: 0x00102430 File Offset: 0x00100630
		[CallerCount(0)]
		public unsafe override void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x00102480 File Offset: 0x00100680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312689, XrefRangeEnd = 1312691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void HashCore(Il2CppStructArray<byte> rgb, int ib, int cb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ib;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cb;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_HashCore_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x0010250C File Offset: 0x0010070C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312691, XrefRangeEnd = 1312701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> HashFinal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_HashFinal_Protected_Virtual_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x00102570 File Offset: 0x00100770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312701, XrefRangeEnd = 1312710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D7E RID: 11646 RVA: 0x001025D0 File Offset: 0x001007D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312710, XrefRangeEnd = 1312711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x0010261C File Offset: 0x0010081C
		// Note: this type is marked as 'beforefieldinit'.
		static KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique()
		{
			Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "HMAC");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_blockSizeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, "blockSizeValue");
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hashName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, "m_hashName");
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hash1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, "m_hash1");
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hash2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, "m_hash2");
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_inner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, "m_inner");
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_outer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, "m_outer");
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hashing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, "m_hashing");
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_get_BlockSizeValue_Protected_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669756);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_set_BlockSizeValue_Protected_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669757);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_UpdateIOPadBuffers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669758);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_InitializeKey_Internal_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669759);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_get_Key_Public_Virtual_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669760);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_set_Key_Public_Virtual_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669761);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_Create_Public_Static_KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669762);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669763);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_HashCore_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669764);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_HashFinal_Protected_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669765);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669766);
			KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique>.NativeClassPtr, 100669767);
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x001027C8 File Offset: 0x001009C8
		public KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06002D81 RID: 11649 RVA: 0x001027D4 File Offset: 0x001009D4
		// (set) Token: 0x06002D82 RID: 11650 RVA: 0x001027FC File Offset: 0x001009FC
		public unsafe int blockSizeValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_blockSizeValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_blockSizeValue)) = value;
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06002D83 RID: 11651 RVA: 0x00102820 File Offset: 0x00100A20
		// (set) Token: 0x06002D84 RID: 11652 RVA: 0x00102849 File Offset: 0x00100A49
		public unsafe string m_hashName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hashName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hashName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06002D85 RID: 11653 RVA: 0x00102870 File Offset: 0x00100A70
		// (set) Token: 0x06002D86 RID: 11654 RVA: 0x001028A4 File Offset: 0x00100AA4
		public unsafe HashAlgorithm m_hash1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hash1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashAlgorithm>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hash1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06002D87 RID: 11655 RVA: 0x001028CC File Offset: 0x00100ACC
		// (set) Token: 0x06002D88 RID: 11656 RVA: 0x00102900 File Offset: 0x00100B00
		public unsafe HashAlgorithm m_hash2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hash2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashAlgorithm>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hash2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06002D89 RID: 11657 RVA: 0x00102928 File Offset: 0x00100B28
		// (set) Token: 0x06002D8A RID: 11658 RVA: 0x0010295C File Offset: 0x00100B5C
		public unsafe Il2CppStructArray<byte> m_inner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_inner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_inner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06002D8B RID: 11659 RVA: 0x00102984 File Offset: 0x00100B84
		// (set) Token: 0x06002D8C RID: 11660 RVA: 0x001029B8 File Offset: 0x00100BB8
		public unsafe Il2CppStructArray<byte> m_outer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_outer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_outer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06002D8D RID: 11661 RVA: 0x001029E0 File Offset: 0x00100BE0
		// (set) Token: 0x06002D8E RID: 11662 RVA: 0x00102A08 File Offset: 0x00100C08
		public unsafe bool m_hashing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hashing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique.NativeFieldInfoPtr_m_hashing)) = value;
			}
		}

		// Token: 0x04002826 RID: 10278
		private static readonly IntPtr NativeFieldInfoPtr_blockSizeValue;

		// Token: 0x04002827 RID: 10279
		private static readonly IntPtr NativeFieldInfoPtr_m_hashName;

		// Token: 0x04002828 RID: 10280
		private static readonly IntPtr NativeFieldInfoPtr_m_hash1;

		// Token: 0x04002829 RID: 10281
		private static readonly IntPtr NativeFieldInfoPtr_m_hash2;

		// Token: 0x0400282A RID: 10282
		private static readonly IntPtr NativeFieldInfoPtr_m_inner;

		// Token: 0x0400282B RID: 10283
		private static readonly IntPtr NativeFieldInfoPtr_m_outer;

		// Token: 0x0400282C RID: 10284
		private static readonly IntPtr NativeFieldInfoPtr_m_hashing;

		// Token: 0x0400282D RID: 10285
		private static readonly IntPtr NativeMethodInfoPtr_get_BlockSizeValue_Protected_get_Int32_0;

		// Token: 0x0400282E RID: 10286
		private static readonly IntPtr NativeMethodInfoPtr_set_BlockSizeValue_Protected_set_Void_Int32_0;

		// Token: 0x0400282F RID: 10287
		private static readonly IntPtr NativeMethodInfoPtr_UpdateIOPadBuffers_Private_Void_0;

		// Token: 0x04002830 RID: 10288
		private static readonly IntPtr NativeMethodInfoPtr_InitializeKey_Internal_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002831 RID: 10289
		private static readonly IntPtr NativeMethodInfoPtr_get_Key_Public_Virtual_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002832 RID: 10290
		private static readonly IntPtr NativeMethodInfoPtr_set_Key_Public_Virtual_set_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002833 RID: 10291
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_KeyedHashAlgorithmPublicAbstractInblStm_HaBym_HaBoByUnique_0;

		// Token: 0x04002834 RID: 10292
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_Void_0;

		// Token: 0x04002835 RID: 10293
		private static readonly IntPtr NativeMethodInfoPtr_HashCore_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04002836 RID: 10294
		private static readonly IntPtr NativeMethodInfoPtr_HashFinal_Protected_Virtual_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002837 RID: 10295
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04002838 RID: 10296
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
