using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003B2 RID: 946
	public class MACTripleDES : KeyedHashAlgorithm
	{
		// Token: 0x06002DBD RID: 11709 RVA: 0x001037E4 File Offset: 0x001019E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312940, XrefRangeEnd = 1312955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MACTripleDES()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MACTripleDES.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x00103830 File Offset: 0x00101A30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312955, XrefRangeEnd = 1312956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MACTripleDES.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x00103880 File Offset: 0x00101A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312956, XrefRangeEnd = 1312968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void HashCore(Il2CppStructArray<byte> rgbData, int ibStart, int cbSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgbData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ibStart;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cbSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MACTripleDES.NativeMethodInfoPtr_HashCore_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x0010390C File Offset: 0x00101B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312968, XrefRangeEnd = 1312984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> HashFinal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MACTripleDES.NativeMethodInfoPtr_HashFinal_Protected_Virtual_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x00103970 File Offset: 0x00101B70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312984, XrefRangeEnd = 1312990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MACTripleDES.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002DC2 RID: 11714 RVA: 0x001039D0 File Offset: 0x00101BD0
		// Note: this type is marked as 'beforefieldinit'.
		static MACTripleDES()
		{
			Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "MACTripleDES");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr);
			MACTripleDES.NativeFieldInfoPtr_m_encryptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr, "m_encryptor");
			MACTripleDES.NativeFieldInfoPtr__cs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr, "_cs");
			MACTripleDES.NativeFieldInfoPtr__ts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr, "_ts");
			MACTripleDES.NativeFieldInfoPtr_m_bytesPerBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr, "m_bytesPerBlock");
			MACTripleDES.NativeFieldInfoPtr_des = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr, "des");
			MACTripleDES.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr, 100669792);
			MACTripleDES.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr, 100669793);
			MACTripleDES.NativeMethodInfoPtr_HashCore_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr, 100669794);
			MACTripleDES.NativeMethodInfoPtr_HashFinal_Protected_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr, 100669795);
			MACTripleDES.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MACTripleDES>.NativeClassPtr, 100669796);
		}

		// Token: 0x06002DC3 RID: 11715 RVA: 0x001027C8 File Offset: 0x001009C8
		public MACTripleDES(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06002DC4 RID: 11716 RVA: 0x00103AC8 File Offset: 0x00101CC8
		// (set) Token: 0x06002DC5 RID: 11717 RVA: 0x00103AFC File Offset: 0x00101CFC
		public unsafe ICryptoTransform m_encryptor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MACTripleDES.NativeFieldInfoPtr_m_encryptor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICryptoTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MACTripleDES.NativeFieldInfoPtr_m_encryptor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06002DC6 RID: 11718 RVA: 0x00103B24 File Offset: 0x00101D24
		// (set) Token: 0x06002DC7 RID: 11719 RVA: 0x00103B58 File Offset: 0x00101D58
		public unsafe CryptoStream _cs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MACTripleDES.NativeFieldInfoPtr__cs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CryptoStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MACTripleDES.NativeFieldInfoPtr__cs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06002DC8 RID: 11720 RVA: 0x00103B80 File Offset: 0x00101D80
		// (set) Token: 0x06002DC9 RID: 11721 RVA: 0x00103BB4 File Offset: 0x00101DB4
		public unsafe TailStream _ts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MACTripleDES.NativeFieldInfoPtr__ts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TailStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MACTripleDES.NativeFieldInfoPtr__ts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06002DCA RID: 11722 RVA: 0x00103BDC File Offset: 0x00101DDC
		// (set) Token: 0x06002DCB RID: 11723 RVA: 0x00103C04 File Offset: 0x00101E04
		public unsafe int m_bytesPerBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MACTripleDES.NativeFieldInfoPtr_m_bytesPerBlock);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MACTripleDES.NativeFieldInfoPtr_m_bytesPerBlock)) = value;
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06002DCC RID: 11724 RVA: 0x00103C28 File Offset: 0x00101E28
		// (set) Token: 0x06002DCD RID: 11725 RVA: 0x00103C5C File Offset: 0x00101E5C
		public unsafe TripleDES des
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MACTripleDES.NativeFieldInfoPtr_des);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TripleDES>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MACTripleDES.NativeFieldInfoPtr_des), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002854 RID: 10324
		private static readonly IntPtr NativeFieldInfoPtr_m_encryptor;

		// Token: 0x04002855 RID: 10325
		private static readonly IntPtr NativeFieldInfoPtr__cs;

		// Token: 0x04002856 RID: 10326
		private static readonly IntPtr NativeFieldInfoPtr__ts;

		// Token: 0x04002857 RID: 10327
		private static readonly IntPtr NativeFieldInfoPtr_m_bytesPerBlock;

		// Token: 0x04002858 RID: 10328
		private static readonly IntPtr NativeFieldInfoPtr_des;

		// Token: 0x04002859 RID: 10329
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400285A RID: 10330
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_Void_0;

		// Token: 0x0400285B RID: 10331
		private static readonly IntPtr NativeMethodInfoPtr_HashCore_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x0400285C RID: 10332
		private static readonly IntPtr NativeMethodInfoPtr_HashFinal_Protected_Virtual_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400285D RID: 10333
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;
	}
}
