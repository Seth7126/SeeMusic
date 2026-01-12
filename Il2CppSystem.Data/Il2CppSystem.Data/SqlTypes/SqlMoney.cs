using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000B6 RID: 182
	[Serializable]
	[StructLayout(2)]
	public struct SqlMoney
	{
		// Token: 0x06001071 RID: 4209 RVA: 0x0005DD08 File Offset: 0x0005BF08
		[CallerCount(0)]
		public unsafe SqlMoney(bool fNull)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0005DD50 File Offset: 0x0005BF50
		[CallerCount(37)]
		[CachedScanResults(RefRangeStart = 709566, RefRangeEnd = 709603, XrefRangeStart = 709566, XrefRangeEnd = 709603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlMoney(long value, int ignored)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignored;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr__ctor_Internal_Void_Int64_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x0005DDA8 File Offset: 0x0005BFA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709932, XrefRangeEnd = 709936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlMoney(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x0005DDF0 File Offset: 0x0005BFF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709936, XrefRangeEnd = 709944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlMoney(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x0005DE38 File Offset: 0x0005C038
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 709957, RefRangeEnd = 709962, XrefRangeStart = 709944, XrefRangeEnd = 709957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlMoney(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr__ctor_Public_Void_Decimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x0005DE80 File Offset: 0x0005C080
		public unsafe bool IsNull
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 706480, RefRangeEnd = 706496, XrefRangeStart = 706480, XrefRangeEnd = 706496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x0005DEC4 File Offset: 0x0005C0C4
		public unsafe Decimal Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709962, XrefRangeEnd = 709966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_get_Value_Public_get_Decimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x0005DF08 File Offset: 0x0005C108
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 709973, RefRangeEnd = 709983, XrefRangeStart = 709966, XrefRangeEnd = 709973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal ToDecimal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_ToDecimal_Public_Decimal_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x0005DF4C File Offset: 0x0005C14C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709983, XrefRangeEnd = 709991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double ToDouble()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_ToDouble_Public_Double_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x0005DF90 File Offset: 0x0005C190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709991, XrefRangeEnd = 709992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlMoney(Decimal x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x0005DFE4 File Offset: 0x0005C1E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 709994, RefRangeEnd = 709996, XrefRangeStart = 709992, XrefRangeEnd = 709994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlMoney(long x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x0005E038 File Offset: 0x0005C238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709996, XrefRangeEnd = 710008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x0005E074 File Offset: 0x0005C274
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710014, RefRangeEnd = 710015, XrefRangeStart = 710008, XrefRangeEnd = 710014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlMoney operator -(SqlMoney x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlMoney_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x0005E0C8 File Offset: 0x0005C2C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710015, XrefRangeEnd = 710025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlMoney operator +(SqlMoney x, SqlMoney y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Addition_Public_Static_SqlMoney_SqlMoney_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x0005E130 File Offset: 0x0005C330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710025, XrefRangeEnd = 710036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlMoney operator -(SqlMoney x, SqlMoney y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlMoney_SqlMoney_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x0005E198 File Offset: 0x0005C398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710036, XrefRangeEnd = 710053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlMoney operator *(SqlMoney x, SqlMoney y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlMoney_SqlMoney_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x0005E200 File Offset: 0x0005C400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710053, XrefRangeEnd = 710070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlMoney operator /(SqlMoney x, SqlMoney y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Division_Public_Static_SqlMoney_SqlMoney_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x0005E268 File Offset: 0x0005C468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710070, XrefRangeEnd = 710078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlMoney(SqlByte x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x0005E2BC File Offset: 0x0005C4BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710078, XrefRangeEnd = 710086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlMoney(SqlInt16 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x0005E310 File Offset: 0x0005C510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710086, XrefRangeEnd = 710094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlMoney(SqlInt32 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x0005E364 File Offset: 0x0005C564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710094, XrefRangeEnd = 710102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlMoney(SqlInt64 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x0005E3B8 File Offset: 0x0005C5B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710102, XrefRangeEnd = 710113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator SqlMoney(SqlDecimal x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Explicit_Public_Static_SqlMoney_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x0005E40C File Offset: 0x0005C60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710113, XrefRangeEnd = 710119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator ==(SqlMoney x, SqlMoney y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x0005E474 File Offset: 0x0005C674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710119, XrefRangeEnd = 710125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator <(SqlMoney x, SqlMoney y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x0005E4DC File Offset: 0x0005C6DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710125, XrefRangeEnd = 710131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator >(SqlMoney x, SqlMoney y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x0005E544 File Offset: 0x0005C744
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710140, RefRangeEnd = 710141, XrefRangeStart = 710131, XrefRangeEnd = 710140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean LessThan(SqlMoney x, SqlMoney y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x0005E5AC File Offset: 0x0005C7AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710150, RefRangeEnd = 710151, XrefRangeStart = 710141, XrefRangeEnd = 710150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean GreaterThan(SqlMoney x, SqlMoney y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x0005E614 File Offset: 0x0005C814
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 710173, RefRangeEnd = 710176, XrefRangeStart = 710151, XrefRangeEnd = 710173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDouble ToSqlDouble()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x0005E658 File Offset: 0x0005C858
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710191, RefRangeEnd = 710192, XrefRangeStart = 710176, XrefRangeEnd = 710191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDecimal ToSqlDecimal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_ToSqlDecimal_Public_SqlDecimal_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x0005E69C File Offset: 0x0005C89C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710192, XrefRangeEnd = 710198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x0005E6F4 File Offset: 0x0005C8F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 710238, RefRangeEnd = 710242, XrefRangeStart = 710198, XrefRangeEnd = 710238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(SqlMoney value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlMoney_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x0005E748 File Offset: 0x0005C948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710242, XrefRangeEnd = 710265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x0005E7A0 File Offset: 0x0005C9A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710265, XrefRangeEnd = 710268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x0005E7E4 File Offset: 0x0005C9E4
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x0005E82C File Offset: 0x0005CA2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710268, XrefRangeEnd = 710277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x0005E878 File Offset: 0x0005CA78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710277, XrefRangeEnd = 710296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x0005E8C4 File Offset: 0x0005CAC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710296, XrefRangeEnd = 710304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlMoney.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x0005E924 File Offset: 0x0005CB24
		// Note: this type is marked as 'beforefieldinit'.
		static SqlMoney()
		{
			Il2CppClassPointerStore<SqlMoney>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlMoney");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr);
			SqlMoney.NativeFieldInfoPtr__fNotNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, "_fNotNull");
			SqlMoney.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, "_value");
			SqlMoney.NativeFieldInfoPtr_s_iMoneyScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, "s_iMoneyScale");
			SqlMoney.NativeFieldInfoPtr_s_lTickBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, "s_lTickBase");
			SqlMoney.NativeFieldInfoPtr_s_dTickBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, "s_dTickBase");
			SqlMoney.NativeFieldInfoPtr_s_minLong = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, "s_minLong");
			SqlMoney.NativeFieldInfoPtr_s_maxLong = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, "s_maxLong");
			SqlMoney.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, "Null");
			SqlMoney.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, "Zero");
			SqlMoney.NativeFieldInfoPtr_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, "MinValue");
			SqlMoney.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, "MaxValue");
			SqlMoney.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665783);
			SqlMoney.NativeMethodInfoPtr__ctor_Internal_Void_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665784);
			SqlMoney.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665785);
			SqlMoney.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665786);
			SqlMoney.NativeMethodInfoPtr__ctor_Public_Void_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665787);
			SqlMoney.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665788);
			SqlMoney.NativeMethodInfoPtr_get_Value_Public_get_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665789);
			SqlMoney.NativeMethodInfoPtr_ToDecimal_Public_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665790);
			SqlMoney.NativeMethodInfoPtr_ToDouble_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665791);
			SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665792);
			SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665793);
			SqlMoney.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665794);
			SqlMoney.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlMoney_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665795);
			SqlMoney.NativeMethodInfoPtr_op_Addition_Public_Static_SqlMoney_SqlMoney_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665796);
			SqlMoney.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlMoney_SqlMoney_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665797);
			SqlMoney.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlMoney_SqlMoney_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665798);
			SqlMoney.NativeMethodInfoPtr_op_Division_Public_Static_SqlMoney_SqlMoney_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665799);
			SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665800);
			SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665801);
			SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665802);
			SqlMoney.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665803);
			SqlMoney.NativeMethodInfoPtr_op_Explicit_Public_Static_SqlMoney_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665804);
			SqlMoney.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665805);
			SqlMoney.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665806);
			SqlMoney.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665807);
			SqlMoney.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665808);
			SqlMoney.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665809);
			SqlMoney.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665810);
			SqlMoney.NativeMethodInfoPtr_ToSqlDecimal_Public_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665811);
			SqlMoney.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665812);
			SqlMoney.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665813);
			SqlMoney.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665814);
			SqlMoney.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665815);
			SqlMoney.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665816);
			SqlMoney.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665817);
			SqlMoney.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665818);
			SqlMoney.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, 100665819);
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x0005ED14 File Offset: 0x0005CF14
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SqlMoney>.NativeClassPtr, ref this));
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x0005ED28 File Offset: 0x0005CF28
		// (set) Token: 0x06001099 RID: 4249 RVA: 0x0005ED46 File Offset: 0x0005CF46
		public unsafe static int s_iMoneyScale
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlMoney.NativeFieldInfoPtr_s_iMoneyScale, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlMoney.NativeFieldInfoPtr_s_iMoneyScale, (void*)(&value));
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x0005ED58 File Offset: 0x0005CF58
		// (set) Token: 0x0600109B RID: 4251 RVA: 0x0005ED76 File Offset: 0x0005CF76
		public unsafe static long s_lTickBase
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(SqlMoney.NativeFieldInfoPtr_s_lTickBase, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlMoney.NativeFieldInfoPtr_s_lTickBase, (void*)(&value));
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x0600109C RID: 4252 RVA: 0x0005ED88 File Offset: 0x0005CF88
		// (set) Token: 0x0600109D RID: 4253 RVA: 0x0005EDA6 File Offset: 0x0005CFA6
		public unsafe static double s_dTickBase
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(SqlMoney.NativeFieldInfoPtr_s_dTickBase, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlMoney.NativeFieldInfoPtr_s_dTickBase, (void*)(&value));
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x0005EDB8 File Offset: 0x0005CFB8
		// (set) Token: 0x0600109F RID: 4255 RVA: 0x0005EDD6 File Offset: 0x0005CFD6
		public unsafe static long s_minLong
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(SqlMoney.NativeFieldInfoPtr_s_minLong, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlMoney.NativeFieldInfoPtr_s_minLong, (void*)(&value));
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060010A0 RID: 4256 RVA: 0x0005EDE8 File Offset: 0x0005CFE8
		// (set) Token: 0x060010A1 RID: 4257 RVA: 0x0005EE06 File Offset: 0x0005D006
		public unsafe static long s_maxLong
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(SqlMoney.NativeFieldInfoPtr_s_maxLong, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlMoney.NativeFieldInfoPtr_s_maxLong, (void*)(&value));
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x0005EE18 File Offset: 0x0005D018
		// (set) Token: 0x060010A3 RID: 4259 RVA: 0x0005EE36 File Offset: 0x0005D036
		public unsafe static SqlMoney Null
		{
			get
			{
				SqlMoney sqlMoney;
				IL2CPP.il2cpp_field_static_get_value(SqlMoney.NativeFieldInfoPtr_Null, (void*)(&sqlMoney));
				return sqlMoney;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlMoney.NativeFieldInfoPtr_Null, (void*)(&value));
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x060010A4 RID: 4260 RVA: 0x0005EE48 File Offset: 0x0005D048
		// (set) Token: 0x060010A5 RID: 4261 RVA: 0x0005EE66 File Offset: 0x0005D066
		public unsafe static SqlMoney Zero
		{
			get
			{
				SqlMoney sqlMoney;
				IL2CPP.il2cpp_field_static_get_value(SqlMoney.NativeFieldInfoPtr_Zero, (void*)(&sqlMoney));
				return sqlMoney;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlMoney.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x060010A6 RID: 4262 RVA: 0x0005EE78 File Offset: 0x0005D078
		// (set) Token: 0x060010A7 RID: 4263 RVA: 0x0005EE96 File Offset: 0x0005D096
		public unsafe static SqlMoney MinValue
		{
			get
			{
				SqlMoney sqlMoney;
				IL2CPP.il2cpp_field_static_get_value(SqlMoney.NativeFieldInfoPtr_MinValue, (void*)(&sqlMoney));
				return sqlMoney;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlMoney.NativeFieldInfoPtr_MinValue, (void*)(&value));
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x060010A8 RID: 4264 RVA: 0x0005EEA8 File Offset: 0x0005D0A8
		// (set) Token: 0x060010A9 RID: 4265 RVA: 0x0005EEC6 File Offset: 0x0005D0C6
		public unsafe static SqlMoney MaxValue
		{
			get
			{
				SqlMoney sqlMoney;
				IL2CPP.il2cpp_field_static_get_value(SqlMoney.NativeFieldInfoPtr_MaxValue, (void*)(&sqlMoney));
				return sqlMoney;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlMoney.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x04000D90 RID: 3472
		private static readonly IntPtr NativeFieldInfoPtr__fNotNull;

		// Token: 0x04000D91 RID: 3473
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x04000D92 RID: 3474
		private static readonly IntPtr NativeFieldInfoPtr_s_iMoneyScale;

		// Token: 0x04000D93 RID: 3475
		private static readonly IntPtr NativeFieldInfoPtr_s_lTickBase;

		// Token: 0x04000D94 RID: 3476
		private static readonly IntPtr NativeFieldInfoPtr_s_dTickBase;

		// Token: 0x04000D95 RID: 3477
		private static readonly IntPtr NativeFieldInfoPtr_s_minLong;

		// Token: 0x04000D96 RID: 3478
		private static readonly IntPtr NativeFieldInfoPtr_s_maxLong;

		// Token: 0x04000D97 RID: 3479
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04000D98 RID: 3480
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x04000D99 RID: 3481
		private static readonly IntPtr NativeFieldInfoPtr_MinValue;

		// Token: 0x04000D9A RID: 3482
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x04000D9B RID: 3483
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_0;

		// Token: 0x04000D9C RID: 3484
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int64_Int32_0;

		// Token: 0x04000D9D RID: 3485
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000D9E RID: 3486
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

		// Token: 0x04000D9F RID: 3487
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Decimal_0;

		// Token: 0x04000DA0 RID: 3488
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000DA1 RID: 3489
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Decimal_0;

		// Token: 0x04000DA2 RID: 3490
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Decimal_0;

		// Token: 0x04000DA3 RID: 3491
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Double_0;

		// Token: 0x04000DA4 RID: 3492
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_Decimal_0;

		// Token: 0x04000DA5 RID: 3493
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_Int64_0;

		// Token: 0x04000DA6 RID: 3494
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000DA7 RID: 3495
		private static readonly IntPtr NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlMoney_SqlMoney_0;

		// Token: 0x04000DA8 RID: 3496
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_SqlMoney_SqlMoney_SqlMoney_0;

		// Token: 0x04000DA9 RID: 3497
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlMoney_SqlMoney_SqlMoney_0;

		// Token: 0x04000DAA RID: 3498
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_SqlMoney_SqlMoney_SqlMoney_0;

		// Token: 0x04000DAB RID: 3499
		private static readonly IntPtr NativeMethodInfoPtr_op_Division_Public_Static_SqlMoney_SqlMoney_SqlMoney_0;

		// Token: 0x04000DAC RID: 3500
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlByte_0;

		// Token: 0x04000DAD RID: 3501
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlInt16_0;

		// Token: 0x04000DAE RID: 3502
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlInt32_0;

		// Token: 0x04000DAF RID: 3503
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlMoney_SqlInt64_0;

		// Token: 0x04000DB0 RID: 3504
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_SqlMoney_SqlDecimal_0;

		// Token: 0x04000DB1 RID: 3505
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0;

		// Token: 0x04000DB2 RID: 3506
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0;

		// Token: 0x04000DB3 RID: 3507
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0;

		// Token: 0x04000DB4 RID: 3508
		private static readonly IntPtr NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0;

		// Token: 0x04000DB5 RID: 3509
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlMoney_SqlMoney_0;

		// Token: 0x04000DB6 RID: 3510
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0;

		// Token: 0x04000DB7 RID: 3511
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlDecimal_Public_SqlDecimal_0;

		// Token: 0x04000DB8 RID: 3512
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000DB9 RID: 3513
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Int32_SqlMoney_0;

		// Token: 0x04000DBA RID: 3514
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000DBB RID: 3515
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000DBC RID: 3516
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000DBD RID: 3517
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000DBE RID: 3518
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000DBF RID: 3519
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0;

		// Token: 0x04000DC0 RID: 3520
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool _fNotNull;

		// Token: 0x04000DC1 RID: 3521
		[FieldOffset(8)]
		public long _value;
	}
}
