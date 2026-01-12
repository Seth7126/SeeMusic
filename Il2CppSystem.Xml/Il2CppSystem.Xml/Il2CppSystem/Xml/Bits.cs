using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x0200001B RID: 27
	public static class Bits : Object
	{
		// Token: 0x060001FE RID: 510 RVA: 0x0000B768 File Offset: 0x00009968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 494310, XrefRangeEnd = 494314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Count(uint num)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref num;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bits.NativeMethodInfoPtr_Count_Public_Static_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000B7BC File Offset: 0x000099BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 494321, RefRangeEnd = 494323, XrefRangeStart = 494314, XrefRangeEnd = 494321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int LeastPosition(uint num)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref num;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Bits.NativeMethodInfoPtr_LeastPosition_Public_Static_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000B810 File Offset: 0x00009A10
		// Note: this type is marked as 'beforefieldinit'.
		static Bits()
		{
			Il2CppClassPointerStore<Bits>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "Bits");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Bits>.NativeClassPtr);
			Bits.NativeFieldInfoPtr_MASK_0101010101010101 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bits>.NativeClassPtr, "MASK_0101010101010101");
			Bits.NativeFieldInfoPtr_MASK_0011001100110011 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bits>.NativeClassPtr, "MASK_0011001100110011");
			Bits.NativeFieldInfoPtr_MASK_0000111100001111 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bits>.NativeClassPtr, "MASK_0000111100001111");
			Bits.NativeFieldInfoPtr_MASK_0000000011111111 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bits>.NativeClassPtr, "MASK_0000000011111111");
			Bits.NativeFieldInfoPtr_MASK_1111111111111111 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Bits>.NativeClassPtr, "MASK_1111111111111111");
			Bits.NativeMethodInfoPtr_Count_Public_Static_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bits>.NativeClassPtr, 100663520);
			Bits.NativeMethodInfoPtr_LeastPosition_Public_Static_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Bits>.NativeClassPtr, 100663521);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x000021EC File Offset: 0x000003EC
		public Bits(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000B8CC File Offset: 0x00009ACC
		// (set) Token: 0x06000203 RID: 515 RVA: 0x0000B8EA File Offset: 0x00009AEA
		public unsafe static uint MASK_0101010101010101
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(Bits.NativeFieldInfoPtr_MASK_0101010101010101, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Bits.NativeFieldInfoPtr_MASK_0101010101010101, (void*)(&value));
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000B8FC File Offset: 0x00009AFC
		// (set) Token: 0x06000205 RID: 517 RVA: 0x0000B91A File Offset: 0x00009B1A
		public unsafe static uint MASK_0011001100110011
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(Bits.NativeFieldInfoPtr_MASK_0011001100110011, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Bits.NativeFieldInfoPtr_MASK_0011001100110011, (void*)(&value));
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000B92C File Offset: 0x00009B2C
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000B94A File Offset: 0x00009B4A
		public unsafe static uint MASK_0000111100001111
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(Bits.NativeFieldInfoPtr_MASK_0000111100001111, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Bits.NativeFieldInfoPtr_MASK_0000111100001111, (void*)(&value));
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000B95C File Offset: 0x00009B5C
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000B97A File Offset: 0x00009B7A
		public unsafe static uint MASK_0000000011111111
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(Bits.NativeFieldInfoPtr_MASK_0000000011111111, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Bits.NativeFieldInfoPtr_MASK_0000000011111111, (void*)(&value));
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000B98C File Offset: 0x00009B8C
		// (set) Token: 0x0600020B RID: 523 RVA: 0x0000B9AA File Offset: 0x00009BAA
		public unsafe static uint MASK_1111111111111111
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(Bits.NativeFieldInfoPtr_MASK_1111111111111111, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Bits.NativeFieldInfoPtr_MASK_1111111111111111, (void*)(&value));
			}
		}

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeFieldInfoPtr_MASK_0101010101010101;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeFieldInfoPtr_MASK_0011001100110011;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeFieldInfoPtr_MASK_0000111100001111;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeFieldInfoPtr_MASK_0000000011111111;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeFieldInfoPtr_MASK_1111111111111111;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr_Count_Public_Static_Int32_UInt32_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr_LeastPosition_Public_Static_Int32_UInt32_0;
	}
}
