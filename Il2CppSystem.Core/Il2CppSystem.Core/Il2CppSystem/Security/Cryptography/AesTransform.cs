using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.Cryptography;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x0200001B RID: 27
	public class AesTransform : SymmetricTransform
	{
		// Token: 0x0600008F RID: 143 RVA: 0x0000A4E0 File Offset: 0x000086E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 848006, RefRangeEnd = 848008, XrefRangeStart = 847926, XrefRangeEnd = 848006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AesTransform(Aes algo, bool encryption, Il2CppStructArray<byte> key, Il2CppStructArray<byte> iv)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AesTransform>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(algo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref encryption;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(iv);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AesTransform.NativeMethodInfoPtr__ctor_Public_Void_Aes_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000A588 File Offset: 0x00008788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848008, XrefRangeEnd = 848009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AesTransform.NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000A604 File Offset: 0x00008804
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 848013, RefRangeEnd = 848015, XrefRangeStart = 848009, XrefRangeEnd = 848013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint SubByte(uint a)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AesTransform.NativeMethodInfoPtr_SubByte_Private_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000A668 File Offset: 0x00008868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 848015, XrefRangeEnd = 848044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Encrypt128(Il2CppStructArray<byte> indata, Il2CppStructArray<byte> outdata, Il2CppStructArray<uint> ekey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indata);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outdata);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ekey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AesTransform.NativeMethodInfoPtr_Encrypt128_Private_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000A6F4 File Offset: 0x000088F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 848074, RefRangeEnd = 848075, XrefRangeStart = 848044, XrefRangeEnd = 848074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Decrypt128(Il2CppStructArray<byte> indata, Il2CppStructArray<byte> outdata, Il2CppStructArray<uint> ekey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indata);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outdata);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ekey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AesTransform.NativeMethodInfoPtr_Decrypt128_Private_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000A780 File Offset: 0x00008980
		// Note: this type is marked as 'beforefieldinit'.
		static AesTransform()
		{
			Il2CppClassPointerStore<AesTransform>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Security.Cryptography", "AesTransform");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AesTransform>.NativeClassPtr);
			AesTransform.NativeFieldInfoPtr_expandedKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "expandedKey");
			AesTransform.NativeFieldInfoPtr_Nk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "Nk");
			AesTransform.NativeFieldInfoPtr_Nr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "Nr");
			AesTransform.NativeFieldInfoPtr_Rcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "Rcon");
			AesTransform.NativeFieldInfoPtr_SBox = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "SBox");
			AesTransform.NativeFieldInfoPtr_iSBox = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "iSBox");
			AesTransform.NativeFieldInfoPtr_T0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "T0");
			AesTransform.NativeFieldInfoPtr_T1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "T1");
			AesTransform.NativeFieldInfoPtr_T2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "T2");
			AesTransform.NativeFieldInfoPtr_T3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "T3");
			AesTransform.NativeFieldInfoPtr_iT0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "iT0");
			AesTransform.NativeFieldInfoPtr_iT1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "iT1");
			AesTransform.NativeFieldInfoPtr_iT2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "iT2");
			AesTransform.NativeFieldInfoPtr_iT3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, "iT3");
			AesTransform.NativeMethodInfoPtr__ctor_Public_Void_Aes_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, 100663388);
			AesTransform.NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, 100663389);
			AesTransform.NativeMethodInfoPtr_SubByte_Private_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, 100663390);
			AesTransform.NativeMethodInfoPtr_Encrypt128_Private_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, 100663391);
			AesTransform.NativeMethodInfoPtr_Decrypt128_Private_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AesTransform>.NativeClassPtr, 100663392);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000A92C File Offset: 0x00008B2C
		public AesTransform(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000096 RID: 150 RVA: 0x0000A938 File Offset: 0x00008B38
		// (set) Token: 0x06000097 RID: 151 RVA: 0x0000A96C File Offset: 0x00008B6C
		public unsafe Il2CppStructArray<uint> expandedKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AesTransform.NativeFieldInfoPtr_expandedKey);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AesTransform.NativeFieldInfoPtr_expandedKey), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000098 RID: 152 RVA: 0x0000A994 File Offset: 0x00008B94
		// (set) Token: 0x06000099 RID: 153 RVA: 0x0000A9BC File Offset: 0x00008BBC
		public unsafe int Nk
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AesTransform.NativeFieldInfoPtr_Nk);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AesTransform.NativeFieldInfoPtr_Nk)) = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600009A RID: 154 RVA: 0x0000A9E0 File Offset: 0x00008BE0
		// (set) Token: 0x0600009B RID: 155 RVA: 0x0000AA08 File Offset: 0x00008C08
		public unsafe int Nr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AesTransform.NativeFieldInfoPtr_Nr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AesTransform.NativeFieldInfoPtr_Nr)) = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600009C RID: 156 RVA: 0x0000AA2C File Offset: 0x00008C2C
		// (set) Token: 0x0600009D RID: 157 RVA: 0x0000AA57 File Offset: 0x00008C57
		public unsafe static Il2CppStructArray<uint> Rcon
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AesTransform.NativeFieldInfoPtr_Rcon, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AesTransform.NativeFieldInfoPtr_Rcon, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600009E RID: 158 RVA: 0x0000AA6C File Offset: 0x00008C6C
		// (set) Token: 0x0600009F RID: 159 RVA: 0x0000AA97 File Offset: 0x00008C97
		public unsafe static Il2CppStructArray<byte> SBox
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AesTransform.NativeFieldInfoPtr_SBox, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AesTransform.NativeFieldInfoPtr_SBox, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x0000AAAC File Offset: 0x00008CAC
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x0000AAD7 File Offset: 0x00008CD7
		public unsafe static Il2CppStructArray<byte> iSBox
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AesTransform.NativeFieldInfoPtr_iSBox, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AesTransform.NativeFieldInfoPtr_iSBox, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x0000AAEC File Offset: 0x00008CEC
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x0000AB17 File Offset: 0x00008D17
		public unsafe static Il2CppStructArray<uint> T0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AesTransform.NativeFieldInfoPtr_T0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AesTransform.NativeFieldInfoPtr_T0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x0000AB2C File Offset: 0x00008D2C
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x0000AB57 File Offset: 0x00008D57
		public unsafe static Il2CppStructArray<uint> T1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AesTransform.NativeFieldInfoPtr_T1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AesTransform.NativeFieldInfoPtr_T1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000AB6C File Offset: 0x00008D6C
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x0000AB97 File Offset: 0x00008D97
		public unsafe static Il2CppStructArray<uint> T2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AesTransform.NativeFieldInfoPtr_T2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AesTransform.NativeFieldInfoPtr_T2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000ABAC File Offset: 0x00008DAC
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x0000ABD7 File Offset: 0x00008DD7
		public unsafe static Il2CppStructArray<uint> T3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AesTransform.NativeFieldInfoPtr_T3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AesTransform.NativeFieldInfoPtr_T3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000AA RID: 170 RVA: 0x0000ABEC File Offset: 0x00008DEC
		// (set) Token: 0x060000AB RID: 171 RVA: 0x0000AC17 File Offset: 0x00008E17
		public unsafe static Il2CppStructArray<uint> iT0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AesTransform.NativeFieldInfoPtr_iT0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AesTransform.NativeFieldInfoPtr_iT0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000AC RID: 172 RVA: 0x0000AC2C File Offset: 0x00008E2C
		// (set) Token: 0x060000AD RID: 173 RVA: 0x0000AC57 File Offset: 0x00008E57
		public unsafe static Il2CppStructArray<uint> iT1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AesTransform.NativeFieldInfoPtr_iT1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AesTransform.NativeFieldInfoPtr_iT1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000AE RID: 174 RVA: 0x0000AC6C File Offset: 0x00008E6C
		// (set) Token: 0x060000AF RID: 175 RVA: 0x0000AC97 File Offset: 0x00008E97
		public unsafe static Il2CppStructArray<uint> iT2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AesTransform.NativeFieldInfoPtr_iT2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AesTransform.NativeFieldInfoPtr_iT2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000ACAC File Offset: 0x00008EAC
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x0000ACD7 File Offset: 0x00008ED7
		public unsafe static Il2CppStructArray<uint> iT3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AesTransform.NativeFieldInfoPtr_iT3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AesTransform.NativeFieldInfoPtr_iT3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeFieldInfoPtr_expandedKey;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr_Nk;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr_Nr;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr_Rcon;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr_SBox;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr_iSBox;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeFieldInfoPtr_T0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeFieldInfoPtr_T1;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeFieldInfoPtr_T2;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeFieldInfoPtr_T3;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr_iT0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr_iT1;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_iT2;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr_iT3;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Aes_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_SubByte_Private_UInt32_UInt32_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt128_Private_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt128_Private_Void_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Il2CppStructArray_1_UInt32_0;
	}
}
