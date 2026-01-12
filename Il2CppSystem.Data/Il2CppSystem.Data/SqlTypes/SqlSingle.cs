using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000B7 RID: 183
	[Serializable]
	[StructLayout(2)]
	public struct SqlSingle
	{
		// Token: 0x060010AA RID: 4266 RVA: 0x0005EED8 File Offset: 0x0005D0D8
		[CallerCount(0)]
		public unsafe SqlSingle(bool fNull)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x0005EF20 File Offset: 0x0005D120
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 710307, RefRangeEnd = 710317, XrefRangeStart = 710304, XrefRangeEnd = 710307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlSingle(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr__ctor_Public_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x0005EF68 File Offset: 0x0005D168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710317, XrefRangeEnd = 710321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlSingle(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr__ctor_Public_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x0005EFB0 File Offset: 0x0005D1B0
		public unsafe bool IsNull
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 706480, RefRangeEnd = 706496, XrefRangeStart = 706480, XrefRangeEnd = 706496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x0005EFF4 File Offset: 0x0005D1F4
		public unsafe float Value
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_get_Value_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x0005F038 File Offset: 0x0005D238
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 710322, RefRangeEnd = 710324, XrefRangeStart = 710321, XrefRangeEnd = 710322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlSingle(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0005F08C File Offset: 0x0005D28C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710324, XrefRangeEnd = 710337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0005F0C8 File Offset: 0x0005D2C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710343, RefRangeEnd = 710344, XrefRangeStart = 710337, XrefRangeEnd = 710343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlSingle operator -(SqlSingle x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlSingle_SqlSingle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0005F11C File Offset: 0x0005D31C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710352, RefRangeEnd = 710353, XrefRangeStart = 710344, XrefRangeEnd = 710352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlSingle operator +(SqlSingle x, SqlSingle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Addition_Public_Static_SqlSingle_SqlSingle_SqlSingle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0005F184 File Offset: 0x0005D384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710353, XrefRangeEnd = 710361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlSingle operator -(SqlSingle x, SqlSingle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlSingle_SqlSingle_SqlSingle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0005F1EC File Offset: 0x0005D3EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710361, XrefRangeEnd = 710369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlSingle operator *(SqlSingle x, SqlSingle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlSingle_SqlSingle_SqlSingle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0005F254 File Offset: 0x0005D454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710369, XrefRangeEnd = 710377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlSingle operator /(SqlSingle x, SqlSingle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Division_Public_Static_SqlSingle_SqlSingle_SqlSingle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0005F2BC File Offset: 0x0005D4BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710377, XrefRangeEnd = 710385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlSingle(SqlByte x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0005F310 File Offset: 0x0005D510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710385, XrefRangeEnd = 710393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlSingle(SqlInt16 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0005F364 File Offset: 0x0005D564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710393, XrefRangeEnd = 710401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlSingle(SqlInt32 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0005F3B8 File Offset: 0x0005D5B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710401, XrefRangeEnd = 710409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlSingle(SqlInt64 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0005F40C File Offset: 0x0005D60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710409, XrefRangeEnd = 710417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlSingle(SqlMoney x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlMoney_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0005F460 File Offset: 0x0005D660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710417, XrefRangeEnd = 710425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlSingle(SqlDecimal x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlDecimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0005F4B4 File Offset: 0x0005D6B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710433, RefRangeEnd = 710434, XrefRangeStart = 710425, XrefRangeEnd = 710433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator SqlSingle(SqlDouble x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Explicit_Public_Static_SqlSingle_SqlDouble_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x0005F508 File Offset: 0x0005D708
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710434, XrefRangeEnd = 710441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator ==(SqlSingle x, SqlSingle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x0005F570 File Offset: 0x0005D770
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 710448, RefRangeEnd = 710450, XrefRangeStart = 710441, XrefRangeEnd = 710448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator <(SqlSingle x, SqlSingle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0005F5D8 File Offset: 0x0005D7D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 710457, RefRangeEnd = 710459, XrefRangeStart = 710450, XrefRangeEnd = 710457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator >(SqlSingle x, SqlSingle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0005F640 File Offset: 0x0005D840
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710463, RefRangeEnd = 710464, XrefRangeStart = 710459, XrefRangeEnd = 710463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean LessThan(SqlSingle x, SqlSingle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0005F6A8 File Offset: 0x0005D8A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710468, RefRangeEnd = 710469, XrefRangeStart = 710464, XrefRangeEnd = 710468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean GreaterThan(SqlSingle x, SqlSingle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0005F710 File Offset: 0x0005D910
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 710473, RefRangeEnd = 710477, XrefRangeStart = 710469, XrefRangeEnd = 710473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDouble ToSqlDouble()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0005F754 File Offset: 0x0005D954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710477, XrefRangeEnd = 710495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x0005F7AC File Offset: 0x0005D9AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 710513, RefRangeEnd = 710517, XrefRangeStart = 710495, XrefRangeEnd = 710513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(SqlSingle value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlSingle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0005F800 File Offset: 0x0005DA00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710517, XrefRangeEnd = 710543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0005F858 File Offset: 0x0005DA58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710543, XrefRangeEnd = 710547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0005F89C File Offset: 0x0005DA9C
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0005F8E4 File Offset: 0x0005DAE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710547, XrefRangeEnd = 710555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0005F930 File Offset: 0x0005DB30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710555, XrefRangeEnd = 710571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x0005F97C File Offset: 0x0005DB7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710571, XrefRangeEnd = 710579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlSingle.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0005F9DC File Offset: 0x0005DBDC
		// Note: this type is marked as 'beforefieldinit'.
		static SqlSingle()
		{
			Il2CppClassPointerStore<SqlSingle>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlSingle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr);
			SqlSingle.NativeFieldInfoPtr__fNotNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, "_fNotNull");
			SqlSingle.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, "_value");
			SqlSingle.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, "Null");
			SqlSingle.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, "Zero");
			SqlSingle.NativeFieldInfoPtr_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, "MinValue");
			SqlSingle.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, "MaxValue");
			SqlSingle.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665821);
			SqlSingle.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665822);
			SqlSingle.NativeMethodInfoPtr__ctor_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665823);
			SqlSingle.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665824);
			SqlSingle.NativeMethodInfoPtr_get_Value_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665825);
			SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665826);
			SqlSingle.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665827);
			SqlSingle.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlSingle_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665828);
			SqlSingle.NativeMethodInfoPtr_op_Addition_Public_Static_SqlSingle_SqlSingle_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665829);
			SqlSingle.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlSingle_SqlSingle_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665830);
			SqlSingle.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlSingle_SqlSingle_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665831);
			SqlSingle.NativeMethodInfoPtr_op_Division_Public_Static_SqlSingle_SqlSingle_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665832);
			SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665833);
			SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665834);
			SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665835);
			SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665836);
			SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlMoney_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665837);
			SqlSingle.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlDecimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665838);
			SqlSingle.NativeMethodInfoPtr_op_Explicit_Public_Static_SqlSingle_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665839);
			SqlSingle.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665840);
			SqlSingle.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665841);
			SqlSingle.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665842);
			SqlSingle.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665843);
			SqlSingle.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665844);
			SqlSingle.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665845);
			SqlSingle.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665846);
			SqlSingle.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlSingle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665847);
			SqlSingle.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665848);
			SqlSingle.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665849);
			SqlSingle.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665850);
			SqlSingle.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665851);
			SqlSingle.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665852);
			SqlSingle.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, 100665853);
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x0005FD18 File Offset: 0x0005DF18
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SqlSingle>.NativeClassPtr, ref this));
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x0005FD2C File Offset: 0x0005DF2C
		// (set) Token: 0x060010CE RID: 4302 RVA: 0x0005FD4A File Offset: 0x0005DF4A
		public unsafe static SqlSingle Null
		{
			get
			{
				SqlSingle sqlSingle;
				IL2CPP.il2cpp_field_static_get_value(SqlSingle.NativeFieldInfoPtr_Null, (void*)(&sqlSingle));
				return sqlSingle;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlSingle.NativeFieldInfoPtr_Null, (void*)(&value));
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x0005FD5C File Offset: 0x0005DF5C
		// (set) Token: 0x060010D0 RID: 4304 RVA: 0x0005FD7A File Offset: 0x0005DF7A
		public unsafe static SqlSingle Zero
		{
			get
			{
				SqlSingle sqlSingle;
				IL2CPP.il2cpp_field_static_get_value(SqlSingle.NativeFieldInfoPtr_Zero, (void*)(&sqlSingle));
				return sqlSingle;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlSingle.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x0005FD8C File Offset: 0x0005DF8C
		// (set) Token: 0x060010D2 RID: 4306 RVA: 0x0005FDAA File Offset: 0x0005DFAA
		public unsafe static SqlSingle MinValue
		{
			get
			{
				SqlSingle sqlSingle;
				IL2CPP.il2cpp_field_static_get_value(SqlSingle.NativeFieldInfoPtr_MinValue, (void*)(&sqlSingle));
				return sqlSingle;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlSingle.NativeFieldInfoPtr_MinValue, (void*)(&value));
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x0005FDBC File Offset: 0x0005DFBC
		// (set) Token: 0x060010D4 RID: 4308 RVA: 0x0005FDDA File Offset: 0x0005DFDA
		public unsafe static SqlSingle MaxValue
		{
			get
			{
				SqlSingle sqlSingle;
				IL2CPP.il2cpp_field_static_get_value(SqlSingle.NativeFieldInfoPtr_MaxValue, (void*)(&sqlSingle));
				return sqlSingle;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlSingle.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x04000DC2 RID: 3522
		private static readonly IntPtr NativeFieldInfoPtr__fNotNull;

		// Token: 0x04000DC3 RID: 3523
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x04000DC4 RID: 3524
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04000DC5 RID: 3525
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x04000DC6 RID: 3526
		private static readonly IntPtr NativeFieldInfoPtr_MinValue;

		// Token: 0x04000DC7 RID: 3527
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x04000DC8 RID: 3528
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_0;

		// Token: 0x04000DC9 RID: 3529
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;

		// Token: 0x04000DCA RID: 3530
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_0;

		// Token: 0x04000DCB RID: 3531
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000DCC RID: 3532
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Single_0;

		// Token: 0x04000DCD RID: 3533
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_Single_0;

		// Token: 0x04000DCE RID: 3534
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000DCF RID: 3535
		private static readonly IntPtr NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlSingle_SqlSingle_0;

		// Token: 0x04000DD0 RID: 3536
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_SqlSingle_SqlSingle_SqlSingle_0;

		// Token: 0x04000DD1 RID: 3537
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlSingle_SqlSingle_SqlSingle_0;

		// Token: 0x04000DD2 RID: 3538
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_SqlSingle_SqlSingle_SqlSingle_0;

		// Token: 0x04000DD3 RID: 3539
		private static readonly IntPtr NativeMethodInfoPtr_op_Division_Public_Static_SqlSingle_SqlSingle_SqlSingle_0;

		// Token: 0x04000DD4 RID: 3540
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlByte_0;

		// Token: 0x04000DD5 RID: 3541
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlInt16_0;

		// Token: 0x04000DD6 RID: 3542
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlInt32_0;

		// Token: 0x04000DD7 RID: 3543
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlInt64_0;

		// Token: 0x04000DD8 RID: 3544
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlMoney_0;

		// Token: 0x04000DD9 RID: 3545
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlSingle_SqlDecimal_0;

		// Token: 0x04000DDA RID: 3546
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_SqlSingle_SqlDouble_0;

		// Token: 0x04000DDB RID: 3547
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0;

		// Token: 0x04000DDC RID: 3548
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0;

		// Token: 0x04000DDD RID: 3549
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0;

		// Token: 0x04000DDE RID: 3550
		private static readonly IntPtr NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0;

		// Token: 0x04000DDF RID: 3551
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlSingle_SqlSingle_0;

		// Token: 0x04000DE0 RID: 3552
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0;

		// Token: 0x04000DE1 RID: 3553
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000DE2 RID: 3554
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Int32_SqlSingle_0;

		// Token: 0x04000DE3 RID: 3555
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000DE4 RID: 3556
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000DE5 RID: 3557
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000DE6 RID: 3558
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000DE7 RID: 3559
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000DE8 RID: 3560
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0;

		// Token: 0x04000DE9 RID: 3561
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool _fNotNull;

		// Token: 0x04000DEA RID: 3562
		[FieldOffset(4)]
		public float _value;
	}
}
