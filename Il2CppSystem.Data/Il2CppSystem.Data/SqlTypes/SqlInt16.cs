using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000B3 RID: 179
	[Serializable]
	[StructLayout(2)]
	public struct SqlInt16
	{
		// Token: 0x06000FEC RID: 4076 RVA: 0x0005B0E8 File Offset: 0x000592E8
		[CallerCount(0)]
		public unsafe SqlInt16(bool fNull)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x0005B130 File Offset: 0x00059330
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 709016, RefRangeEnd = 709024, XrefRangeStart = 709016, XrefRangeEnd = 709016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlInt16(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr__ctor_Public_Void_Int16_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x0005B178 File Offset: 0x00059378
		public unsafe bool IsNull
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 706480, RefRangeEnd = 706496, XrefRangeStart = 706480, XrefRangeEnd = 706496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x0005B1BC File Offset: 0x000593BC
		public unsafe short Value
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_get_Value_Public_get_Int16_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0005B200 File Offset: 0x00059400
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709024, RefRangeEnd = 709025, XrefRangeStart = 709024, XrefRangeEnd = 709024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlInt16(short x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt16_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0005B254 File Offset: 0x00059454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709025, XrefRangeEnd = 709030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x0005B290 File Offset: 0x00059490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709036, RefRangeEnd = 709037, XrefRangeStart = 709030, XrefRangeEnd = 709036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt16 operator -(SqlInt16 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlInt16_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x0005B2E4 File Offset: 0x000594E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709037, XrefRangeEnd = 709043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt16 operator +(SqlInt16 x, SqlInt16 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_op_Addition_Public_Static_SqlInt16_SqlInt16_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0005B34C File Offset: 0x0005954C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709043, XrefRangeEnd = 709049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt16 operator -(SqlInt16 x, SqlInt16 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlInt16_SqlInt16_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x0005B3B4 File Offset: 0x000595B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709049, XrefRangeEnd = 709059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt16 operator *(SqlInt16 x, SqlInt16 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlInt16_SqlInt16_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x0005B41C File Offset: 0x0005961C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709059, XrefRangeEnd = 709065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt16 operator /(SqlInt16 x, SqlInt16 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_op_Division_Public_Static_SqlInt16_SqlInt16_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x0005B484 File Offset: 0x00059684
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709073, RefRangeEnd = 709074, XrefRangeStart = 709065, XrefRangeEnd = 709073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlInt16(SqlByte x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt16_SqlByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x0005B4D8 File Offset: 0x000596D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709074, XrefRangeEnd = 709080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator SqlInt16(SqlInt64 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_op_Explicit_Public_Static_SqlInt16_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x0005B52C File Offset: 0x0005972C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709080, XrefRangeEnd = 709086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator ==(SqlInt16 x, SqlInt16 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x0005B594 File Offset: 0x00059794
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 709092, RefRangeEnd = 709094, XrefRangeStart = 709086, XrefRangeEnd = 709092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator <(SqlInt16 x, SqlInt16 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x0005B5FC File Offset: 0x000597FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 709100, RefRangeEnd = 709102, XrefRangeStart = 709094, XrefRangeEnd = 709100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator >(SqlInt16 x, SqlInt16 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0005B664 File Offset: 0x00059864
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709106, RefRangeEnd = 709107, XrefRangeStart = 709102, XrefRangeEnd = 709106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean LessThan(SqlInt16 x, SqlInt16 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0005B6CC File Offset: 0x000598CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709111, RefRangeEnd = 709112, XrefRangeStart = 709107, XrefRangeEnd = 709111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean GreaterThan(SqlInt16 x, SqlInt16 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0005B734 File Offset: 0x00059934
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 709123, RefRangeEnd = 709126, XrefRangeStart = 709112, XrefRangeEnd = 709123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDouble ToSqlDouble()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0005B778 File Offset: 0x00059978
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709137, RefRangeEnd = 709138, XrefRangeStart = 709126, XrefRangeEnd = 709137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlInt64 ToSqlInt64()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_ToSqlInt64_Public_SqlInt64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0005B7BC File Offset: 0x000599BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709138, XrefRangeEnd = 709156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0005B814 File Offset: 0x00059A14
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 709178, RefRangeEnd = 709181, XrefRangeStart = 709156, XrefRangeEnd = 709178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(SqlInt16 value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlInt16_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x0005B868 File Offset: 0x00059A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709181, XrefRangeEnd = 709204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0005B8C0 File Offset: 0x00059AC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709204, XrefRangeEnd = 709208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0005B904 File Offset: 0x00059B04
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0005B94C File Offset: 0x00059B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709208, XrefRangeEnd = 709216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x0005B998 File Offset: 0x00059B98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709216, XrefRangeEnd = 709232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x0005B9E4 File Offset: 0x00059BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709232, XrefRangeEnd = 709240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt16.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x0005BA44 File Offset: 0x00059C44
		// Note: this type is marked as 'beforefieldinit'.
		static SqlInt16()
		{
			Il2CppClassPointerStore<SqlInt16>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlInt16");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr);
			SqlInt16.NativeFieldInfoPtr_m_fNotNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, "m_fNotNull");
			SqlInt16.NativeFieldInfoPtr_m_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, "m_value");
			SqlInt16.NativeFieldInfoPtr_s_MASKI2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, "s_MASKI2");
			SqlInt16.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, "Null");
			SqlInt16.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, "Zero");
			SqlInt16.NativeFieldInfoPtr_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, "MinValue");
			SqlInt16.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, "MaxValue");
			SqlInt16.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665687);
			SqlInt16.NativeMethodInfoPtr__ctor_Public_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665688);
			SqlInt16.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665689);
			SqlInt16.NativeMethodInfoPtr_get_Value_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665690);
			SqlInt16.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665691);
			SqlInt16.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665692);
			SqlInt16.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlInt16_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665693);
			SqlInt16.NativeMethodInfoPtr_op_Addition_Public_Static_SqlInt16_SqlInt16_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665694);
			SqlInt16.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlInt16_SqlInt16_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665695);
			SqlInt16.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlInt16_SqlInt16_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665696);
			SqlInt16.NativeMethodInfoPtr_op_Division_Public_Static_SqlInt16_SqlInt16_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665697);
			SqlInt16.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt16_SqlByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665698);
			SqlInt16.NativeMethodInfoPtr_op_Explicit_Public_Static_SqlInt16_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665699);
			SqlInt16.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665700);
			SqlInt16.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665701);
			SqlInt16.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665702);
			SqlInt16.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665703);
			SqlInt16.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665704);
			SqlInt16.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665705);
			SqlInt16.NativeMethodInfoPtr_ToSqlInt64_Public_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665706);
			SqlInt16.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665707);
			SqlInt16.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665708);
			SqlInt16.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665709);
			SqlInt16.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665710);
			SqlInt16.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665711);
			SqlInt16.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665712);
			SqlInt16.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665713);
			SqlInt16.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, 100665714);
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0005BD30 File Offset: 0x00059F30
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SqlInt16>.NativeClassPtr, ref this));
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x0005BD44 File Offset: 0x00059F44
		// (set) Token: 0x0600100B RID: 4107 RVA: 0x0005BD62 File Offset: 0x00059F62
		public unsafe static int s_MASKI2
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlInt16.NativeFieldInfoPtr_s_MASKI2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt16.NativeFieldInfoPtr_s_MASKI2, (void*)(&value));
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x0005BD74 File Offset: 0x00059F74
		// (set) Token: 0x0600100D RID: 4109 RVA: 0x0005BD92 File Offset: 0x00059F92
		public unsafe static SqlInt16 Null
		{
			get
			{
				SqlInt16 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt16.NativeFieldInfoPtr_Null, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt16.NativeFieldInfoPtr_Null, (void*)(&value));
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x0005BDA4 File Offset: 0x00059FA4
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x0005BDC2 File Offset: 0x00059FC2
		public unsafe static SqlInt16 Zero
		{
			get
			{
				SqlInt16 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt16.NativeFieldInfoPtr_Zero, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt16.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x0005BDD4 File Offset: 0x00059FD4
		// (set) Token: 0x06001011 RID: 4113 RVA: 0x0005BDF2 File Offset: 0x00059FF2
		public unsafe static SqlInt16 MinValue
		{
			get
			{
				SqlInt16 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt16.NativeFieldInfoPtr_MinValue, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt16.NativeFieldInfoPtr_MinValue, (void*)(&value));
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x0005BE04 File Offset: 0x0005A004
		// (set) Token: 0x06001013 RID: 4115 RVA: 0x0005BE22 File Offset: 0x0005A022
		public unsafe static SqlInt16 MaxValue
		{
			get
			{
				SqlInt16 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt16.NativeFieldInfoPtr_MaxValue, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt16.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x04000D16 RID: 3350
		private static readonly IntPtr NativeFieldInfoPtr_m_fNotNull;

		// Token: 0x04000D17 RID: 3351
		private static readonly IntPtr NativeFieldInfoPtr_m_value;

		// Token: 0x04000D18 RID: 3352
		private static readonly IntPtr NativeFieldInfoPtr_s_MASKI2;

		// Token: 0x04000D19 RID: 3353
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04000D1A RID: 3354
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x04000D1B RID: 3355
		private static readonly IntPtr NativeFieldInfoPtr_MinValue;

		// Token: 0x04000D1C RID: 3356
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x04000D1D RID: 3357
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_0;

		// Token: 0x04000D1E RID: 3358
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int16_0;

		// Token: 0x04000D1F RID: 3359
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000D20 RID: 3360
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Int16_0;

		// Token: 0x04000D21 RID: 3361
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt16_Int16_0;

		// Token: 0x04000D22 RID: 3362
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000D23 RID: 3363
		private static readonly IntPtr NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlInt16_SqlInt16_0;

		// Token: 0x04000D24 RID: 3364
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_SqlInt16_SqlInt16_SqlInt16_0;

		// Token: 0x04000D25 RID: 3365
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlInt16_SqlInt16_SqlInt16_0;

		// Token: 0x04000D26 RID: 3366
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_SqlInt16_SqlInt16_SqlInt16_0;

		// Token: 0x04000D27 RID: 3367
		private static readonly IntPtr NativeMethodInfoPtr_op_Division_Public_Static_SqlInt16_SqlInt16_SqlInt16_0;

		// Token: 0x04000D28 RID: 3368
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt16_SqlByte_0;

		// Token: 0x04000D29 RID: 3369
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_SqlInt16_SqlInt64_0;

		// Token: 0x04000D2A RID: 3370
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0;

		// Token: 0x04000D2B RID: 3371
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0;

		// Token: 0x04000D2C RID: 3372
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0;

		// Token: 0x04000D2D RID: 3373
		private static readonly IntPtr NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0;

		// Token: 0x04000D2E RID: 3374
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlInt16_SqlInt16_0;

		// Token: 0x04000D2F RID: 3375
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0;

		// Token: 0x04000D30 RID: 3376
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlInt64_Public_SqlInt64_0;

		// Token: 0x04000D31 RID: 3377
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000D32 RID: 3378
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Int32_SqlInt16_0;

		// Token: 0x04000D33 RID: 3379
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000D34 RID: 3380
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000D35 RID: 3381
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000D36 RID: 3382
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000D37 RID: 3383
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000D38 RID: 3384
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0;

		// Token: 0x04000D39 RID: 3385
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool m_fNotNull;

		// Token: 0x04000D3A RID: 3386
		[FieldOffset(2)]
		public short m_value;
	}
}
