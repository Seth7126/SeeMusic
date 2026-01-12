using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.Cryptography;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003D5 RID: 981
	public class DESTransform : SymmetricTransform
	{
		// Token: 0x06002FB2 RID: 12210 RVA: 0x0010D228 File Offset: 0x0010B428
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1315165, RefRangeEnd = 1315173, XrefRangeStart = 1315109, XrefRangeEnd = 1315165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DESTransform(SymmetricAlgorithm symmAlgo, bool encryption, Il2CppStructArray<byte> key, Il2CppStructArray<byte> iv)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DESTransform>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(symmAlgo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref encryption;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(iv);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DESTransform.NativeMethodInfoPtr__ctor_Internal_Void_SymmetricAlgorithm_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x0010D2D0 File Offset: 0x0010B4D0
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 1315177, RefRangeEnd = 1315208, XrefRangeStart = 1315173, XrefRangeEnd = 1315177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint CipherFunct(uint r, int n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref r;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DESTransform.NativeMethodInfoPtr_CipherFunct_Private_UInt32_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x0010D348 File Offset: 0x0010B548
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1315222, RefRangeEnd = 1315226, XrefRangeStart = 1315208, XrefRangeEnd = 1315222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Permutation(Il2CppStructArray<byte> input, Il2CppStructArray<byte> output, Il2CppStructArray<uint> permTab, bool preSwap)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(output);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(permTab);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preSwap;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DESTransform.NativeMethodInfoPtr_Permutation_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x0010D3D8 File Offset: 0x0010B5D8
		[CallerCount(0)]
		public unsafe static void BSwap(Il2CppStructArray<byte> byteBuff)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(byteBuff);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DESTransform.NativeMethodInfoPtr_BSwap_Private_Static_Void_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x0010D424 File Offset: 0x0010B624
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1315252, RefRangeEnd = 1315253, XrefRangeStart = 1315226, XrefRangeEnd = 1315252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetKey(Il2CppStructArray<byte> key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DESTransform.NativeMethodInfoPtr_SetKey_Internal_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x0010D480 File Offset: 0x0010B680
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1315294, RefRangeEnd = 1315300, XrefRangeStart = 1315253, XrefRangeEnd = 1315294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessBlock(Il2CppStructArray<byte> input, Il2CppStructArray<byte> output)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(output);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DESTransform.NativeMethodInfoPtr_ProcessBlock_Public_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x0010D4F4 File Offset: 0x0010B6F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315300, XrefRangeEnd = 1315308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0(Il2CppStructArray<byte> input, Il2CppStructArray<byte> output)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(output);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DESTransform.NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x0010D570 File Offset: 0x0010B770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1315308, XrefRangeEnd = 1315320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetStrongKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DESTransform.NativeMethodInfoPtr_GetStrongKey_Internal_Static_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x0010D5B8 File Offset: 0x0010B7B8
		// Note: this type is marked as 'beforefieldinit'.
		static DESTransform()
		{
			Il2CppClassPointerStore<DESTransform>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "DESTransform");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DESTransform>.NativeClassPtr);
			DESTransform.NativeFieldInfoPtr_KEY_BIT_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "KEY_BIT_SIZE");
			DESTransform.NativeFieldInfoPtr_KEY_BYTE_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "KEY_BYTE_SIZE");
			DESTransform.NativeFieldInfoPtr_BLOCK_BIT_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "BLOCK_BIT_SIZE");
			DESTransform.NativeFieldInfoPtr_BLOCK_BYTE_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "BLOCK_BYTE_SIZE");
			DESTransform.NativeFieldInfoPtr_keySchedule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "keySchedule");
			DESTransform.NativeFieldInfoPtr_byteBuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "byteBuff");
			DESTransform.NativeFieldInfoPtr_dwordBuff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "dwordBuff");
			DESTransform.NativeFieldInfoPtr_spBoxes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "spBoxes");
			DESTransform.NativeFieldInfoPtr_PC1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "PC1");
			DESTransform.NativeFieldInfoPtr_leftRotTotal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "leftRotTotal");
			DESTransform.NativeFieldInfoPtr_PC2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "PC2");
			DESTransform.NativeFieldInfoPtr_ipTab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "ipTab");
			DESTransform.NativeFieldInfoPtr_fpTab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, "fpTab");
			DESTransform.NativeMethodInfoPtr__ctor_Internal_Void_SymmetricAlgorithm_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, 100670038);
			DESTransform.NativeMethodInfoPtr_CipherFunct_Private_UInt32_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, 100670039);
			DESTransform.NativeMethodInfoPtr_Permutation_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, 100670040);
			DESTransform.NativeMethodInfoPtr_BSwap_Private_Static_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, 100670041);
			DESTransform.NativeMethodInfoPtr_SetKey_Internal_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, 100670042);
			DESTransform.NativeMethodInfoPtr_ProcessBlock_Public_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, 100670043);
			DESTransform.NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, 100670044);
			DESTransform.NativeMethodInfoPtr_GetStrongKey_Internal_Static_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DESTransform>.NativeClassPtr, 100670045);
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x0010D78C File Offset: 0x0010B98C
		public DESTransform(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06002FBC RID: 12220 RVA: 0x0010D798 File Offset: 0x0010B998
		// (set) Token: 0x06002FBD RID: 12221 RVA: 0x0010D7B6 File Offset: 0x0010B9B6
		public unsafe static int KEY_BIT_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DESTransform.NativeFieldInfoPtr_KEY_BIT_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DESTransform.NativeFieldInfoPtr_KEY_BIT_SIZE, (void*)(&value));
			}
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06002FBE RID: 12222 RVA: 0x0010D7C8 File Offset: 0x0010B9C8
		// (set) Token: 0x06002FBF RID: 12223 RVA: 0x0010D7E6 File Offset: 0x0010B9E6
		public unsafe static int KEY_BYTE_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DESTransform.NativeFieldInfoPtr_KEY_BYTE_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DESTransform.NativeFieldInfoPtr_KEY_BYTE_SIZE, (void*)(&value));
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06002FC0 RID: 12224 RVA: 0x0010D7F8 File Offset: 0x0010B9F8
		// (set) Token: 0x06002FC1 RID: 12225 RVA: 0x0010D816 File Offset: 0x0010BA16
		public unsafe static int BLOCK_BIT_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DESTransform.NativeFieldInfoPtr_BLOCK_BIT_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DESTransform.NativeFieldInfoPtr_BLOCK_BIT_SIZE, (void*)(&value));
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06002FC2 RID: 12226 RVA: 0x0010D828 File Offset: 0x0010BA28
		// (set) Token: 0x06002FC3 RID: 12227 RVA: 0x0010D846 File Offset: 0x0010BA46
		public unsafe static int BLOCK_BYTE_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DESTransform.NativeFieldInfoPtr_BLOCK_BYTE_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DESTransform.NativeFieldInfoPtr_BLOCK_BYTE_SIZE, (void*)(&value));
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06002FC4 RID: 12228 RVA: 0x0010D858 File Offset: 0x0010BA58
		// (set) Token: 0x06002FC5 RID: 12229 RVA: 0x0010D88C File Offset: 0x0010BA8C
		public unsafe Il2CppStructArray<byte> keySchedule
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DESTransform.NativeFieldInfoPtr_keySchedule);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DESTransform.NativeFieldInfoPtr_keySchedule), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06002FC6 RID: 12230 RVA: 0x0010D8B4 File Offset: 0x0010BAB4
		// (set) Token: 0x06002FC7 RID: 12231 RVA: 0x0010D8E8 File Offset: 0x0010BAE8
		public unsafe Il2CppStructArray<byte> byteBuff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DESTransform.NativeFieldInfoPtr_byteBuff);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DESTransform.NativeFieldInfoPtr_byteBuff), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06002FC8 RID: 12232 RVA: 0x0010D910 File Offset: 0x0010BB10
		// (set) Token: 0x06002FC9 RID: 12233 RVA: 0x0010D944 File Offset: 0x0010BB44
		public unsafe Il2CppStructArray<uint> dwordBuff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DESTransform.NativeFieldInfoPtr_dwordBuff);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DESTransform.NativeFieldInfoPtr_dwordBuff), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06002FCA RID: 12234 RVA: 0x0010D96C File Offset: 0x0010BB6C
		// (set) Token: 0x06002FCB RID: 12235 RVA: 0x0010D997 File Offset: 0x0010BB97
		public unsafe static Il2CppStructArray<uint> spBoxes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DESTransform.NativeFieldInfoPtr_spBoxes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DESTransform.NativeFieldInfoPtr_spBoxes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06002FCC RID: 12236 RVA: 0x0010D9AC File Offset: 0x0010BBAC
		// (set) Token: 0x06002FCD RID: 12237 RVA: 0x0010D9D7 File Offset: 0x0010BBD7
		public unsafe static Il2CppStructArray<byte> PC1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DESTransform.NativeFieldInfoPtr_PC1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DESTransform.NativeFieldInfoPtr_PC1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06002FCE RID: 12238 RVA: 0x0010D9EC File Offset: 0x0010BBEC
		// (set) Token: 0x06002FCF RID: 12239 RVA: 0x0010DA17 File Offset: 0x0010BC17
		public unsafe static Il2CppStructArray<byte> leftRotTotal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DESTransform.NativeFieldInfoPtr_leftRotTotal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DESTransform.NativeFieldInfoPtr_leftRotTotal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06002FD0 RID: 12240 RVA: 0x0010DA2C File Offset: 0x0010BC2C
		// (set) Token: 0x06002FD1 RID: 12241 RVA: 0x0010DA57 File Offset: 0x0010BC57
		public unsafe static Il2CppStructArray<byte> PC2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DESTransform.NativeFieldInfoPtr_PC2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DESTransform.NativeFieldInfoPtr_PC2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06002FD2 RID: 12242 RVA: 0x0010DA6C File Offset: 0x0010BC6C
		// (set) Token: 0x06002FD3 RID: 12243 RVA: 0x0010DA97 File Offset: 0x0010BC97
		public unsafe static Il2CppStructArray<uint> ipTab
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DESTransform.NativeFieldInfoPtr_ipTab, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DESTransform.NativeFieldInfoPtr_ipTab, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06002FD4 RID: 12244 RVA: 0x0010DAAC File Offset: 0x0010BCAC
		// (set) Token: 0x06002FD5 RID: 12245 RVA: 0x0010DAD7 File Offset: 0x0010BCD7
		public unsafe static Il2CppStructArray<uint> fpTab
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DESTransform.NativeFieldInfoPtr_fpTab, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DESTransform.NativeFieldInfoPtr_fpTab, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040029A5 RID: 10661
		private static readonly IntPtr NativeFieldInfoPtr_KEY_BIT_SIZE;

		// Token: 0x040029A6 RID: 10662
		private static readonly IntPtr NativeFieldInfoPtr_KEY_BYTE_SIZE;

		// Token: 0x040029A7 RID: 10663
		private static readonly IntPtr NativeFieldInfoPtr_BLOCK_BIT_SIZE;

		// Token: 0x040029A8 RID: 10664
		private static readonly IntPtr NativeFieldInfoPtr_BLOCK_BYTE_SIZE;

		// Token: 0x040029A9 RID: 10665
		private static readonly IntPtr NativeFieldInfoPtr_keySchedule;

		// Token: 0x040029AA RID: 10666
		private static readonly IntPtr NativeFieldInfoPtr_byteBuff;

		// Token: 0x040029AB RID: 10667
		private static readonly IntPtr NativeFieldInfoPtr_dwordBuff;

		// Token: 0x040029AC RID: 10668
		private static readonly IntPtr NativeFieldInfoPtr_spBoxes;

		// Token: 0x040029AD RID: 10669
		private static readonly IntPtr NativeFieldInfoPtr_PC1;

		// Token: 0x040029AE RID: 10670
		private static readonly IntPtr NativeFieldInfoPtr_leftRotTotal;

		// Token: 0x040029AF RID: 10671
		private static readonly IntPtr NativeFieldInfoPtr_PC2;

		// Token: 0x040029B0 RID: 10672
		private static readonly IntPtr NativeFieldInfoPtr_ipTab;

		// Token: 0x040029B1 RID: 10673
		private static readonly IntPtr NativeFieldInfoPtr_fpTab;

		// Token: 0x040029B2 RID: 10674
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SymmetricAlgorithm_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040029B3 RID: 10675
		private static readonly IntPtr NativeMethodInfoPtr_CipherFunct_Private_UInt32_UInt32_Int32_0;

		// Token: 0x040029B4 RID: 10676
		private static readonly IntPtr NativeMethodInfoPtr_Permutation_Internal_Static_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_Boolean_0;

		// Token: 0x040029B5 RID: 10677
		private static readonly IntPtr NativeMethodInfoPtr_BSwap_Private_Static_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040029B6 RID: 10678
		private static readonly IntPtr NativeMethodInfoPtr_SetKey_Internal_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040029B7 RID: 10679
		private static readonly IntPtr NativeMethodInfoPtr_ProcessBlock_Public_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040029B8 RID: 10680
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040029B9 RID: 10681
		private static readonly IntPtr NativeMethodInfoPtr_GetStrongKey_Internal_Static_Il2CppStructArray_1_Byte_0;
	}
}
