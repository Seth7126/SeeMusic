using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Data.SqlTypes;

namespace Il2CppSystem.Data.Common
{
	// Token: 0x020000D3 RID: 211
	public static class SqlConvert : Object
	{
		// Token: 0x060012E8 RID: 4840 RVA: 0x0006C640 File Offset: 0x0006A840
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 714800, RefRangeEnd = 714802, XrefRangeStart = 714782, XrefRangeEnd = 714800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlByte ConvertToSqlByte(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlByte_Public_Static_SqlByte_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x0006C698 File Offset: 0x0006A898
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 714822, RefRangeEnd = 714824, XrefRangeStart = 714802, XrefRangeEnd = 714822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt16 ConvertToSqlInt16(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlInt16_Public_Static_SqlInt16_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x0006C6F0 File Offset: 0x0006A8F0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 714847, RefRangeEnd = 714851, XrefRangeStart = 714824, XrefRangeEnd = 714847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt32 ConvertToSqlInt32(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlInt32_Public_Static_SqlInt32_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0006C748 File Offset: 0x0006A948
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 714900, RefRangeEnd = 714904, XrefRangeStart = 714851, XrefRangeEnd = 714900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt64 ConvertToSqlInt64(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlInt64_Public_Static_SqlInt64_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0006C7A0 File Offset: 0x0006A9A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 714975, RefRangeEnd = 714979, XrefRangeStart = 714904, XrefRangeEnd = 714975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDouble ConvertToSqlDouble(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlDouble_Public_Static_SqlDouble_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0006C7F8 File Offset: 0x0006A9F8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 715032, RefRangeEnd = 715036, XrefRangeStart = 714979, XrefRangeEnd = 715032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDecimal ConvertToSqlDecimal(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlDecimal_Public_Static_SqlDecimal_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0006C850 File Offset: 0x0006AA50
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 715096, RefRangeEnd = 715100, XrefRangeStart = 715036, XrefRangeEnd = 715096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlSingle ConvertToSqlSingle(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlSingle_Public_Static_SqlSingle_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0006C8A8 File Offset: 0x0006AAA8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 715152, RefRangeEnd = 715156, XrefRangeStart = 715100, XrefRangeEnd = 715152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlMoney ConvertToSqlMoney(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlMoney_Public_Static_SqlMoney_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0006C900 File Offset: 0x0006AB00
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 715175, RefRangeEnd = 715179, XrefRangeStart = 715156, XrefRangeEnd = 715175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDateTime ConvertToSqlDateTime(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlDateTime_Public_Static_SqlDateTime_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0006C958 File Offset: 0x0006AB58
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 715197, RefRangeEnd = 715201, XrefRangeStart = 715179, XrefRangeEnd = 715197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean ConvertToSqlBoolean(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlBoolean_Public_Static_SqlBoolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0006C9B0 File Offset: 0x0006ABB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 715217, RefRangeEnd = 715219, XrefRangeStart = 715201, XrefRangeEnd = 715217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlGuid ConvertToSqlGuid(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlGuid_Public_Static_SqlGuid_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new SqlGuid(intPtr);
			}
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x0006CA04 File Offset: 0x0006AC04
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 715237, RefRangeEnd = 715241, XrefRangeStart = 715219, XrefRangeEnd = 715237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBinary ConvertToSqlBinary(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlBinary_Public_Static_SqlBinary_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new SqlBinary(intPtr);
			}
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0006CA58 File Offset: 0x0006AC58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 715256, RefRangeEnd = 715259, XrefRangeStart = 715241, XrefRangeEnd = 715256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlString ConvertToSqlString(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlString_Public_Static_SqlString_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new SqlString(intPtr);
			}
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x0006CAAC File Offset: 0x0006ACAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 715259, XrefRangeEnd = 715272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlChars ConvertToSqlChars(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlChars_Public_Static_SqlChars_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SqlChars>(intPtr3) : null;
			}
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x0006CB0C File Offset: 0x0006AD0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 715272, XrefRangeEnd = 715285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBytes ConvertToSqlBytes(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertToSqlBytes_Public_Static_SqlBytes_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SqlBytes>(intPtr3) : null;
			}
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x0006CB6C File Offset: 0x0006AD6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 715285, XrefRangeEnd = 715289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset ConvertStringToDateTimeOffset(string value, IFormatProvider formatProvider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ConvertStringToDateTimeOffset_Public_Static_DateTimeOffset_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012F8 RID: 4856 RVA: 0x0006CBDC File Offset: 0x0006ADDC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 715317, RefRangeEnd = 715320, XrefRangeStart = 715289, XrefRangeEnd = 715317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object ChangeTypeForDefaultValue(Object value, Type type, IFormatProvider formatProvider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ChangeTypeForDefaultValue_Public_Static_Object_Object_Type_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x0006CC6C File Offset: 0x0006AE6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 715559, RefRangeEnd = 715563, XrefRangeStart = 715320, XrefRangeEnd = 715559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object ChangeType2(Object value, StorageType stype, Type type, IFormatProvider formatProvider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stype;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ChangeType2_Public_Static_Object_Object_StorageType_Type_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x0006CD10 File Offset: 0x0006AF10
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 715626, RefRangeEnd = 715631, XrefRangeStart = 715563, XrefRangeEnd = 715626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object ChangeTypeForXML(Object value, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlConvert.NativeMethodInfoPtr_ChangeTypeForXML_Public_Static_Object_Object_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x0006CD88 File Offset: 0x0006AF88
		// Note: this type is marked as 'beforefieldinit'.
		static SqlConvert()
		{
			Il2CppClassPointerStore<SqlConvert>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.Common", "SqlConvert");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlByte_Public_Static_SqlByte_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666197);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlInt16_Public_Static_SqlInt16_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666198);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlInt32_Public_Static_SqlInt32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666199);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlInt64_Public_Static_SqlInt64_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666200);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlDouble_Public_Static_SqlDouble_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666201);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlDecimal_Public_Static_SqlDecimal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666202);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlSingle_Public_Static_SqlSingle_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666203);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlMoney_Public_Static_SqlMoney_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666204);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlDateTime_Public_Static_SqlDateTime_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666205);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlBoolean_Public_Static_SqlBoolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666206);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlGuid_Public_Static_SqlGuid_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666207);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlBinary_Public_Static_SqlBinary_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666208);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlString_Public_Static_SqlString_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666209);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlChars_Public_Static_SqlChars_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666210);
			SqlConvert.NativeMethodInfoPtr_ConvertToSqlBytes_Public_Static_SqlBytes_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666211);
			SqlConvert.NativeMethodInfoPtr_ConvertStringToDateTimeOffset_Public_Static_DateTimeOffset_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666212);
			SqlConvert.NativeMethodInfoPtr_ChangeTypeForDefaultValue_Public_Static_Object_Object_Type_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666213);
			SqlConvert.NativeMethodInfoPtr_ChangeType2_Public_Static_Object_Object_StorageType_Type_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666214);
			SqlConvert.NativeMethodInfoPtr_ChangeTypeForXML_Public_Static_Object_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlConvert>.NativeClassPtr, 100666215);
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x000022B0 File Offset: 0x000004B0
		public SqlConvert(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000FC3 RID: 4035
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlByte_Public_Static_SqlByte_Object_0;

		// Token: 0x04000FC4 RID: 4036
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlInt16_Public_Static_SqlInt16_Object_0;

		// Token: 0x04000FC5 RID: 4037
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlInt32_Public_Static_SqlInt32_Object_0;

		// Token: 0x04000FC6 RID: 4038
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlInt64_Public_Static_SqlInt64_Object_0;

		// Token: 0x04000FC7 RID: 4039
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlDouble_Public_Static_SqlDouble_Object_0;

		// Token: 0x04000FC8 RID: 4040
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlDecimal_Public_Static_SqlDecimal_Object_0;

		// Token: 0x04000FC9 RID: 4041
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlSingle_Public_Static_SqlSingle_Object_0;

		// Token: 0x04000FCA RID: 4042
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlMoney_Public_Static_SqlMoney_Object_0;

		// Token: 0x04000FCB RID: 4043
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlDateTime_Public_Static_SqlDateTime_Object_0;

		// Token: 0x04000FCC RID: 4044
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlBoolean_Public_Static_SqlBoolean_Object_0;

		// Token: 0x04000FCD RID: 4045
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlGuid_Public_Static_SqlGuid_Object_0;

		// Token: 0x04000FCE RID: 4046
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlBinary_Public_Static_SqlBinary_Object_0;

		// Token: 0x04000FCF RID: 4047
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlString_Public_Static_SqlString_Object_0;

		// Token: 0x04000FD0 RID: 4048
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlChars_Public_Static_SqlChars_Object_0;

		// Token: 0x04000FD1 RID: 4049
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToSqlBytes_Public_Static_SqlBytes_Object_0;

		// Token: 0x04000FD2 RID: 4050
		private static readonly IntPtr NativeMethodInfoPtr_ConvertStringToDateTimeOffset_Public_Static_DateTimeOffset_String_IFormatProvider_0;

		// Token: 0x04000FD3 RID: 4051
		private static readonly IntPtr NativeMethodInfoPtr_ChangeTypeForDefaultValue_Public_Static_Object_Object_Type_IFormatProvider_0;

		// Token: 0x04000FD4 RID: 4052
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType2_Public_Static_Object_Object_StorageType_Type_IFormatProvider_0;

		// Token: 0x04000FD5 RID: 4053
		private static readonly IntPtr NativeMethodInfoPtr_ChangeTypeForXML_Public_Static_Object_Object_Type_0;
	}
}
