using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000B5 RID: 181
	[Serializable]
	[StructLayout(2)]
	public struct SqlInt64
	{
		// Token: 0x06001040 RID: 4160 RVA: 0x0005CCA8 File Offset: 0x0005AEA8
		[CallerCount(0)]
		public unsafe SqlInt64(bool fNull)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x0005CCF0 File Offset: 0x0005AEF0
		[CallerCount(37)]
		[CachedScanResults(RefRangeStart = 709566, RefRangeEnd = 709603, XrefRangeStart = 709566, XrefRangeEnd = 709566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlInt64(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x0005CD38 File Offset: 0x0005AF38
		public unsafe bool IsNull
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 706480, RefRangeEnd = 706496, XrefRangeStart = 706480, XrefRangeEnd = 706496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x0005CD7C File Offset: 0x0005AF7C
		public unsafe long Value
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 709603, RefRangeEnd = 709605, XrefRangeStart = 709603, XrefRangeEnd = 709603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_get_Value_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x0005CDC0 File Offset: 0x0005AFC0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 709605, RefRangeEnd = 709617, XrefRangeStart = 709605, XrefRangeEnd = 709605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlInt64(long x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0005CE14 File Offset: 0x0005B014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709617, XrefRangeEnd = 709622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x0005CE50 File Offset: 0x0005B050
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709628, RefRangeEnd = 709629, XrefRangeStart = 709622, XrefRangeEnd = 709628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt64 operator -(SqlInt64 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlInt64_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x0005CEA4 File Offset: 0x0005B0A4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 709638, RefRangeEnd = 709645, XrefRangeStart = 709629, XrefRangeEnd = 709638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt64 operator +(SqlInt64 x, SqlInt64 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_Addition_Public_Static_SqlInt64_SqlInt64_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x0005CF0C File Offset: 0x0005B10C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709645, XrefRangeEnd = 709654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt64 operator -(SqlInt64 x, SqlInt64 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlInt64_SqlInt64_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x0005CF74 File Offset: 0x0005B174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709654, XrefRangeEnd = 709663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt64 operator *(SqlInt64 x, SqlInt64 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlInt64_SqlInt64_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x0005CFDC File Offset: 0x0005B1DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 709669, RefRangeEnd = 709672, XrefRangeStart = 709663, XrefRangeEnd = 709669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt64 operator /(SqlInt64 x, SqlInt64 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_Division_Public_Static_SqlInt64_SqlInt64_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x0005D044 File Offset: 0x0005B244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709672, XrefRangeEnd = 709678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt64 operator %(SqlInt64 x, SqlInt64 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_Modulus_Public_Static_SqlInt64_SqlInt64_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x0005D0AC File Offset: 0x0005B2AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709686, RefRangeEnd = 709687, XrefRangeStart = 709678, XrefRangeEnd = 709686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlInt64(SqlByte x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_SqlByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0005D100 File Offset: 0x0005B300
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709695, RefRangeEnd = 709696, XrefRangeStart = 709687, XrefRangeEnd = 709695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlInt64(SqlInt16 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x0005D154 File Offset: 0x0005B354
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709704, RefRangeEnd = 709705, XrefRangeStart = 709696, XrefRangeEnd = 709704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlInt64(SqlInt32 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0005D1A8 File Offset: 0x0005B3A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709719, RefRangeEnd = 709720, XrefRangeStart = 709705, XrefRangeEnd = 709719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator SqlInt64(SqlDecimal x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_Explicit_Public_Static_SqlInt64_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x0005D1FC File Offset: 0x0005B3FC
		[CallerCount(0)]
		public unsafe static bool SameSignLong(long x, long y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_SameSignLong_Private_Static_Boolean_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x0005D264 File Offset: 0x0005B464
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709720, XrefRangeEnd = 709726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator ==(SqlInt64 x, SqlInt64 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0005D2CC File Offset: 0x0005B4CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709726, XrefRangeEnd = 709732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator <(SqlInt64 x, SqlInt64 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0005D334 File Offset: 0x0005B534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709732, XrefRangeEnd = 709738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator >(SqlInt64 x, SqlInt64 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x0005D39C File Offset: 0x0005B59C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709747, RefRangeEnd = 709748, XrefRangeStart = 709738, XrefRangeEnd = 709747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean LessThan(SqlInt64 x, SqlInt64 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x0005D404 File Offset: 0x0005B604
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709757, RefRangeEnd = 709758, XrefRangeStart = 709748, XrefRangeEnd = 709757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean GreaterThan(SqlInt64 x, SqlInt64 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x0005D46C File Offset: 0x0005B66C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709773, RefRangeEnd = 709774, XrefRangeStart = 709758, XrefRangeEnd = 709773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlByte ToSqlByte()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_ToSqlByte_Public_SqlByte_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x0005D4B0 File Offset: 0x0005B6B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 709785, RefRangeEnd = 709788, XrefRangeStart = 709774, XrefRangeEnd = 709785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDouble ToSqlDouble()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0005D4F4 File Offset: 0x0005B6F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709797, RefRangeEnd = 709798, XrefRangeStart = 709788, XrefRangeEnd = 709797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlInt16 ToSqlInt16()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_ToSqlInt16_Public_SqlInt16_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0005D538 File Offset: 0x0005B738
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709807, RefRangeEnd = 709808, XrefRangeStart = 709798, XrefRangeEnd = 709807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlInt32 ToSqlInt32()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_ToSqlInt32_Public_SqlInt32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x0005D57C File Offset: 0x0005B77C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709822, RefRangeEnd = 709823, XrefRangeStart = 709808, XrefRangeEnd = 709822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDecimal ToSqlDecimal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_ToSqlDecimal_Public_SqlDecimal_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x0005D5C0 File Offset: 0x0005B7C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709823, XrefRangeEnd = 709829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x0005D618 File Offset: 0x0005B818
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 709869, RefRangeEnd = 709873, XrefRangeStart = 709829, XrefRangeEnd = 709869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(SqlInt64 value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlInt64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x0005D66C File Offset: 0x0005B86C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709873, XrefRangeEnd = 709896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x0005D6C4 File Offset: 0x0005B8C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709896, XrefRangeEnd = 709900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x0005D708 File Offset: 0x0005B908
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x0005D750 File Offset: 0x0005B950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709900, XrefRangeEnd = 709908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x0005D79C File Offset: 0x0005B99C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709908, XrefRangeEnd = 709924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x0005D7E8 File Offset: 0x0005B9E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709924, XrefRangeEnd = 709932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt64.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x0005D848 File Offset: 0x0005BA48
		// Note: this type is marked as 'beforefieldinit'.
		static SqlInt64()
		{
			Il2CppClassPointerStore<SqlInt64>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlInt64");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr);
			SqlInt64.NativeFieldInfoPtr_m_fNotNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, "m_fNotNull");
			SqlInt64.NativeFieldInfoPtr_m_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, "m_value");
			SqlInt64.NativeFieldInfoPtr_s_lLowIntMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, "s_lLowIntMask");
			SqlInt64.NativeFieldInfoPtr_s_lHighIntMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, "s_lHighIntMask");
			SqlInt64.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, "Null");
			SqlInt64.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, "Zero");
			SqlInt64.NativeFieldInfoPtr_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, "MinValue");
			SqlInt64.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, "MaxValue");
			SqlInt64.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665747);
			SqlInt64.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665748);
			SqlInt64.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665749);
			SqlInt64.NativeMethodInfoPtr_get_Value_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665750);
			SqlInt64.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665751);
			SqlInt64.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665752);
			SqlInt64.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlInt64_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665753);
			SqlInt64.NativeMethodInfoPtr_op_Addition_Public_Static_SqlInt64_SqlInt64_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665754);
			SqlInt64.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlInt64_SqlInt64_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665755);
			SqlInt64.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlInt64_SqlInt64_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665756);
			SqlInt64.NativeMethodInfoPtr_op_Division_Public_Static_SqlInt64_SqlInt64_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665757);
			SqlInt64.NativeMethodInfoPtr_op_Modulus_Public_Static_SqlInt64_SqlInt64_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665758);
			SqlInt64.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_SqlByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665759);
			SqlInt64.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665760);
			SqlInt64.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665761);
			SqlInt64.NativeMethodInfoPtr_op_Explicit_Public_Static_SqlInt64_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665762);
			SqlInt64.NativeMethodInfoPtr_SameSignLong_Private_Static_Boolean_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665763);
			SqlInt64.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665764);
			SqlInt64.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665765);
			SqlInt64.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665766);
			SqlInt64.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665767);
			SqlInt64.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665768);
			SqlInt64.NativeMethodInfoPtr_ToSqlByte_Public_SqlByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665769);
			SqlInt64.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665770);
			SqlInt64.NativeMethodInfoPtr_ToSqlInt16_Public_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665771);
			SqlInt64.NativeMethodInfoPtr_ToSqlInt32_Public_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665772);
			SqlInt64.NativeMethodInfoPtr_ToSqlDecimal_Public_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665773);
			SqlInt64.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665774);
			SqlInt64.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665775);
			SqlInt64.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665776);
			SqlInt64.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665777);
			SqlInt64.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665778);
			SqlInt64.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665779);
			SqlInt64.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665780);
			SqlInt64.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, 100665781);
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x0005DBD4 File Offset: 0x0005BDD4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SqlInt64>.NativeClassPtr, ref this));
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x0005DBE8 File Offset: 0x0005BDE8
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x0005DC06 File Offset: 0x0005BE06
		public unsafe static long s_lLowIntMask
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(SqlInt64.NativeFieldInfoPtr_s_lLowIntMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt64.NativeFieldInfoPtr_s_lLowIntMask, (void*)(&value));
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x0005DC18 File Offset: 0x0005BE18
		// (set) Token: 0x06001068 RID: 4200 RVA: 0x0005DC36 File Offset: 0x0005BE36
		public unsafe static long s_lHighIntMask
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(SqlInt64.NativeFieldInfoPtr_s_lHighIntMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt64.NativeFieldInfoPtr_s_lHighIntMask, (void*)(&value));
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x0005DC48 File Offset: 0x0005BE48
		// (set) Token: 0x0600106A RID: 4202 RVA: 0x0005DC66 File Offset: 0x0005BE66
		public unsafe static SqlInt64 Null
		{
			get
			{
				SqlInt64 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt64.NativeFieldInfoPtr_Null, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt64.NativeFieldInfoPtr_Null, (void*)(&value));
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x0005DC78 File Offset: 0x0005BE78
		// (set) Token: 0x0600106C RID: 4204 RVA: 0x0005DC96 File Offset: 0x0005BE96
		public unsafe static SqlInt64 Zero
		{
			get
			{
				SqlInt64 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt64.NativeFieldInfoPtr_Zero, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt64.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x0005DCA8 File Offset: 0x0005BEA8
		// (set) Token: 0x0600106E RID: 4206 RVA: 0x0005DCC6 File Offset: 0x0005BEC6
		public unsafe static SqlInt64 MinValue
		{
			get
			{
				SqlInt64 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt64.NativeFieldInfoPtr_MinValue, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt64.NativeFieldInfoPtr_MinValue, (void*)(&value));
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x0005DCD8 File Offset: 0x0005BED8
		// (set) Token: 0x06001070 RID: 4208 RVA: 0x0005DCF6 File Offset: 0x0005BEF6
		public unsafe static SqlInt64 MaxValue
		{
			get
			{
				SqlInt64 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt64.NativeFieldInfoPtr_MaxValue, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt64.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x04000D63 RID: 3427
		private static readonly IntPtr NativeFieldInfoPtr_m_fNotNull;

		// Token: 0x04000D64 RID: 3428
		private static readonly IntPtr NativeFieldInfoPtr_m_value;

		// Token: 0x04000D65 RID: 3429
		private static readonly IntPtr NativeFieldInfoPtr_s_lLowIntMask;

		// Token: 0x04000D66 RID: 3430
		private static readonly IntPtr NativeFieldInfoPtr_s_lHighIntMask;

		// Token: 0x04000D67 RID: 3431
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04000D68 RID: 3432
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x04000D69 RID: 3433
		private static readonly IntPtr NativeFieldInfoPtr_MinValue;

		// Token: 0x04000D6A RID: 3434
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x04000D6B RID: 3435
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_0;

		// Token: 0x04000D6C RID: 3436
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

		// Token: 0x04000D6D RID: 3437
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000D6E RID: 3438
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Int64_0;

		// Token: 0x04000D6F RID: 3439
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_Int64_0;

		// Token: 0x04000D70 RID: 3440
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000D71 RID: 3441
		private static readonly IntPtr NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlInt64_SqlInt64_0;

		// Token: 0x04000D72 RID: 3442
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_SqlInt64_SqlInt64_SqlInt64_0;

		// Token: 0x04000D73 RID: 3443
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlInt64_SqlInt64_SqlInt64_0;

		// Token: 0x04000D74 RID: 3444
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_SqlInt64_SqlInt64_SqlInt64_0;

		// Token: 0x04000D75 RID: 3445
		private static readonly IntPtr NativeMethodInfoPtr_op_Division_Public_Static_SqlInt64_SqlInt64_SqlInt64_0;

		// Token: 0x04000D76 RID: 3446
		private static readonly IntPtr NativeMethodInfoPtr_op_Modulus_Public_Static_SqlInt64_SqlInt64_SqlInt64_0;

		// Token: 0x04000D77 RID: 3447
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_SqlByte_0;

		// Token: 0x04000D78 RID: 3448
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_SqlInt16_0;

		// Token: 0x04000D79 RID: 3449
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt64_SqlInt32_0;

		// Token: 0x04000D7A RID: 3450
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_SqlInt64_SqlDecimal_0;

		// Token: 0x04000D7B RID: 3451
		private static readonly IntPtr NativeMethodInfoPtr_SameSignLong_Private_Static_Boolean_Int64_Int64_0;

		// Token: 0x04000D7C RID: 3452
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0;

		// Token: 0x04000D7D RID: 3453
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0;

		// Token: 0x04000D7E RID: 3454
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0;

		// Token: 0x04000D7F RID: 3455
		private static readonly IntPtr NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0;

		// Token: 0x04000D80 RID: 3456
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlInt64_SqlInt64_0;

		// Token: 0x04000D81 RID: 3457
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlByte_Public_SqlByte_0;

		// Token: 0x04000D82 RID: 3458
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0;

		// Token: 0x04000D83 RID: 3459
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlInt16_Public_SqlInt16_0;

		// Token: 0x04000D84 RID: 3460
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlInt32_Public_SqlInt32_0;

		// Token: 0x04000D85 RID: 3461
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlDecimal_Public_SqlDecimal_0;

		// Token: 0x04000D86 RID: 3462
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000D87 RID: 3463
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Int32_SqlInt64_0;

		// Token: 0x04000D88 RID: 3464
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000D89 RID: 3465
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000D8A RID: 3466
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000D8B RID: 3467
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000D8C RID: 3468
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000D8D RID: 3469
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0;

		// Token: 0x04000D8E RID: 3470
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool m_fNotNull;

		// Token: 0x04000D8F RID: 3471
		[FieldOffset(8)]
		public long m_value;
	}
}
