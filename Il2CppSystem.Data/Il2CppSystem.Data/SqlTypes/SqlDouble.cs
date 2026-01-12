using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000B1 RID: 177
	[Serializable]
	[StructLayout(2)]
	public struct SqlDouble
	{
		// Token: 0x06000FA5 RID: 4005 RVA: 0x000597E0 File Offset: 0x000579E0
		[CallerCount(0)]
		public unsafe SqlDouble(bool fNull)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00059828 File Offset: 0x00057A28
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 708393, RefRangeEnd = 708400, XrefRangeStart = 708390, XrefRangeEnd = 708393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDouble(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr__ctor_Public_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x00059870 File Offset: 0x00057A70
		public unsafe bool IsNull
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 706480, RefRangeEnd = 706496, XrefRangeStart = 706480, XrefRangeEnd = 706496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x000598B4 File Offset: 0x00057AB4
		public unsafe double Value
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 708400, RefRangeEnd = 708408, XrefRangeStart = 708400, XrefRangeEnd = 708400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_get_Value_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x000598F8 File Offset: 0x00057AF8
		[CallerCount(79)]
		[CachedScanResults(RefRangeStart = 708409, RefRangeEnd = 708488, XrefRangeStart = 708408, XrefRangeEnd = 708409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDouble(double x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0005994C File Offset: 0x00057B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708488, XrefRangeEnd = 708493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x00059988 File Offset: 0x00057B88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708499, RefRangeEnd = 708500, XrefRangeStart = 708493, XrefRangeEnd = 708499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDouble operator -(SqlDouble x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlDouble_SqlDouble_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x000599DC File Offset: 0x00057BDC
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 708508, RefRangeEnd = 708527, XrefRangeStart = 708500, XrefRangeEnd = 708508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDouble operator +(SqlDouble x, SqlDouble y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Addition_Public_Static_SqlDouble_SqlDouble_SqlDouble_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x00059A44 File Offset: 0x00057C44
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 708535, RefRangeEnd = 708543, XrefRangeStart = 708527, XrefRangeEnd = 708535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDouble operator -(SqlDouble x, SqlDouble y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlDouble_SqlDouble_SqlDouble_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x00059AAC File Offset: 0x00057CAC
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 708551, RefRangeEnd = 708583, XrefRangeStart = 708543, XrefRangeEnd = 708551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDouble operator *(SqlDouble x, SqlDouble y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlDouble_SqlDouble_SqlDouble_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00059B14 File Offset: 0x00057D14
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 708591, RefRangeEnd = 708609, XrefRangeStart = 708583, XrefRangeEnd = 708591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDouble operator /(SqlDouble x, SqlDouble y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Division_Public_Static_SqlDouble_SqlDouble_SqlDouble_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00059B7C File Offset: 0x00057D7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708609, XrefRangeEnd = 708617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDouble(SqlByte x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00059BD0 File Offset: 0x00057DD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708617, XrefRangeEnd = 708625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDouble(SqlInt16 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x00059C24 File Offset: 0x00057E24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708625, XrefRangeEnd = 708633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDouble(SqlInt32 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x00059C78 File Offset: 0x00057E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708633, XrefRangeEnd = 708641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDouble(SqlInt64 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x00059CCC File Offset: 0x00057ECC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708649, RefRangeEnd = 708650, XrefRangeStart = 708641, XrefRangeEnd = 708649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDouble(SqlSingle x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlSingle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x00059D20 File Offset: 0x00057F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708650, XrefRangeEnd = 708658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDouble(SqlMoney x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x00059D74 File Offset: 0x00057F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708658, XrefRangeEnd = 708670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDouble(SqlDecimal x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x00059DC8 File Offset: 0x00057FC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708670, XrefRangeEnd = 708676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator ==(SqlDouble x, SqlDouble y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x00059E30 File Offset: 0x00058030
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 708682, RefRangeEnd = 708698, XrefRangeStart = 708676, XrefRangeEnd = 708682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator <(SqlDouble x, SqlDouble y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x00059E98 File Offset: 0x00058098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708698, XrefRangeEnd = 708704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator >(SqlDouble x, SqlDouble y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x00059F00 File Offset: 0x00058100
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708713, RefRangeEnd = 708714, XrefRangeStart = 708704, XrefRangeEnd = 708713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean LessThan(SqlDouble x, SqlDouble y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x00059F68 File Offset: 0x00058168
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708723, RefRangeEnd = 708724, XrefRangeStart = 708714, XrefRangeEnd = 708723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean GreaterThan(SqlDouble x, SqlDouble y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x00059FD0 File Offset: 0x000581D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 708728, RefRangeEnd = 708729, XrefRangeStart = 708724, XrefRangeEnd = 708728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlSingle ToSqlSingle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_ToSqlSingle_Public_SqlSingle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x0005A014 File Offset: 0x00058214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708729, XrefRangeEnd = 708735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0005A06C File Offset: 0x0005826C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 708775, RefRangeEnd = 708779, XrefRangeStart = 708735, XrefRangeEnd = 708775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(SqlDouble value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlDouble_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0005A0C0 File Offset: 0x000582C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708779, XrefRangeEnd = 708802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x0005A118 File Offset: 0x00058318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708802, XrefRangeEnd = 708806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0005A15C File Offset: 0x0005835C
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0005A1A4 File Offset: 0x000583A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708806, XrefRangeEnd = 708814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0005A1F0 File Offset: 0x000583F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708814, XrefRangeEnd = 708830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0005A23C File Offset: 0x0005843C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 708830, XrefRangeEnd = 708838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDouble.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0005A29C File Offset: 0x0005849C
		// Note: this type is marked as 'beforefieldinit'.
		static SqlDouble()
		{
			Il2CppClassPointerStore<SqlDouble>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlDouble");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr);
			SqlDouble.NativeFieldInfoPtr_m_fNotNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, "m_fNotNull");
			SqlDouble.NativeFieldInfoPtr_m_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, "m_value");
			SqlDouble.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, "Null");
			SqlDouble.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, "Zero");
			SqlDouble.NativeFieldInfoPtr_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, "MinValue");
			SqlDouble.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, "MaxValue");
			SqlDouble.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665635);
			SqlDouble.NativeMethodInfoPtr__ctor_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665636);
			SqlDouble.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665637);
			SqlDouble.NativeMethodInfoPtr_get_Value_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665638);
			SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665639);
			SqlDouble.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665640);
			SqlDouble.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlDouble_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665641);
			SqlDouble.NativeMethodInfoPtr_op_Addition_Public_Static_SqlDouble_SqlDouble_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665642);
			SqlDouble.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlDouble_SqlDouble_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665643);
			SqlDouble.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlDouble_SqlDouble_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665644);
			SqlDouble.NativeMethodInfoPtr_op_Division_Public_Static_SqlDouble_SqlDouble_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665645);
			SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665646);
			SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665647);
			SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665648);
			SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665649);
			SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665650);
			SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665651);
			SqlDouble.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665652);
			SqlDouble.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665653);
			SqlDouble.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665654);
			SqlDouble.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665655);
			SqlDouble.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665656);
			SqlDouble.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665657);
			SqlDouble.NativeMethodInfoPtr_ToSqlSingle_Public_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665658);
			SqlDouble.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665659);
			SqlDouble.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665660);
			SqlDouble.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665661);
			SqlDouble.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665662);
			SqlDouble.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665663);
			SqlDouble.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665664);
			SqlDouble.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665665);
			SqlDouble.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, 100665666);
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0005A5C4 File Offset: 0x000587C4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SqlDouble>.NativeClassPtr, ref this));
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0005A5D8 File Offset: 0x000587D8
		// (set) Token: 0x06000FC8 RID: 4040 RVA: 0x0005A5F6 File Offset: 0x000587F6
		public unsafe static SqlDouble Null
		{
			get
			{
				SqlDouble sqlDouble;
				IL2CPP.il2cpp_field_static_get_value(SqlDouble.NativeFieldInfoPtr_Null, (void*)(&sqlDouble));
				return sqlDouble;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDouble.NativeFieldInfoPtr_Null, (void*)(&value));
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x0005A608 File Offset: 0x00058808
		// (set) Token: 0x06000FCA RID: 4042 RVA: 0x0005A626 File Offset: 0x00058826
		public unsafe static SqlDouble Zero
		{
			get
			{
				SqlDouble sqlDouble;
				IL2CPP.il2cpp_field_static_get_value(SqlDouble.NativeFieldInfoPtr_Zero, (void*)(&sqlDouble));
				return sqlDouble;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDouble.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000FCB RID: 4043 RVA: 0x0005A638 File Offset: 0x00058838
		// (set) Token: 0x06000FCC RID: 4044 RVA: 0x0005A656 File Offset: 0x00058856
		public unsafe static SqlDouble MinValue
		{
			get
			{
				SqlDouble sqlDouble;
				IL2CPP.il2cpp_field_static_get_value(SqlDouble.NativeFieldInfoPtr_MinValue, (void*)(&sqlDouble));
				return sqlDouble;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDouble.NativeFieldInfoPtr_MinValue, (void*)(&value));
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x0005A668 File Offset: 0x00058868
		// (set) Token: 0x06000FCE RID: 4046 RVA: 0x0005A686 File Offset: 0x00058886
		public unsafe static SqlDouble MaxValue
		{
			get
			{
				SqlDouble sqlDouble;
				IL2CPP.il2cpp_field_static_get_value(SqlDouble.NativeFieldInfoPtr_MaxValue, (void*)(&sqlDouble));
				return sqlDouble;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDouble.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x04000CD8 RID: 3288
		private static readonly IntPtr NativeFieldInfoPtr_m_fNotNull;

		// Token: 0x04000CD9 RID: 3289
		private static readonly IntPtr NativeFieldInfoPtr_m_value;

		// Token: 0x04000CDA RID: 3290
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04000CDB RID: 3291
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x04000CDC RID: 3292
		private static readonly IntPtr NativeFieldInfoPtr_MinValue;

		// Token: 0x04000CDD RID: 3293
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x04000CDE RID: 3294
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_0;

		// Token: 0x04000CDF RID: 3295
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_0;

		// Token: 0x04000CE0 RID: 3296
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000CE1 RID: 3297
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Double_0;

		// Token: 0x04000CE2 RID: 3298
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_Double_0;

		// Token: 0x04000CE3 RID: 3299
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000CE4 RID: 3300
		private static readonly IntPtr NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlDouble_SqlDouble_0;

		// Token: 0x04000CE5 RID: 3301
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_SqlDouble_SqlDouble_SqlDouble_0;

		// Token: 0x04000CE6 RID: 3302
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlDouble_SqlDouble_SqlDouble_0;

		// Token: 0x04000CE7 RID: 3303
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_SqlDouble_SqlDouble_SqlDouble_0;

		// Token: 0x04000CE8 RID: 3304
		private static readonly IntPtr NativeMethodInfoPtr_op_Division_Public_Static_SqlDouble_SqlDouble_SqlDouble_0;

		// Token: 0x04000CE9 RID: 3305
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlByte_0;

		// Token: 0x04000CEA RID: 3306
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlInt16_0;

		// Token: 0x04000CEB RID: 3307
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlInt32_0;

		// Token: 0x04000CEC RID: 3308
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlInt64_0;

		// Token: 0x04000CED RID: 3309
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlSingle_0;

		// Token: 0x04000CEE RID: 3310
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlMoney_0;

		// Token: 0x04000CEF RID: 3311
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDouble_SqlDecimal_0;

		// Token: 0x04000CF0 RID: 3312
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0;

		// Token: 0x04000CF1 RID: 3313
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0;

		// Token: 0x04000CF2 RID: 3314
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0;

		// Token: 0x04000CF3 RID: 3315
		private static readonly IntPtr NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0;

		// Token: 0x04000CF4 RID: 3316
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlDouble_SqlDouble_0;

		// Token: 0x04000CF5 RID: 3317
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlSingle_Public_SqlSingle_0;

		// Token: 0x04000CF6 RID: 3318
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000CF7 RID: 3319
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Int32_SqlDouble_0;

		// Token: 0x04000CF8 RID: 3320
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000CF9 RID: 3321
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000CFA RID: 3322
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000CFB RID: 3323
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000CFC RID: 3324
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000CFD RID: 3325
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0;

		// Token: 0x04000CFE RID: 3326
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool m_fNotNull;

		// Token: 0x04000CFF RID: 3327
		[FieldOffset(8)]
		public double m_value;
	}
}
