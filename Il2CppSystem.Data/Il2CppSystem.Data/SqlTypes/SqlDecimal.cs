using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000B0 RID: 176
	[Serializable]
	[StructLayout(2)]
	public struct SqlDecimal
	{
		// Token: 0x06000EF4 RID: 3828 RVA: 0x00056B20 File Offset: 0x00054D20
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 707369, RefRangeEnd = 707372, XrefRangeStart = 707344, XrefRangeEnd = 707369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte CalculatePrecision()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_CalculatePrecision_Private_Byte_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x00056B64 File Offset: 0x00054D64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707389, RefRangeEnd = 707390, XrefRangeStart = 707372, XrefRangeEnd = 707389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool VerifyPrecision(byte precision)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref precision;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_VerifyPrecision_Private_Boolean_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x00056BB8 File Offset: 0x00054DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707390, XrefRangeEnd = 707394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDecimal(bool fNull)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x00056C00 File Offset: 0x00054E00
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 707411, RefRangeEnd = 707415, XrefRangeStart = 707394, XrefRangeEnd = 707411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDecimal(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr__ctor_Public_Void_Decimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x00056C48 File Offset: 0x00054E48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707415, XrefRangeEnd = 707449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDecimal(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00056C90 File Offset: 0x00054E90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707459, RefRangeEnd = 707460, XrefRangeStart = 707449, XrefRangeEnd = 707459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDecimal(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00056CD8 File Offset: 0x00054ED8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 707482, RefRangeEnd = 707486, XrefRangeStart = 707460, XrefRangeEnd = 707482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDecimal(Il2CppStructArray<uint> rglData, byte bLen, byte bPrec, byte bScale, bool fPositive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rglData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bLen;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bPrec;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bScale;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fPositive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_UInt32_Byte_Byte_Byte_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x00056D70 File Offset: 0x00054F70
		public unsafe bool IsNull
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 707490, RefRangeEnd = 707493, XrefRangeStart = 707486, XrefRangeEnd = 707490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x00056DB4 File Offset: 0x00054FB4
		public unsafe Decimal Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707493, XrefRangeEnd = 707497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_get_Value_Public_get_Decimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x00056DF8 File Offset: 0x00054FF8
		public unsafe bool IsPositive
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 707507, RefRangeEnd = 707521, XrefRangeStart = 707497, XrefRangeEnd = 707507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_get_IsPositive_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00056E3C File Offset: 0x0005503C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707521, XrefRangeEnd = 707525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPositive()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_SetPositive_Private_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00056E70 File Offset: 0x00055070
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707529, RefRangeEnd = 707530, XrefRangeStart = 707525, XrefRangeEnd = 707529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSignBit(bool fPositive)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fPositive;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_SetSignBit_Private_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x00056EB8 File Offset: 0x000550B8
		public unsafe byte Scale
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 707537, RefRangeEnd = 707538, XrefRangeStart = 707530, XrefRangeEnd = 707537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_get_Scale_Public_get_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000F01 RID: 3841 RVA: 0x00056EFC File Offset: 0x000550FC
		public unsafe Il2CppStructArray<int> Data
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 707548, RefRangeEnd = 707549, XrefRangeStart = 707538, XrefRangeEnd = 707548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x00056F44 File Offset: 0x00055144
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707584, RefRangeEnd = 707585, XrefRangeStart = 707549, XrefRangeEnd = 707584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x00056F80 File Offset: 0x00055180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707585, XrefRangeEnd = 707633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDecimal Parse(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_Parse_Public_Static_SqlDecimal_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x00056FD8 File Offset: 0x000551D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707648, RefRangeEnd = 707649, XrefRangeStart = 707633, XrefRangeEnd = 707648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double ToDouble()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_ToDouble_Public_Double_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x0005701C File Offset: 0x0005521C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 707660, RefRangeEnd = 707662, XrefRangeStart = 707649, XrefRangeEnd = 707660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal ToDecimal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_ToDecimal_Private_Decimal_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00057060 File Offset: 0x00055260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707662, XrefRangeEnd = 707663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDecimal(Decimal x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x000570B4 File Offset: 0x000552B4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 707665, RefRangeEnd = 707675, XrefRangeStart = 707663, XrefRangeEnd = 707665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDecimal(long x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00057108 File Offset: 0x00055308
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707691, RefRangeEnd = 707692, XrefRangeStart = 707675, XrefRangeEnd = 707691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDecimal operator -(SqlDecimal x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlDecimal_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0005715C File Offset: 0x0005535C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 707761, RefRangeEnd = 707767, XrefRangeStart = 707692, XrefRangeEnd = 707761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDecimal operator +(SqlDecimal x, SqlDecimal y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Addition_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x000571C4 File Offset: 0x000553C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707767, XrefRangeEnd = 707795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDecimal operator -(SqlDecimal x, SqlDecimal y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x0005722C File Offset: 0x0005542C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707795, XrefRangeEnd = 707869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDecimal operator *(SqlDecimal x, SqlDecimal y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x00057294 File Offset: 0x00055494
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 707928, RefRangeEnd = 707931, XrefRangeStart = 707869, XrefRangeEnd = 707928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDecimal operator /(SqlDecimal x, SqlDecimal y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Division_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x000572FC File Offset: 0x000554FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707931, XrefRangeEnd = 707939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDecimal(SqlByte x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x00057350 File Offset: 0x00055550
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707939, XrefRangeEnd = 707947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDecimal(SqlInt16 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x000573A4 File Offset: 0x000555A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707947, XrefRangeEnd = 707955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDecimal(SqlInt32 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x000573F8 File Offset: 0x000555F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707955, XrefRangeEnd = 707963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDecimal(SqlInt64 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x0005744C File Offset: 0x0005564C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707971, RefRangeEnd = 707972, XrefRangeStart = 707963, XrefRangeEnd = 707971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDecimal(SqlMoney x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x000574A0 File Offset: 0x000556A0
		[CallerCount(0)]
		public unsafe static void ZeroToMaxLen(Il2CppStructArray<uint> rgulData, int cUI4sCur)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgulData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cUI4sCur;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_ZeroToMaxLen_Private_Static_Void_Il2CppStructArray_1_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x00057500 File Offset: 0x00055700
		[CallerCount(0)]
		public unsafe bool FZero()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_FZero_Private_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x00057544 File Offset: 0x00055744
		[CallerCount(0)]
		public unsafe bool FGt10_38()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_FGt10_38_Private_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x00057588 File Offset: 0x00055788
		[CallerCount(0)]
		public unsafe bool FGt10_38(Il2CppStructArray<uint> rglData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rglData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_FGt10_38_Private_Boolean_Il2CppStructArray_1_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x000575E0 File Offset: 0x000557E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707972, XrefRangeEnd = 707980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte BGetPrecUI4(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_BGetPrecUI4_Private_Static_Byte_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00057634 File Offset: 0x00055834
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707990, RefRangeEnd = 707991, XrefRangeStart = 707980, XrefRangeEnd = 707990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte BGetPrecUI8(ulong dwlVal)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dwlVal;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_BGetPrecUI8_Private_Static_Byte_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x00057688 File Offset: 0x00055888
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708004, RefRangeEnd = 708005, XrefRangeStart = 707991, XrefRangeEnd = 708004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddULong(uint ulAdd)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ulAdd;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_AddULong_Private_Void_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x000576D0 File Offset: 0x000558D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 708020, RefRangeEnd = 708022, XrefRangeStart = 708005, XrefRangeEnd = 708020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MultByULong(uint uiMultiplier)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uiMultiplier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_MultByULong_Private_Void_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00057718 File Offset: 0x00055918
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708029, RefRangeEnd = 708030, XrefRangeStart = 708022, XrefRangeEnd = 708029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint DivByULong(uint iDivisor)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iDivisor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_DivByULong_Private_UInt32_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x0005776C File Offset: 0x0005596C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 708066, RefRangeEnd = 708075, XrefRangeStart = 708030, XrefRangeEnd = 708066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AdjustScale(int digits, bool fRound)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref digits;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fRound;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_AdjustScale_Internal_Void_Int32_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x000577C4 File Offset: 0x000559C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 708082, RefRangeEnd = 708084, XrefRangeStart = 708075, XrefRangeEnd = 708082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LAbsCmp(SqlDecimal snumOp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref snumOp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_LAbsCmp_Private_Int32_SqlDecimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x00057818 File Offset: 0x00055A18
		[CallerCount(0)]
		public unsafe static void MpMove(Il2CppStructArray<uint> rgulS, int ciulS, Il2CppStructArray<uint> rgulD, out int ciulD)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgulS);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ciulS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgulD);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ciulD;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_MpMove_Private_Static_Void_Il2CppStructArray_1_UInt32_Int32_Il2CppStructArray_1_UInt32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x000578A4 File Offset: 0x00055AA4
		[CallerCount(0)]
		public unsafe static void MpSet(Il2CppStructArray<uint> rgulD, out int ciulD, uint iulN)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgulD);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ciulD;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref iulN;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_MpSet_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x00057918 File Offset: 0x00055B18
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_MpNormalize_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x00057978 File Offset: 0x00055B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708084, XrefRangeEnd = 708087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MpMul1(Il2CppStructArray<uint> piulD, ref int ciulD, uint iulX)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(piulD);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ciulD;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref iulX;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_MpMul1_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x000579EC File Offset: 0x00055BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708087, XrefRangeEnd = 708090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_MpDiv1_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_byref_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x00057A74 File Offset: 0x00055C74
		[CallerCount(0)]
		public unsafe static ulong Method_Internal_Static_UInt64_UInt32_UInt32_PDM_0(uint lo, uint hi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lo;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hi;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_Method_Internal_Static_UInt64_UInt32_UInt32_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x00057ADC File Offset: 0x00055CDC
		[CallerCount(0)]
		public unsafe static uint HI(ulong x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_HI_Private_Static_UInt32_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00057B30 File Offset: 0x00055D30
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 708090, RefRangeEnd = 708110, XrefRangeStart = 708090, XrefRangeEnd = 708090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint LO(ulong x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_LO_Private_Static_UInt32_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x00057B84 File Offset: 0x00055D84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708111, RefRangeEnd = 708112, XrefRangeStart = 708110, XrefRangeEnd = 708111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MpDiv(Il2CppStructArray<uint> rgulU, int ciulU, Il2CppStructArray<uint> rgulD, int ciulD, Il2CppStructArray<uint> rgulQ, out int ciulQ, Il2CppStructArray<uint> rgulR, out int ciulR)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgulU);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ciulU;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgulD);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ciulD;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgulQ);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ciulQ;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgulR);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ciulR;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_MpDiv_Private_Static_Void_Il2CppStructArray_1_UInt32_Int32_Il2CppStructArray_1_UInt32_Int32_Il2CppStructArray_1_UInt32_byref_Int32_Il2CppStructArray_1_UInt32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x00057C64 File Offset: 0x00055E64
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 708133, RefRangeEnd = 708137, XrefRangeStart = 708112, XrefRangeEnd = 708133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EComparison CompareNm(SqlDecimal snumOp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref snumOp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_CompareNm_Private_EComparison_SqlDecimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00057CB8 File Offset: 0x00055EB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708137, XrefRangeEnd = 708143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckValidPrecScale(byte bPrec, byte bScale)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bPrec;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bScale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_CheckValidPrecScale_Private_Static_Void_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00057D10 File Offset: 0x00055F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708143, XrefRangeEnd = 708160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator ==(SqlDecimal x, SqlDecimal y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00057D78 File Offset: 0x00055F78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 708177, RefRangeEnd = 708179, XrefRangeStart = 708160, XrefRangeEnd = 708177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator <(SqlDecimal x, SqlDecimal y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x00057DE0 File Offset: 0x00055FE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 708196, RefRangeEnd = 708198, XrefRangeStart = 708179, XrefRangeEnd = 708196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator >(SqlDecimal x, SqlDecimal y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x00057E48 File Offset: 0x00056048
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708202, RefRangeEnd = 708203, XrefRangeStart = 708198, XrefRangeEnd = 708202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean LessThan(SqlDecimal x, SqlDecimal y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x00057EB0 File Offset: 0x000560B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708207, RefRangeEnd = 708208, XrefRangeStart = 708203, XrefRangeEnd = 708207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean GreaterThan(SqlDecimal x, SqlDecimal y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00057F18 File Offset: 0x00056118
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 708227, RefRangeEnd = 708230, XrefRangeStart = 708208, XrefRangeEnd = 708227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDouble ToSqlDouble()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00057F5C File Offset: 0x0005615C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708234, RefRangeEnd = 708235, XrefRangeStart = 708230, XrefRangeEnd = 708234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlInt64 ToSqlInt64()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_ToSqlInt64_Public_SqlInt64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x00057FA0 File Offset: 0x000561A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708257, RefRangeEnd = 708258, XrefRangeStart = 708235, XrefRangeEnd = 708257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlMoney ToSqlMoney()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_ToSqlMoney_Public_SqlMoney_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00057FE4 File Offset: 0x000561E4
		[CallerCount(0)]
		public unsafe static char ChFromDigit(uint uiDigit)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uiDigit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_ChFromDigit_Private_Static_Char_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00058038 File Offset: 0x00056238
		[CallerCount(0)]
		public unsafe void StoreFromWorkingArray(Il2CppStructArray<uint> rguiData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rguiData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_StoreFromWorkingArray_Private_Void_Il2CppStructArray_1_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00058084 File Offset: 0x00056284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708258, XrefRangeEnd = 708262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetToZero()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_SetToZero_Private_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x000580B8 File Offset: 0x000562B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708262, XrefRangeEnd = 708268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00058110 File Offset: 0x00056310
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 708298, RefRangeEnd = 708302, XrefRangeStart = 708268, XrefRangeEnd = 708298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(SqlDecimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlDecimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x00058164 File Offset: 0x00056364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708302, XrefRangeEnd = 708338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x000581BC File Offset: 0x000563BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708338, XrefRangeEnd = 708351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x00058200 File Offset: 0x00056400
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x00058248 File Offset: 0x00056448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708351, XrefRangeEnd = 708363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x00058294 File Offset: 0x00056494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708363, XrefRangeEnd = 708382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x000582E0 File Offset: 0x000564E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708382, XrefRangeEnd = 708390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDecimal.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00058340 File Offset: 0x00056540
		// Note: this type is marked as 'beforefieldinit'.
		static SqlDecimal()
		{
			Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlDecimal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr);
			SqlDecimal.NativeFieldInfoPtr__bStatus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "_bStatus");
			SqlDecimal.NativeFieldInfoPtr__bLen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "_bLen");
			SqlDecimal.NativeFieldInfoPtr__bPrec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "_bPrec");
			SqlDecimal.NativeFieldInfoPtr__bScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "_bScale");
			SqlDecimal.NativeFieldInfoPtr__data1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "_data1");
			SqlDecimal.NativeFieldInfoPtr__data2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "_data2");
			SqlDecimal.NativeFieldInfoPtr__data3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "_data3");
			SqlDecimal.NativeFieldInfoPtr__data4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "_data4");
			SqlDecimal.NativeFieldInfoPtr_s_NUMERIC_MAX_PRECISION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_NUMERIC_MAX_PRECISION");
			SqlDecimal.NativeFieldInfoPtr_MaxPrecision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "MaxPrecision");
			SqlDecimal.NativeFieldInfoPtr_MaxScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "MaxScale");
			SqlDecimal.NativeFieldInfoPtr_s_bNullMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_bNullMask");
			SqlDecimal.NativeFieldInfoPtr_s_bIsNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_bIsNull");
			SqlDecimal.NativeFieldInfoPtr_s_bNotNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_bNotNull");
			SqlDecimal.NativeFieldInfoPtr_s_bReverseNullMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_bReverseNullMask");
			SqlDecimal.NativeFieldInfoPtr_s_bSignMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_bSignMask");
			SqlDecimal.NativeFieldInfoPtr_s_bPositive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_bPositive");
			SqlDecimal.NativeFieldInfoPtr_s_bNegative = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_bNegative");
			SqlDecimal.NativeFieldInfoPtr_s_bReverseSignMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_bReverseSignMask");
			SqlDecimal.NativeFieldInfoPtr_s_uiZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_uiZero");
			SqlDecimal.NativeFieldInfoPtr_s_cNumeMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_cNumeMax");
			SqlDecimal.NativeFieldInfoPtr_s_lInt32Base = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_lInt32Base");
			SqlDecimal.NativeFieldInfoPtr_s_ulInt32Base = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulInt32Base");
			SqlDecimal.NativeFieldInfoPtr_s_ulInt32BaseForMod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulInt32BaseForMod");
			SqlDecimal.NativeFieldInfoPtr_s_llMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_llMax");
			SqlDecimal.NativeFieldInfoPtr_s_ulBase10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulBase10");
			SqlDecimal.NativeFieldInfoPtr_s_DUINT_BASE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_DUINT_BASE");
			SqlDecimal.NativeFieldInfoPtr_s_DUINT_BASE2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_DUINT_BASE2");
			SqlDecimal.NativeFieldInfoPtr_s_DUINT_BASE3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_DUINT_BASE3");
			SqlDecimal.NativeFieldInfoPtr_s_DMAX_NUME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_DMAX_NUME");
			SqlDecimal.NativeFieldInfoPtr_s_DBL_DIG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_DBL_DIG");
			SqlDecimal.NativeFieldInfoPtr_s_cNumeDivScaleMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_cNumeDivScaleMin");
			SqlDecimal.NativeFieldInfoPtr_s_rgulShiftBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_rgulShiftBase");
			SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersLo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_decimalHelpersLo");
			SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersMid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_decimalHelpersMid");
			SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersHi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_decimalHelpersHi");
			SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersHiHi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_decimalHelpersHiHi");
			SqlDecimal.NativeFieldInfoPtr_s_rgCLenFromPrec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_rgCLenFromPrec");
			SqlDecimal.NativeFieldInfoPtr_s_ulT1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulT1");
			SqlDecimal.NativeFieldInfoPtr_s_ulT2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulT2");
			SqlDecimal.NativeFieldInfoPtr_s_ulT3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulT3");
			SqlDecimal.NativeFieldInfoPtr_s_ulT4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulT4");
			SqlDecimal.NativeFieldInfoPtr_s_ulT5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulT5");
			SqlDecimal.NativeFieldInfoPtr_s_ulT6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulT6");
			SqlDecimal.NativeFieldInfoPtr_s_ulT7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulT7");
			SqlDecimal.NativeFieldInfoPtr_s_ulT8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulT8");
			SqlDecimal.NativeFieldInfoPtr_s_ulT9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_ulT9");
			SqlDecimal.NativeFieldInfoPtr_s_dwlT10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_dwlT10");
			SqlDecimal.NativeFieldInfoPtr_s_dwlT11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_dwlT11");
			SqlDecimal.NativeFieldInfoPtr_s_dwlT12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_dwlT12");
			SqlDecimal.NativeFieldInfoPtr_s_dwlT13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_dwlT13");
			SqlDecimal.NativeFieldInfoPtr_s_dwlT14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_dwlT14");
			SqlDecimal.NativeFieldInfoPtr_s_dwlT15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_dwlT15");
			SqlDecimal.NativeFieldInfoPtr_s_dwlT16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_dwlT16");
			SqlDecimal.NativeFieldInfoPtr_s_dwlT17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_dwlT17");
			SqlDecimal.NativeFieldInfoPtr_s_dwlT18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_dwlT18");
			SqlDecimal.NativeFieldInfoPtr_s_dwlT19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "s_dwlT19");
			SqlDecimal.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "Null");
			SqlDecimal.NativeFieldInfoPtr_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "MinValue");
			SqlDecimal.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, "MaxValue");
			SqlDecimal.NativeMethodInfoPtr_CalculatePrecision_Private_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665563);
			SqlDecimal.NativeMethodInfoPtr_VerifyPrecision_Private_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665564);
			SqlDecimal.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665565);
			SqlDecimal.NativeMethodInfoPtr__ctor_Public_Void_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665566);
			SqlDecimal.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665567);
			SqlDecimal.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665568);
			SqlDecimal.NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_UInt32_Byte_Byte_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665569);
			SqlDecimal.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665570);
			SqlDecimal.NativeMethodInfoPtr_get_Value_Public_get_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665571);
			SqlDecimal.NativeMethodInfoPtr_get_IsPositive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665572);
			SqlDecimal.NativeMethodInfoPtr_SetPositive_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665573);
			SqlDecimal.NativeMethodInfoPtr_SetSignBit_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665574);
			SqlDecimal.NativeMethodInfoPtr_get_Scale_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665575);
			SqlDecimal.NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665576);
			SqlDecimal.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665577);
			SqlDecimal.NativeMethodInfoPtr_Parse_Public_Static_SqlDecimal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665578);
			SqlDecimal.NativeMethodInfoPtr_ToDouble_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665579);
			SqlDecimal.NativeMethodInfoPtr_ToDecimal_Private_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665580);
			SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665581);
			SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665582);
			SqlDecimal.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlDecimal_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665583);
			SqlDecimal.NativeMethodInfoPtr_op_Addition_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665584);
			SqlDecimal.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665585);
			SqlDecimal.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665586);
			SqlDecimal.NativeMethodInfoPtr_op_Division_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665587);
			SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665588);
			SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665589);
			SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665590);
			SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665591);
			SqlDecimal.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665592);
			SqlDecimal.NativeMethodInfoPtr_ZeroToMaxLen_Private_Static_Void_Il2CppStructArray_1_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665593);
			SqlDecimal.NativeMethodInfoPtr_FZero_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665594);
			SqlDecimal.NativeMethodInfoPtr_FGt10_38_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665595);
			SqlDecimal.NativeMethodInfoPtr_FGt10_38_Private_Boolean_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665596);
			SqlDecimal.NativeMethodInfoPtr_BGetPrecUI4_Private_Static_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665597);
			SqlDecimal.NativeMethodInfoPtr_BGetPrecUI8_Private_Static_Byte_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665598);
			SqlDecimal.NativeMethodInfoPtr_AddULong_Private_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665599);
			SqlDecimal.NativeMethodInfoPtr_MultByULong_Private_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665600);
			SqlDecimal.NativeMethodInfoPtr_DivByULong_Private_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665601);
			SqlDecimal.NativeMethodInfoPtr_AdjustScale_Internal_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665602);
			SqlDecimal.NativeMethodInfoPtr_LAbsCmp_Private_Int32_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665603);
			SqlDecimal.NativeMethodInfoPtr_MpMove_Private_Static_Void_Il2CppStructArray_1_UInt32_Int32_Il2CppStructArray_1_UInt32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665604);
			SqlDecimal.NativeMethodInfoPtr_MpSet_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665605);
			SqlDecimal.NativeMethodInfoPtr_MpNormalize_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665606);
			SqlDecimal.NativeMethodInfoPtr_MpMul1_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665607);
			SqlDecimal.NativeMethodInfoPtr_MpDiv1_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665608);
			SqlDecimal.NativeMethodInfoPtr_Method_Internal_Static_UInt64_UInt32_UInt32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665609);
			SqlDecimal.NativeMethodInfoPtr_HI_Private_Static_UInt32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665610);
			SqlDecimal.NativeMethodInfoPtr_LO_Private_Static_UInt32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665611);
			SqlDecimal.NativeMethodInfoPtr_MpDiv_Private_Static_Void_Il2CppStructArray_1_UInt32_Int32_Il2CppStructArray_1_UInt32_Int32_Il2CppStructArray_1_UInt32_byref_Int32_Il2CppStructArray_1_UInt32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665612);
			SqlDecimal.NativeMethodInfoPtr_CompareNm_Private_EComparison_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665613);
			SqlDecimal.NativeMethodInfoPtr_CheckValidPrecScale_Private_Static_Void_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665614);
			SqlDecimal.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665615);
			SqlDecimal.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665616);
			SqlDecimal.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665617);
			SqlDecimal.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665618);
			SqlDecimal.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665619);
			SqlDecimal.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665620);
			SqlDecimal.NativeMethodInfoPtr_ToSqlInt64_Public_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665621);
			SqlDecimal.NativeMethodInfoPtr_ToSqlMoney_Public_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665622);
			SqlDecimal.NativeMethodInfoPtr_ChFromDigit_Private_Static_Char_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665623);
			SqlDecimal.NativeMethodInfoPtr_StoreFromWorkingArray_Private_Void_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665624);
			SqlDecimal.NativeMethodInfoPtr_SetToZero_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665625);
			SqlDecimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665626);
			SqlDecimal.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665627);
			SqlDecimal.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665628);
			SqlDecimal.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665629);
			SqlDecimal.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665630);
			SqlDecimal.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665631);
			SqlDecimal.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665632);
			SqlDecimal.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, 100665633);
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x00058DAC File Offset: 0x00056FAC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SqlDecimal>.NativeClassPtr, ref this));
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x00058DC0 File Offset: 0x00056FC0
		// (set) Token: 0x06000F3E RID: 3902 RVA: 0x00058DDE File Offset: 0x00056FDE
		public unsafe static byte s_NUMERIC_MAX_PRECISION
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_NUMERIC_MAX_PRECISION, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_NUMERIC_MAX_PRECISION, (void*)(&value));
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000F3F RID: 3903 RVA: 0x00058DF0 File Offset: 0x00056FF0
		// (set) Token: 0x06000F40 RID: 3904 RVA: 0x00058E0E File Offset: 0x0005700E
		public unsafe static byte MaxPrecision
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_MaxPrecision, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_MaxPrecision, (void*)(&value));
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x00058E20 File Offset: 0x00057020
		// (set) Token: 0x06000F42 RID: 3906 RVA: 0x00058E3E File Offset: 0x0005703E
		public unsafe static byte MaxScale
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_MaxScale, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_MaxScale, (void*)(&value));
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000F43 RID: 3907 RVA: 0x00058E50 File Offset: 0x00057050
		// (set) Token: 0x06000F44 RID: 3908 RVA: 0x00058E6E File Offset: 0x0005706E
		public unsafe static byte s_bNullMask
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_bNullMask, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_bNullMask, (void*)(&value));
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000F45 RID: 3909 RVA: 0x00058E80 File Offset: 0x00057080
		// (set) Token: 0x06000F46 RID: 3910 RVA: 0x00058E9E File Offset: 0x0005709E
		public unsafe static byte s_bIsNull
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_bIsNull, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_bIsNull, (void*)(&value));
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x00058EB0 File Offset: 0x000570B0
		// (set) Token: 0x06000F48 RID: 3912 RVA: 0x00058ECE File Offset: 0x000570CE
		public unsafe static byte s_bNotNull
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_bNotNull, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_bNotNull, (void*)(&value));
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x00058EE0 File Offset: 0x000570E0
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x00058EFE File Offset: 0x000570FE
		public unsafe static byte s_bReverseNullMask
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_bReverseNullMask, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_bReverseNullMask, (void*)(&value));
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x00058F10 File Offset: 0x00057110
		// (set) Token: 0x06000F4C RID: 3916 RVA: 0x00058F2E File Offset: 0x0005712E
		public unsafe static byte s_bSignMask
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_bSignMask, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_bSignMask, (void*)(&value));
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x00058F40 File Offset: 0x00057140
		// (set) Token: 0x06000F4E RID: 3918 RVA: 0x00058F5E File Offset: 0x0005715E
		public unsafe static byte s_bPositive
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_bPositive, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_bPositive, (void*)(&value));
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x00058F70 File Offset: 0x00057170
		// (set) Token: 0x06000F50 RID: 3920 RVA: 0x00058F8E File Offset: 0x0005718E
		public unsafe static byte s_bNegative
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_bNegative, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_bNegative, (void*)(&value));
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x00058FA0 File Offset: 0x000571A0
		// (set) Token: 0x06000F52 RID: 3922 RVA: 0x00058FBE File Offset: 0x000571BE
		public unsafe static byte s_bReverseSignMask
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_bReverseSignMask, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_bReverseSignMask, (void*)(&value));
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x00058FD0 File Offset: 0x000571D0
		// (set) Token: 0x06000F54 RID: 3924 RVA: 0x00058FEE File Offset: 0x000571EE
		public unsafe static uint s_uiZero
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_uiZero, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_uiZero, (void*)(&value));
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x00059000 File Offset: 0x00057200
		// (set) Token: 0x06000F56 RID: 3926 RVA: 0x0005901E File Offset: 0x0005721E
		public unsafe static int s_cNumeMax
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_cNumeMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_cNumeMax, (void*)(&value));
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x00059030 File Offset: 0x00057230
		// (set) Token: 0x06000F58 RID: 3928 RVA: 0x0005904E File Offset: 0x0005724E
		public unsafe static long s_lInt32Base
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_lInt32Base, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_lInt32Base, (void*)(&value));
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x00059060 File Offset: 0x00057260
		// (set) Token: 0x06000F5A RID: 3930 RVA: 0x0005907E File Offset: 0x0005727E
		public unsafe static ulong s_ulInt32Base
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulInt32Base, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulInt32Base, (void*)(&value));
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x00059090 File Offset: 0x00057290
		// (set) Token: 0x06000F5C RID: 3932 RVA: 0x000590AE File Offset: 0x000572AE
		public unsafe static ulong s_ulInt32BaseForMod
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulInt32BaseForMod, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulInt32BaseForMod, (void*)(&value));
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x000590C0 File Offset: 0x000572C0
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x000590DE File Offset: 0x000572DE
		public unsafe static ulong s_llMax
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_llMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_llMax, (void*)(&value));
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x000590F0 File Offset: 0x000572F0
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x0005910E File Offset: 0x0005730E
		public unsafe static uint s_ulBase10
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulBase10, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulBase10, (void*)(&value));
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x00059120 File Offset: 0x00057320
		// (set) Token: 0x06000F62 RID: 3938 RVA: 0x0005913E File Offset: 0x0005733E
		public unsafe static double s_DUINT_BASE
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_DUINT_BASE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_DUINT_BASE, (void*)(&value));
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x00059150 File Offset: 0x00057350
		// (set) Token: 0x06000F64 RID: 3940 RVA: 0x0005916E File Offset: 0x0005736E
		public unsafe static double s_DUINT_BASE2
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_DUINT_BASE2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_DUINT_BASE2, (void*)(&value));
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x00059180 File Offset: 0x00057380
		// (set) Token: 0x06000F66 RID: 3942 RVA: 0x0005919E File Offset: 0x0005739E
		public unsafe static double s_DUINT_BASE3
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_DUINT_BASE3, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_DUINT_BASE3, (void*)(&value));
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x000591B0 File Offset: 0x000573B0
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x000591CE File Offset: 0x000573CE
		public unsafe static double s_DMAX_NUME
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_DMAX_NUME, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_DMAX_NUME, (void*)(&value));
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x000591E0 File Offset: 0x000573E0
		// (set) Token: 0x06000F6A RID: 3946 RVA: 0x000591FE File Offset: 0x000573FE
		public unsafe static uint s_DBL_DIG
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_DBL_DIG, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_DBL_DIG, (void*)(&value));
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x00059210 File Offset: 0x00057410
		// (set) Token: 0x06000F6C RID: 3948 RVA: 0x0005922E File Offset: 0x0005742E
		public unsafe static byte s_cNumeDivScaleMin
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_cNumeDivScaleMin, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_cNumeDivScaleMin, (void*)(&value));
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x00059240 File Offset: 0x00057440
		// (set) Token: 0x06000F6E RID: 3950 RVA: 0x0005926B File Offset: 0x0005746B
		public unsafe static Il2CppStructArray<uint> s_rgulShiftBase
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_rgulShiftBase, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_rgulShiftBase, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x00059280 File Offset: 0x00057480
		// (set) Token: 0x06000F70 RID: 3952 RVA: 0x000592AB File Offset: 0x000574AB
		public unsafe static Il2CppStructArray<uint> s_decimalHelpersLo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersLo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersLo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x000592C0 File Offset: 0x000574C0
		// (set) Token: 0x06000F72 RID: 3954 RVA: 0x000592EB File Offset: 0x000574EB
		public unsafe static Il2CppStructArray<uint> s_decimalHelpersMid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersMid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersMid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000F73 RID: 3955 RVA: 0x00059300 File Offset: 0x00057500
		// (set) Token: 0x06000F74 RID: 3956 RVA: 0x0005932B File Offset: 0x0005752B
		public unsafe static Il2CppStructArray<uint> s_decimalHelpersHi
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersHi, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersHi, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x00059340 File Offset: 0x00057540
		// (set) Token: 0x06000F76 RID: 3958 RVA: 0x0005936B File Offset: 0x0005756B
		public unsafe static Il2CppStructArray<uint> s_decimalHelpersHiHi
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersHiHi, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_decimalHelpersHiHi, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x00059380 File Offset: 0x00057580
		// (set) Token: 0x06000F78 RID: 3960 RVA: 0x000593AB File Offset: 0x000575AB
		public unsafe static Il2CppStructArray<byte> s_rgCLenFromPrec
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_rgCLenFromPrec, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_rgCLenFromPrec, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x000593C0 File Offset: 0x000575C0
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x000593DE File Offset: 0x000575DE
		public unsafe static uint s_ulT1
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulT1, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulT1, (void*)(&value));
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x000593F0 File Offset: 0x000575F0
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x0005940E File Offset: 0x0005760E
		public unsafe static uint s_ulT2
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulT2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulT2, (void*)(&value));
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x00059420 File Offset: 0x00057620
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x0005943E File Offset: 0x0005763E
		public unsafe static uint s_ulT3
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulT3, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulT3, (void*)(&value));
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x00059450 File Offset: 0x00057650
		// (set) Token: 0x06000F80 RID: 3968 RVA: 0x0005946E File Offset: 0x0005766E
		public unsafe static uint s_ulT4
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulT4, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulT4, (void*)(&value));
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x00059480 File Offset: 0x00057680
		// (set) Token: 0x06000F82 RID: 3970 RVA: 0x0005949E File Offset: 0x0005769E
		public unsafe static uint s_ulT5
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulT5, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulT5, (void*)(&value));
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x000594B0 File Offset: 0x000576B0
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x000594CE File Offset: 0x000576CE
		public unsafe static uint s_ulT6
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulT6, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulT6, (void*)(&value));
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x000594E0 File Offset: 0x000576E0
		// (set) Token: 0x06000F86 RID: 3974 RVA: 0x000594FE File Offset: 0x000576FE
		public unsafe static uint s_ulT7
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulT7, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulT7, (void*)(&value));
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x00059510 File Offset: 0x00057710
		// (set) Token: 0x06000F88 RID: 3976 RVA: 0x0005952E File Offset: 0x0005772E
		public unsafe static uint s_ulT8
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulT8, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulT8, (void*)(&value));
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x00059540 File Offset: 0x00057740
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x0005955E File Offset: 0x0005775E
		public unsafe static uint s_ulT9
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_ulT9, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_ulT9, (void*)(&value));
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x00059570 File Offset: 0x00057770
		// (set) Token: 0x06000F8C RID: 3980 RVA: 0x0005958E File Offset: 0x0005778E
		public unsafe static ulong s_dwlT10
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT10, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT10, (void*)(&value));
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x000595A0 File Offset: 0x000577A0
		// (set) Token: 0x06000F8E RID: 3982 RVA: 0x000595BE File Offset: 0x000577BE
		public unsafe static ulong s_dwlT11
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT11, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT11, (void*)(&value));
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x000595D0 File Offset: 0x000577D0
		// (set) Token: 0x06000F90 RID: 3984 RVA: 0x000595EE File Offset: 0x000577EE
		public unsafe static ulong s_dwlT12
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT12, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT12, (void*)(&value));
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x00059600 File Offset: 0x00057800
		// (set) Token: 0x06000F92 RID: 3986 RVA: 0x0005961E File Offset: 0x0005781E
		public unsafe static ulong s_dwlT13
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT13, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT13, (void*)(&value));
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x00059630 File Offset: 0x00057830
		// (set) Token: 0x06000F94 RID: 3988 RVA: 0x0005964E File Offset: 0x0005784E
		public unsafe static ulong s_dwlT14
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT14, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT14, (void*)(&value));
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x00059660 File Offset: 0x00057860
		// (set) Token: 0x06000F96 RID: 3990 RVA: 0x0005967E File Offset: 0x0005787E
		public unsafe static ulong s_dwlT15
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT15, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT15, (void*)(&value));
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x00059690 File Offset: 0x00057890
		// (set) Token: 0x06000F98 RID: 3992 RVA: 0x000596AE File Offset: 0x000578AE
		public unsafe static ulong s_dwlT16
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT16, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT16, (void*)(&value));
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x000596C0 File Offset: 0x000578C0
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x000596DE File Offset: 0x000578DE
		public unsafe static ulong s_dwlT17
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT17, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT17, (void*)(&value));
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x000596F0 File Offset: 0x000578F0
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x0005970E File Offset: 0x0005790E
		public unsafe static ulong s_dwlT18
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT18, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT18, (void*)(&value));
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x00059720 File Offset: 0x00057920
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x0005973E File Offset: 0x0005793E
		public unsafe static ulong s_dwlT19
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT19, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_s_dwlT19, (void*)(&value));
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x00059750 File Offset: 0x00057950
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x0005976E File Offset: 0x0005796E
		public unsafe static SqlDecimal Null
		{
			get
			{
				SqlDecimal sqlDecimal;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_Null, (void*)(&sqlDecimal));
				return sqlDecimal;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_Null, (void*)(&value));
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x00059780 File Offset: 0x00057980
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x0005979E File Offset: 0x0005799E
		public unsafe static SqlDecimal MinValue
		{
			get
			{
				SqlDecimal sqlDecimal;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_MinValue, (void*)(&sqlDecimal));
				return sqlDecimal;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_MinValue, (void*)(&value));
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x000597B0 File Offset: 0x000579B0
		// (set) Token: 0x06000FA4 RID: 4004 RVA: 0x000597CE File Offset: 0x000579CE
		public unsafe static SqlDecimal MaxValue
		{
			get
			{
				SqlDecimal sqlDecimal;
				IL2CPP.il2cpp_field_static_get_value(SqlDecimal.NativeFieldInfoPtr_MaxValue, (void*)(&sqlDecimal));
				return sqlDecimal;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDecimal.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x04000C4D RID: 3149
		private static readonly IntPtr NativeFieldInfoPtr__bStatus;

		// Token: 0x04000C4E RID: 3150
		private static readonly IntPtr NativeFieldInfoPtr__bLen;

		// Token: 0x04000C4F RID: 3151
		private static readonly IntPtr NativeFieldInfoPtr__bPrec;

		// Token: 0x04000C50 RID: 3152
		private static readonly IntPtr NativeFieldInfoPtr__bScale;

		// Token: 0x04000C51 RID: 3153
		private static readonly IntPtr NativeFieldInfoPtr__data1;

		// Token: 0x04000C52 RID: 3154
		private static readonly IntPtr NativeFieldInfoPtr__data2;

		// Token: 0x04000C53 RID: 3155
		private static readonly IntPtr NativeFieldInfoPtr__data3;

		// Token: 0x04000C54 RID: 3156
		private static readonly IntPtr NativeFieldInfoPtr__data4;

		// Token: 0x04000C55 RID: 3157
		private static readonly IntPtr NativeFieldInfoPtr_s_NUMERIC_MAX_PRECISION;

		// Token: 0x04000C56 RID: 3158
		private static readonly IntPtr NativeFieldInfoPtr_MaxPrecision;

		// Token: 0x04000C57 RID: 3159
		private static readonly IntPtr NativeFieldInfoPtr_MaxScale;

		// Token: 0x04000C58 RID: 3160
		private static readonly IntPtr NativeFieldInfoPtr_s_bNullMask;

		// Token: 0x04000C59 RID: 3161
		private static readonly IntPtr NativeFieldInfoPtr_s_bIsNull;

		// Token: 0x04000C5A RID: 3162
		private static readonly IntPtr NativeFieldInfoPtr_s_bNotNull;

		// Token: 0x04000C5B RID: 3163
		private static readonly IntPtr NativeFieldInfoPtr_s_bReverseNullMask;

		// Token: 0x04000C5C RID: 3164
		private static readonly IntPtr NativeFieldInfoPtr_s_bSignMask;

		// Token: 0x04000C5D RID: 3165
		private static readonly IntPtr NativeFieldInfoPtr_s_bPositive;

		// Token: 0x04000C5E RID: 3166
		private static readonly IntPtr NativeFieldInfoPtr_s_bNegative;

		// Token: 0x04000C5F RID: 3167
		private static readonly IntPtr NativeFieldInfoPtr_s_bReverseSignMask;

		// Token: 0x04000C60 RID: 3168
		private static readonly IntPtr NativeFieldInfoPtr_s_uiZero;

		// Token: 0x04000C61 RID: 3169
		private static readonly IntPtr NativeFieldInfoPtr_s_cNumeMax;

		// Token: 0x04000C62 RID: 3170
		private static readonly IntPtr NativeFieldInfoPtr_s_lInt32Base;

		// Token: 0x04000C63 RID: 3171
		private static readonly IntPtr NativeFieldInfoPtr_s_ulInt32Base;

		// Token: 0x04000C64 RID: 3172
		private static readonly IntPtr NativeFieldInfoPtr_s_ulInt32BaseForMod;

		// Token: 0x04000C65 RID: 3173
		private static readonly IntPtr NativeFieldInfoPtr_s_llMax;

		// Token: 0x04000C66 RID: 3174
		private static readonly IntPtr NativeFieldInfoPtr_s_ulBase10;

		// Token: 0x04000C67 RID: 3175
		private static readonly IntPtr NativeFieldInfoPtr_s_DUINT_BASE;

		// Token: 0x04000C68 RID: 3176
		private static readonly IntPtr NativeFieldInfoPtr_s_DUINT_BASE2;

		// Token: 0x04000C69 RID: 3177
		private static readonly IntPtr NativeFieldInfoPtr_s_DUINT_BASE3;

		// Token: 0x04000C6A RID: 3178
		private static readonly IntPtr NativeFieldInfoPtr_s_DMAX_NUME;

		// Token: 0x04000C6B RID: 3179
		private static readonly IntPtr NativeFieldInfoPtr_s_DBL_DIG;

		// Token: 0x04000C6C RID: 3180
		private static readonly IntPtr NativeFieldInfoPtr_s_cNumeDivScaleMin;

		// Token: 0x04000C6D RID: 3181
		private static readonly IntPtr NativeFieldInfoPtr_s_rgulShiftBase;

		// Token: 0x04000C6E RID: 3182
		private static readonly IntPtr NativeFieldInfoPtr_s_decimalHelpersLo;

		// Token: 0x04000C6F RID: 3183
		private static readonly IntPtr NativeFieldInfoPtr_s_decimalHelpersMid;

		// Token: 0x04000C70 RID: 3184
		private static readonly IntPtr NativeFieldInfoPtr_s_decimalHelpersHi;

		// Token: 0x04000C71 RID: 3185
		private static readonly IntPtr NativeFieldInfoPtr_s_decimalHelpersHiHi;

		// Token: 0x04000C72 RID: 3186
		private static readonly IntPtr NativeFieldInfoPtr_s_rgCLenFromPrec;

		// Token: 0x04000C73 RID: 3187
		private static readonly IntPtr NativeFieldInfoPtr_s_ulT1;

		// Token: 0x04000C74 RID: 3188
		private static readonly IntPtr NativeFieldInfoPtr_s_ulT2;

		// Token: 0x04000C75 RID: 3189
		private static readonly IntPtr NativeFieldInfoPtr_s_ulT3;

		// Token: 0x04000C76 RID: 3190
		private static readonly IntPtr NativeFieldInfoPtr_s_ulT4;

		// Token: 0x04000C77 RID: 3191
		private static readonly IntPtr NativeFieldInfoPtr_s_ulT5;

		// Token: 0x04000C78 RID: 3192
		private static readonly IntPtr NativeFieldInfoPtr_s_ulT6;

		// Token: 0x04000C79 RID: 3193
		private static readonly IntPtr NativeFieldInfoPtr_s_ulT7;

		// Token: 0x04000C7A RID: 3194
		private static readonly IntPtr NativeFieldInfoPtr_s_ulT8;

		// Token: 0x04000C7B RID: 3195
		private static readonly IntPtr NativeFieldInfoPtr_s_ulT9;

		// Token: 0x04000C7C RID: 3196
		private static readonly IntPtr NativeFieldInfoPtr_s_dwlT10;

		// Token: 0x04000C7D RID: 3197
		private static readonly IntPtr NativeFieldInfoPtr_s_dwlT11;

		// Token: 0x04000C7E RID: 3198
		private static readonly IntPtr NativeFieldInfoPtr_s_dwlT12;

		// Token: 0x04000C7F RID: 3199
		private static readonly IntPtr NativeFieldInfoPtr_s_dwlT13;

		// Token: 0x04000C80 RID: 3200
		private static readonly IntPtr NativeFieldInfoPtr_s_dwlT14;

		// Token: 0x04000C81 RID: 3201
		private static readonly IntPtr NativeFieldInfoPtr_s_dwlT15;

		// Token: 0x04000C82 RID: 3202
		private static readonly IntPtr NativeFieldInfoPtr_s_dwlT16;

		// Token: 0x04000C83 RID: 3203
		private static readonly IntPtr NativeFieldInfoPtr_s_dwlT17;

		// Token: 0x04000C84 RID: 3204
		private static readonly IntPtr NativeFieldInfoPtr_s_dwlT18;

		// Token: 0x04000C85 RID: 3205
		private static readonly IntPtr NativeFieldInfoPtr_s_dwlT19;

		// Token: 0x04000C86 RID: 3206
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04000C87 RID: 3207
		private static readonly IntPtr NativeFieldInfoPtr_MinValue;

		// Token: 0x04000C88 RID: 3208
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x04000C89 RID: 3209
		private static readonly IntPtr NativeMethodInfoPtr_CalculatePrecision_Private_Byte_0;

		// Token: 0x04000C8A RID: 3210
		private static readonly IntPtr NativeMethodInfoPtr_VerifyPrecision_Private_Boolean_Byte_0;

		// Token: 0x04000C8B RID: 3211
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_0;

		// Token: 0x04000C8C RID: 3212
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Decimal_0;

		// Token: 0x04000C8D RID: 3213
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000C8E RID: 3214
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

		// Token: 0x04000C8F RID: 3215
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_UInt32_Byte_Byte_Byte_Boolean_0;

		// Token: 0x04000C90 RID: 3216
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000C91 RID: 3217
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Decimal_0;

		// Token: 0x04000C92 RID: 3218
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPositive_Public_get_Boolean_0;

		// Token: 0x04000C93 RID: 3219
		private static readonly IntPtr NativeMethodInfoPtr_SetPositive_Private_Void_0;

		// Token: 0x04000C94 RID: 3220
		private static readonly IntPtr NativeMethodInfoPtr_SetSignBit_Private_Void_Boolean_0;

		// Token: 0x04000C95 RID: 3221
		private static readonly IntPtr NativeMethodInfoPtr_get_Scale_Public_get_Byte_0;

		// Token: 0x04000C96 RID: 3222
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000C97 RID: 3223
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000C98 RID: 3224
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_SqlDecimal_String_0;

		// Token: 0x04000C99 RID: 3225
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Double_0;

		// Token: 0x04000C9A RID: 3226
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Private_Decimal_0;

		// Token: 0x04000C9B RID: 3227
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_Decimal_0;

		// Token: 0x04000C9C RID: 3228
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_Int64_0;

		// Token: 0x04000C9D RID: 3229
		private static readonly IntPtr NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlDecimal_SqlDecimal_0;

		// Token: 0x04000C9E RID: 3230
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0;

		// Token: 0x04000C9F RID: 3231
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0;

		// Token: 0x04000CA0 RID: 3232
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0;

		// Token: 0x04000CA1 RID: 3233
		private static readonly IntPtr NativeMethodInfoPtr_op_Division_Public_Static_SqlDecimal_SqlDecimal_SqlDecimal_0;

		// Token: 0x04000CA2 RID: 3234
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlByte_0;

		// Token: 0x04000CA3 RID: 3235
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlInt16_0;

		// Token: 0x04000CA4 RID: 3236
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlInt32_0;

		// Token: 0x04000CA5 RID: 3237
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlInt64_0;

		// Token: 0x04000CA6 RID: 3238
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDecimal_SqlMoney_0;

		// Token: 0x04000CA7 RID: 3239
		private static readonly IntPtr NativeMethodInfoPtr_ZeroToMaxLen_Private_Static_Void_Il2CppStructArray_1_UInt32_Int32_0;

		// Token: 0x04000CA8 RID: 3240
		private static readonly IntPtr NativeMethodInfoPtr_FZero_Private_Boolean_0;

		// Token: 0x04000CA9 RID: 3241
		private static readonly IntPtr NativeMethodInfoPtr_FGt10_38_Private_Boolean_0;

		// Token: 0x04000CAA RID: 3242
		private static readonly IntPtr NativeMethodInfoPtr_FGt10_38_Private_Boolean_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000CAB RID: 3243
		private static readonly IntPtr NativeMethodInfoPtr_BGetPrecUI4_Private_Static_Byte_UInt32_0;

		// Token: 0x04000CAC RID: 3244
		private static readonly IntPtr NativeMethodInfoPtr_BGetPrecUI8_Private_Static_Byte_UInt64_0;

		// Token: 0x04000CAD RID: 3245
		private static readonly IntPtr NativeMethodInfoPtr_AddULong_Private_Void_UInt32_0;

		// Token: 0x04000CAE RID: 3246
		private static readonly IntPtr NativeMethodInfoPtr_MultByULong_Private_Void_UInt32_0;

		// Token: 0x04000CAF RID: 3247
		private static readonly IntPtr NativeMethodInfoPtr_DivByULong_Private_UInt32_UInt32_0;

		// Token: 0x04000CB0 RID: 3248
		private static readonly IntPtr NativeMethodInfoPtr_AdjustScale_Internal_Void_Int32_Boolean_0;

		// Token: 0x04000CB1 RID: 3249
		private static readonly IntPtr NativeMethodInfoPtr_LAbsCmp_Private_Int32_SqlDecimal_0;

		// Token: 0x04000CB2 RID: 3250
		private static readonly IntPtr NativeMethodInfoPtr_MpMove_Private_Static_Void_Il2CppStructArray_1_UInt32_Int32_Il2CppStructArray_1_UInt32_byref_Int32_0;

		// Token: 0x04000CB3 RID: 3251
		private static readonly IntPtr NativeMethodInfoPtr_MpSet_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_0;

		// Token: 0x04000CB4 RID: 3252
		private static readonly IntPtr NativeMethodInfoPtr_MpNormalize_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_0;

		// Token: 0x04000CB5 RID: 3253
		private static readonly IntPtr NativeMethodInfoPtr_MpMul1_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_0;

		// Token: 0x04000CB6 RID: 3254
		private static readonly IntPtr NativeMethodInfoPtr_MpDiv1_Private_Static_Void_Il2CppStructArray_1_UInt32_byref_Int32_UInt32_byref_UInt32_0;

		// Token: 0x04000CB7 RID: 3255
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Static_UInt64_UInt32_UInt32_PDM_0;

		// Token: 0x04000CB8 RID: 3256
		private static readonly IntPtr NativeMethodInfoPtr_HI_Private_Static_UInt32_UInt64_0;

		// Token: 0x04000CB9 RID: 3257
		private static readonly IntPtr NativeMethodInfoPtr_LO_Private_Static_UInt32_UInt64_0;

		// Token: 0x04000CBA RID: 3258
		private static readonly IntPtr NativeMethodInfoPtr_MpDiv_Private_Static_Void_Il2CppStructArray_1_UInt32_Int32_Il2CppStructArray_1_UInt32_Int32_Il2CppStructArray_1_UInt32_byref_Int32_Il2CppStructArray_1_UInt32_byref_Int32_0;

		// Token: 0x04000CBB RID: 3259
		private static readonly IntPtr NativeMethodInfoPtr_CompareNm_Private_EComparison_SqlDecimal_0;

		// Token: 0x04000CBC RID: 3260
		private static readonly IntPtr NativeMethodInfoPtr_CheckValidPrecScale_Private_Static_Void_Byte_Byte_0;

		// Token: 0x04000CBD RID: 3261
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0;

		// Token: 0x04000CBE RID: 3262
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0;

		// Token: 0x04000CBF RID: 3263
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0;

		// Token: 0x04000CC0 RID: 3264
		private static readonly IntPtr NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0;

		// Token: 0x04000CC1 RID: 3265
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlDecimal_SqlDecimal_0;

		// Token: 0x04000CC2 RID: 3266
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0;

		// Token: 0x04000CC3 RID: 3267
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlInt64_Public_SqlInt64_0;

		// Token: 0x04000CC4 RID: 3268
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlMoney_Public_SqlMoney_0;

		// Token: 0x04000CC5 RID: 3269
		private static readonly IntPtr NativeMethodInfoPtr_ChFromDigit_Private_Static_Char_UInt32_0;

		// Token: 0x04000CC6 RID: 3270
		private static readonly IntPtr NativeMethodInfoPtr_StoreFromWorkingArray_Private_Void_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000CC7 RID: 3271
		private static readonly IntPtr NativeMethodInfoPtr_SetToZero_Private_Void_0;

		// Token: 0x04000CC8 RID: 3272
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000CC9 RID: 3273
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Int32_SqlDecimal_0;

		// Token: 0x04000CCA RID: 3274
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000CCB RID: 3275
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000CCC RID: 3276
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000CCD RID: 3277
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000CCE RID: 3278
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000CCF RID: 3279
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0;

		// Token: 0x04000CD0 RID: 3280
		[FieldOffset(0)]
		public byte _bStatus;

		// Token: 0x04000CD1 RID: 3281
		[FieldOffset(1)]
		public byte _bLen;

		// Token: 0x04000CD2 RID: 3282
		[FieldOffset(2)]
		public byte _bPrec;

		// Token: 0x04000CD3 RID: 3283
		[FieldOffset(3)]
		public byte _bScale;

		// Token: 0x04000CD4 RID: 3284
		[FieldOffset(4)]
		public uint _data1;

		// Token: 0x04000CD5 RID: 3285
		[FieldOffset(8)]
		public uint _data2;

		// Token: 0x04000CD6 RID: 3286
		[FieldOffset(12)]
		public uint _data3;

		// Token: 0x04000CD7 RID: 3287
		[FieldOffset(16)]
		public uint _data4;
	}
}
