using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x0200000F RID: 15
	[StructLayout(2)]
	public struct BinXmlSqlDecimal
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003508 File Offset: 0x00001708
		public unsafe bool IsPositive
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlDecimal.NativeMethodInfoPtr_get_IsPositive_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000354C File Offset: 0x0000174C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 492437, RefRangeEnd = 492438, XrefRangeStart = 492418, XrefRangeEnd = 492437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinXmlSqlDecimal(Il2CppStructArray<byte> data, int offset, bool trim)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trim;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlDecimal.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000035BC File Offset: 0x000017BC
		[CallerCount(0)]
		public unsafe static uint UIntFromByteArray(Il2CppStructArray<byte> data, int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlDecimal.NativeMethodInfoPtr_UIntFromByteArray_Private_Static_UInt32_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003628 File Offset: 0x00001828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492438, XrefRangeEnd = 492441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MpDiv1(Il2CppStructArray<uint> rgulU, ref int ciulU, uint iulD, out uint iulR)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgulU);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ciulU;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref iulD;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &iulR;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlDecimal.NativeMethodInfoPtr_MpDiv1_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_byref_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000036B0 File Offset: 0x000018B0
		[CallerCount(0)]
		public unsafe static void MpNormalize(Il2CppStructArray<uint> rgulU, ref int ciulU)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgulU);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ciulU;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlDecimal.NativeMethodInfoPtr_MpNormalize_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003710 File Offset: 0x00001910
		[CallerCount(0)]
		public unsafe static char ChFromDigit(uint uiDigit)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uiDigit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlDecimal.NativeMethodInfoPtr_ChFromDigit_Private_Static_Char_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003764 File Offset: 0x00001964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 492441, XrefRangeEnd = 492445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal ToDecimal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlDecimal.NativeMethodInfoPtr_ToDecimal_Public_Decimal_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000037A8 File Offset: 0x000019A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 492449, RefRangeEnd = 492450, XrefRangeStart = 492445, XrefRangeEnd = 492449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TrimTrailingZeros()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlDecimal.NativeMethodInfoPtr_TrimTrailingZeros_Private_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000037DC File Offset: 0x000019DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 492475, RefRangeEnd = 492476, XrefRangeStart = 492450, XrefRangeEnd = 492475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinXmlSqlDecimal.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003818 File Offset: 0x00001A18
		// Note: this type is marked as 'beforefieldinit'.
		static BinXmlSqlDecimal()
		{
			Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "BinXmlSqlDecimal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr);
			BinXmlSqlDecimal.NativeFieldInfoPtr_m_bLen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "m_bLen");
			BinXmlSqlDecimal.NativeFieldInfoPtr_m_bPrec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "m_bPrec");
			BinXmlSqlDecimal.NativeFieldInfoPtr_m_bScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "m_bScale");
			BinXmlSqlDecimal.NativeFieldInfoPtr_m_bSign = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "m_bSign");
			BinXmlSqlDecimal.NativeFieldInfoPtr_m_data1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "m_data1");
			BinXmlSqlDecimal.NativeFieldInfoPtr_m_data2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "m_data2");
			BinXmlSqlDecimal.NativeFieldInfoPtr_m_data3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "m_data3");
			BinXmlSqlDecimal.NativeFieldInfoPtr_m_data4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "m_data4");
			BinXmlSqlDecimal.NativeFieldInfoPtr_NUMERIC_MAX_PRECISION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "NUMERIC_MAX_PRECISION");
			BinXmlSqlDecimal.NativeFieldInfoPtr_MaxPrecision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "MaxPrecision");
			BinXmlSqlDecimal.NativeFieldInfoPtr_MaxScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "MaxScale");
			BinXmlSqlDecimal.NativeFieldInfoPtr_x_cNumeMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "x_cNumeMax");
			BinXmlSqlDecimal.NativeFieldInfoPtr_x_lInt32Base = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "x_lInt32Base");
			BinXmlSqlDecimal.NativeFieldInfoPtr_x_ulInt32Base = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "x_ulInt32Base");
			BinXmlSqlDecimal.NativeFieldInfoPtr_x_ulInt32BaseForMod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "x_ulInt32BaseForMod");
			BinXmlSqlDecimal.NativeFieldInfoPtr_x_llMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "x_llMax");
			BinXmlSqlDecimal.NativeFieldInfoPtr_DUINT_BASE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "DUINT_BASE");
			BinXmlSqlDecimal.NativeFieldInfoPtr_DUINT_BASE2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "DUINT_BASE2");
			BinXmlSqlDecimal.NativeFieldInfoPtr_DUINT_BASE3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "DUINT_BASE3");
			BinXmlSqlDecimal.NativeFieldInfoPtr_x_rgulShiftBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "x_rgulShiftBase");
			BinXmlSqlDecimal.NativeFieldInfoPtr_rgCLenFromPrec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, "rgCLenFromPrec");
			BinXmlSqlDecimal.NativeMethodInfoPtr_get_IsPositive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, 100663320);
			BinXmlSqlDecimal.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, 100663321);
			BinXmlSqlDecimal.NativeMethodInfoPtr_UIntFromByteArray_Private_Static_UInt32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, 100663322);
			BinXmlSqlDecimal.NativeMethodInfoPtr_MpDiv1_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, 100663323);
			BinXmlSqlDecimal.NativeMethodInfoPtr_MpNormalize_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, 100663324);
			BinXmlSqlDecimal.NativeMethodInfoPtr_ChFromDigit_Private_Static_Char_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, 100663325);
			BinXmlSqlDecimal.NativeMethodInfoPtr_ToDecimal_Public_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, 100663326);
			BinXmlSqlDecimal.NativeMethodInfoPtr_TrimTrailingZeros_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, 100663327);
			BinXmlSqlDecimal.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, 100663328);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003AA0 File Offset: 0x00001CA0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BinXmlSqlDecimal>.NativeClassPtr, ref this));
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00003AB4 File Offset: 0x00001CB4
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00003AD2 File Offset: 0x00001CD2
		public unsafe static byte NUMERIC_MAX_PRECISION
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_NUMERIC_MAX_PRECISION, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_NUMERIC_MAX_PRECISION, (void*)(&value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003AE4 File Offset: 0x00001CE4
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00003B02 File Offset: 0x00001D02
		public unsafe static byte MaxPrecision
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_MaxPrecision, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_MaxPrecision, (void*)(&value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003B14 File Offset: 0x00001D14
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00003B32 File Offset: 0x00001D32
		public unsafe static byte MaxScale
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_MaxScale, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_MaxScale, (void*)(&value));
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003B44 File Offset: 0x00001D44
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00003B62 File Offset: 0x00001D62
		public unsafe static int x_cNumeMax
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_cNumeMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_cNumeMax, (void*)(&value));
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003B74 File Offset: 0x00001D74
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00003B92 File Offset: 0x00001D92
		public unsafe static long x_lInt32Base
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_lInt32Base, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_lInt32Base, (void*)(&value));
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003BA4 File Offset: 0x00001DA4
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00003BC2 File Offset: 0x00001DC2
		public unsafe static ulong x_ulInt32Base
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_ulInt32Base, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_ulInt32Base, (void*)(&value));
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003BD4 File Offset: 0x00001DD4
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00003BF2 File Offset: 0x00001DF2
		public unsafe static ulong x_ulInt32BaseForMod
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_ulInt32BaseForMod, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_ulInt32BaseForMod, (void*)(&value));
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003C04 File Offset: 0x00001E04
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00003C22 File Offset: 0x00001E22
		public unsafe static ulong x_llMax
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_llMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_llMax, (void*)(&value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003C34 File Offset: 0x00001E34
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00003C52 File Offset: 0x00001E52
		public unsafe static double DUINT_BASE
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_DUINT_BASE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_DUINT_BASE, (void*)(&value));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00003C64 File Offset: 0x00001E64
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00003C82 File Offset: 0x00001E82
		public unsafe static double DUINT_BASE2
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_DUINT_BASE2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_DUINT_BASE2, (void*)(&value));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00003C94 File Offset: 0x00001E94
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00003CB2 File Offset: 0x00001EB2
		public unsafe static double DUINT_BASE3
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_DUINT_BASE3, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_DUINT_BASE3, (void*)(&value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003CC4 File Offset: 0x00001EC4
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00003CEF File Offset: 0x00001EEF
		public unsafe static Il2CppStructArray<uint> x_rgulShiftBase
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_rgulShiftBase, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_x_rgulShiftBase, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00003D04 File Offset: 0x00001F04
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00003D2F File Offset: 0x00001F2F
		public unsafe static Il2CppStructArray<byte> rgCLenFromPrec
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BinXmlSqlDecimal.NativeFieldInfoPtr_rgCLenFromPrec, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BinXmlSqlDecimal.NativeFieldInfoPtr_rgCLenFromPrec, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr_m_bLen;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeFieldInfoPtr_m_bPrec;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeFieldInfoPtr_m_bScale;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeFieldInfoPtr_m_bSign;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeFieldInfoPtr_m_data1;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr_m_data2;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr_m_data3;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_m_data4;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr_NUMERIC_MAX_PRECISION;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr_MaxPrecision;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_MaxScale;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr_x_cNumeMax;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_x_lInt32Base;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr_x_ulInt32Base;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_x_ulInt32BaseForMod;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_x_llMax;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr_DUINT_BASE;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeFieldInfoPtr_DUINT_BASE2;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeFieldInfoPtr_DUINT_BASE3;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeFieldInfoPtr_x_rgulShiftBase;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeFieldInfoPtr_rgCLenFromPrec;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPositive_Public_get_Boolean_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_Boolean_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_UIntFromByteArray_Private_Static_UInt32_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_MpDiv1_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_byref_UInt32_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_MpNormalize_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_ChFromDigit_Private_Static_Char_UInt32_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Decimal_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_TrimTrailingZeros_Private_Void_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000089 RID: 137
		[FieldOffset(0)]
		public byte m_bLen;

		// Token: 0x0400008A RID: 138
		[FieldOffset(1)]
		public byte m_bPrec;

		// Token: 0x0400008B RID: 139
		[FieldOffset(2)]
		public byte m_bScale;

		// Token: 0x0400008C RID: 140
		[FieldOffset(3)]
		public byte m_bSign;

		// Token: 0x0400008D RID: 141
		[FieldOffset(4)]
		public uint m_data1;

		// Token: 0x0400008E RID: 142
		[FieldOffset(8)]
		public uint m_data2;

		// Token: 0x0400008F RID: 143
		[FieldOffset(12)]
		public uint m_data3;

		// Token: 0x04000090 RID: 144
		[FieldOffset(16)]
		public uint m_data4;
	}
}
