using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;
using Il2CppSystem.Text;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000B9 RID: 185
	[Serializable]
	public sealed class SqlString : ValueType
	{
		// Token: 0x060010D5 RID: 4309 RVA: 0x0005FDEC File Offset: 0x0005DFEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710579, XrefRangeEnd = 710581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlString(bool fNull)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SqlString>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0005FE50 File Offset: 0x0005E050
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710587, RefRangeEnd = 710588, XrefRangeStart = 710581, XrefRangeEnd = 710587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlString(string data, int lcid, SqlCompareOptions compareOptions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SqlString>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lcid;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compareOptions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SqlCompareOptions_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0005FEE0 File Offset: 0x0005E0E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 710597, RefRangeEnd = 710599, XrefRangeStart = 710588, XrefRangeEnd = 710597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlString(string data)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SqlString>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0005FF48 File Offset: 0x0005E148
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710608, RefRangeEnd = 710609, XrefRangeStart = 710599, XrefRangeEnd = 710608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlString(int lcid, SqlCompareOptions compareOptions, string data, CompareInfo cmpInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SqlString>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lcid;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compareOptions;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(data);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmpInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr__ctor_Private_Void_Int32_SqlCompareOptions_String_CompareInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x0005FFF0 File Offset: 0x0005E1F0
		public unsafe bool IsNull
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 710609, RefRangeEnd = 710614, XrefRangeStart = 710609, XrefRangeEnd = 710609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x060010DA RID: 4314 RVA: 0x00060048 File Offset: 0x0005E248
		public unsafe string Value
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 710617, RefRangeEnd = 710622, XrefRangeStart = 710614, XrefRangeEnd = 710617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_get_Value_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x00060098 File Offset: 0x0005E298
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 710627, RefRangeEnd = 710630, XrefRangeStart = 710622, XrefRangeEnd = 710627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCompareInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_SetCompareInfo_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x000600E0 File Offset: 0x0005E2E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710630, XrefRangeEnd = 710631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator SqlString(string x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(x);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlString_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new SqlString(intPtr);
			}
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x00060134 File Offset: 0x0005E334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710631, XrefRangeEnd = 710635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x00060184 File Offset: 0x0005E384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710635, XrefRangeEnd = 710647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlString operator +(SqlString x, SqlString y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(y));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_op_Addition_Public_Static_SqlString_SqlString_SqlString_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new SqlString(intPtr);
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x000601FC File Offset: 0x0005E3FC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 710677, RefRangeEnd = 710681, XrefRangeStart = 710647, XrefRangeEnd = 710677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int StringCompare(SqlString x, SqlString y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(y));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_StringCompare_Private_Static_Int32_SqlString_SqlString_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x00060278 File Offset: 0x0005E478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710681, XrefRangeEnd = 710695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean Compare(SqlString x, SqlString y, EComparison ecExpectedResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(y));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ecExpectedResult;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_Compare_Private_Static_SqlBoolean_SqlString_SqlString_EComparison_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x00060308 File Offset: 0x0005E508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710695, XrefRangeEnd = 710708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator ==(SqlString x, SqlString y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(y));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlString_SqlString_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x00060384 File Offset: 0x0005E584
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 710712, RefRangeEnd = 710715, XrefRangeStart = 710708, XrefRangeEnd = 710712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateSqlCompareOptions(SqlCompareOptions compareOptions)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref compareOptions;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_ValidateSqlCompareOptions_Private_Static_Void_SqlCompareOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x000603CC File Offset: 0x0005E5CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 710719, RefRangeEnd = 710721, XrefRangeStart = 710715, XrefRangeEnd = 710719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CompareOptions CompareOptionsFromSqlCompareOptions(SqlCompareOptions compareOptions)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref compareOptions;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_CompareOptionsFromSqlCompareOptions_Public_Static_CompareOptions_SqlCompareOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x00060420 File Offset: 0x0005E620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710721, XrefRangeEnd = 710724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FBinarySort()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_FBinarySort_Private_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x00060478 File Offset: 0x0005E678
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710729, RefRangeEnd = 710730, XrefRangeStart = 710724, XrefRangeEnd = 710729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareBinary(SqlString x, SqlString y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(y));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_CompareBinary_Private_Static_Int32_SqlString_SqlString_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x000604F4 File Offset: 0x0005E6F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710730, XrefRangeEnd = 710737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareBinary2(SqlString x, SqlString y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(y));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_CompareBinary2_Private_Static_Int32_SqlString_SqlString_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x00060570 File Offset: 0x0005E770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710737, XrefRangeEnd = 710743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x000605DC File Offset: 0x0005E7DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 710751, RefRangeEnd = 710752, XrefRangeStart = 710743, XrefRangeEnd = 710751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(SqlString value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlString_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x00060650 File Offset: 0x0005E850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710752, XrefRangeEnd = 710782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x000606BC File Offset: 0x0005E8BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710782, XrefRangeEnd = 710808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x00060714 File Offset: 0x0005E914
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x00060770 File Offset: 0x0005E970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710808, XrefRangeEnd = 710816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x000607D0 File Offset: 0x0005E9D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710816, XrefRangeEnd = 710828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x00060830 File Offset: 0x0005EA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710828, XrefRangeEnd = 710836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlString.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x00060890 File Offset: 0x0005EA90
		// Note: this type is marked as 'beforefieldinit'.
		static SqlString()
		{
			Il2CppClassPointerStore<SqlString>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlString");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlString>.NativeClassPtr);
			SqlString.NativeFieldInfoPtr_m_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "m_value");
			SqlString.NativeFieldInfoPtr_m_cmpInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "m_cmpInfo");
			SqlString.NativeFieldInfoPtr_m_lcid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "m_lcid");
			SqlString.NativeFieldInfoPtr_m_flag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "m_flag");
			SqlString.NativeFieldInfoPtr_m_fNotNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "m_fNotNull");
			SqlString.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "Null");
			SqlString.NativeFieldInfoPtr_s_unicodeEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "s_unicodeEncoding");
			SqlString.NativeFieldInfoPtr_IgnoreCase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "IgnoreCase");
			SqlString.NativeFieldInfoPtr_IgnoreWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "IgnoreWidth");
			SqlString.NativeFieldInfoPtr_IgnoreNonSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "IgnoreNonSpace");
			SqlString.NativeFieldInfoPtr_IgnoreKanaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "IgnoreKanaType");
			SqlString.NativeFieldInfoPtr_BinarySort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "BinarySort");
			SqlString.NativeFieldInfoPtr_BinarySort2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "BinarySort2");
			SqlString.NativeFieldInfoPtr_s_iDefaultFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "s_iDefaultFlag");
			SqlString.NativeFieldInfoPtr_s_iValidCompareOptionMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "s_iValidCompareOptionMask");
			SqlString.NativeFieldInfoPtr_s_iValidSqlCompareOptionMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "s_iValidSqlCompareOptionMask");
			SqlString.NativeFieldInfoPtr_s_lcidUSEnglish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "s_lcidUSEnglish");
			SqlString.NativeFieldInfoPtr_s_lcidBinary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlString>.NativeClassPtr, "s_lcidBinary");
			SqlString.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665855);
			SqlString.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SqlCompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665856);
			SqlString.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665857);
			SqlString.NativeMethodInfoPtr__ctor_Private_Void_Int32_SqlCompareOptions_String_CompareInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665858);
			SqlString.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665859);
			SqlString.NativeMethodInfoPtr_get_Value_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665860);
			SqlString.NativeMethodInfoPtr_SetCompareInfo_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665861);
			SqlString.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlString_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665862);
			SqlString.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665863);
			SqlString.NativeMethodInfoPtr_op_Addition_Public_Static_SqlString_SqlString_SqlString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665864);
			SqlString.NativeMethodInfoPtr_StringCompare_Private_Static_Int32_SqlString_SqlString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665865);
			SqlString.NativeMethodInfoPtr_Compare_Private_Static_SqlBoolean_SqlString_SqlString_EComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665866);
			SqlString.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlString_SqlString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665867);
			SqlString.NativeMethodInfoPtr_ValidateSqlCompareOptions_Private_Static_Void_SqlCompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665868);
			SqlString.NativeMethodInfoPtr_CompareOptionsFromSqlCompareOptions_Public_Static_CompareOptions_SqlCompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665869);
			SqlString.NativeMethodInfoPtr_FBinarySort_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665870);
			SqlString.NativeMethodInfoPtr_CompareBinary_Private_Static_Int32_SqlString_SqlString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665871);
			SqlString.NativeMethodInfoPtr_CompareBinary2_Private_Static_Int32_SqlString_SqlString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665872);
			SqlString.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665873);
			SqlString.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665874);
			SqlString.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665875);
			SqlString.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665876);
			SqlString.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665877);
			SqlString.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665878);
			SqlString.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665879);
			SqlString.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlString>.NativeClassPtr, 100665880);
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x0000E777 File Offset: 0x0000C977
		public SqlString(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x00060C30 File Offset: 0x0005EE30
		public SqlString()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SqlString>.NativeClassPtr))
		{
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x00060C44 File Offset: 0x0005EE44
		// (set) Token: 0x060010F3 RID: 4339 RVA: 0x00060C6D File Offset: 0x0005EE6D
		public unsafe string m_value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlString.NativeFieldInfoPtr_m_value);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlString.NativeFieldInfoPtr_m_value), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x00060C94 File Offset: 0x0005EE94
		// (set) Token: 0x060010F5 RID: 4341 RVA: 0x00060CC8 File Offset: 0x0005EEC8
		public unsafe CompareInfo m_cmpInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlString.NativeFieldInfoPtr_m_cmpInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlString.NativeFieldInfoPtr_m_cmpInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x00060CF0 File Offset: 0x0005EEF0
		// (set) Token: 0x060010F7 RID: 4343 RVA: 0x00060D18 File Offset: 0x0005EF18
		public unsafe int m_lcid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlString.NativeFieldInfoPtr_m_lcid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlString.NativeFieldInfoPtr_m_lcid)) = value;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x00060D3C File Offset: 0x0005EF3C
		// (set) Token: 0x060010F9 RID: 4345 RVA: 0x00060D64 File Offset: 0x0005EF64
		public unsafe SqlCompareOptions m_flag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlString.NativeFieldInfoPtr_m_flag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlString.NativeFieldInfoPtr_m_flag)) = value;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x00060D88 File Offset: 0x0005EF88
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x00060DB0 File Offset: 0x0005EFB0
		public unsafe bool m_fNotNull
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlString.NativeFieldInfoPtr_m_fNotNull);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SqlString.NativeFieldInfoPtr_m_fNotNull)) = value;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x00060DD4 File Offset: 0x0005EFD4
		// (set) Token: 0x060010FD RID: 4349 RVA: 0x00060E17 File Offset: 0x0005F017
		public unsafe static SqlString Null
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<SqlString>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_Null, intPtr);
				return new SqlString(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SqlString>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_Null, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x00060E34 File Offset: 0x0005F034
		// (set) Token: 0x060010FF RID: 4351 RVA: 0x00060E5F File Offset: 0x0005F05F
		public unsafe static UnicodeEncoding s_unicodeEncoding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_s_unicodeEncoding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnicodeEncoding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_s_unicodeEncoding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x00060E74 File Offset: 0x0005F074
		// (set) Token: 0x06001101 RID: 4353 RVA: 0x00060E92 File Offset: 0x0005F092
		public unsafe static int IgnoreCase
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_IgnoreCase, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_IgnoreCase, (void*)(&value));
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x00060EA4 File Offset: 0x0005F0A4
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x00060EC2 File Offset: 0x0005F0C2
		public unsafe static int IgnoreWidth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_IgnoreWidth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_IgnoreWidth, (void*)(&value));
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x00060ED4 File Offset: 0x0005F0D4
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x00060EF2 File Offset: 0x0005F0F2
		public unsafe static int IgnoreNonSpace
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_IgnoreNonSpace, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_IgnoreNonSpace, (void*)(&value));
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x00060F04 File Offset: 0x0005F104
		// (set) Token: 0x06001107 RID: 4359 RVA: 0x00060F22 File Offset: 0x0005F122
		public unsafe static int IgnoreKanaType
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_IgnoreKanaType, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_IgnoreKanaType, (void*)(&value));
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x00060F34 File Offset: 0x0005F134
		// (set) Token: 0x06001109 RID: 4361 RVA: 0x00060F52 File Offset: 0x0005F152
		public unsafe static int BinarySort
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_BinarySort, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_BinarySort, (void*)(&value));
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x00060F64 File Offset: 0x0005F164
		// (set) Token: 0x0600110B RID: 4363 RVA: 0x00060F82 File Offset: 0x0005F182
		public unsafe static int BinarySort2
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_BinarySort2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_BinarySort2, (void*)(&value));
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x00060F94 File Offset: 0x0005F194
		// (set) Token: 0x0600110D RID: 4365 RVA: 0x00060FB2 File Offset: 0x0005F1B2
		public unsafe static SqlCompareOptions s_iDefaultFlag
		{
			get
			{
				SqlCompareOptions sqlCompareOptions;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_s_iDefaultFlag, (void*)(&sqlCompareOptions));
				return sqlCompareOptions;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_s_iDefaultFlag, (void*)(&value));
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x00060FC4 File Offset: 0x0005F1C4
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x00060FE2 File Offset: 0x0005F1E2
		public unsafe static CompareOptions s_iValidCompareOptionMask
		{
			get
			{
				CompareOptions compareOptions;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_s_iValidCompareOptionMask, (void*)(&compareOptions));
				return compareOptions;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_s_iValidCompareOptionMask, (void*)(&value));
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x00060FF4 File Offset: 0x0005F1F4
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x00061012 File Offset: 0x0005F212
		public unsafe static SqlCompareOptions s_iValidSqlCompareOptionMask
		{
			get
			{
				SqlCompareOptions sqlCompareOptions;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_s_iValidSqlCompareOptionMask, (void*)(&sqlCompareOptions));
				return sqlCompareOptions;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_s_iValidSqlCompareOptionMask, (void*)(&value));
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x00061024 File Offset: 0x0005F224
		// (set) Token: 0x06001113 RID: 4371 RVA: 0x00061042 File Offset: 0x0005F242
		public unsafe static int s_lcidUSEnglish
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_s_lcidUSEnglish, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_s_lcidUSEnglish, (void*)(&value));
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x00061054 File Offset: 0x0005F254
		// (set) Token: 0x06001115 RID: 4373 RVA: 0x00061072 File Offset: 0x0005F272
		public unsafe static int s_lcidBinary
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlString.NativeFieldInfoPtr_s_lcidBinary, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlString.NativeFieldInfoPtr_s_lcidBinary, (void*)(&value));
			}
		}

		// Token: 0x04000DF3 RID: 3571
		private static readonly IntPtr NativeFieldInfoPtr_m_value;

		// Token: 0x04000DF4 RID: 3572
		private static readonly IntPtr NativeFieldInfoPtr_m_cmpInfo;

		// Token: 0x04000DF5 RID: 3573
		private static readonly IntPtr NativeFieldInfoPtr_m_lcid;

		// Token: 0x04000DF6 RID: 3574
		private static readonly IntPtr NativeFieldInfoPtr_m_flag;

		// Token: 0x04000DF7 RID: 3575
		private static readonly IntPtr NativeFieldInfoPtr_m_fNotNull;

		// Token: 0x04000DF8 RID: 3576
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04000DF9 RID: 3577
		private static readonly IntPtr NativeFieldInfoPtr_s_unicodeEncoding;

		// Token: 0x04000DFA RID: 3578
		private static readonly IntPtr NativeFieldInfoPtr_IgnoreCase;

		// Token: 0x04000DFB RID: 3579
		private static readonly IntPtr NativeFieldInfoPtr_IgnoreWidth;

		// Token: 0x04000DFC RID: 3580
		private static readonly IntPtr NativeFieldInfoPtr_IgnoreNonSpace;

		// Token: 0x04000DFD RID: 3581
		private static readonly IntPtr NativeFieldInfoPtr_IgnoreKanaType;

		// Token: 0x04000DFE RID: 3582
		private static readonly IntPtr NativeFieldInfoPtr_BinarySort;

		// Token: 0x04000DFF RID: 3583
		private static readonly IntPtr NativeFieldInfoPtr_BinarySort2;

		// Token: 0x04000E00 RID: 3584
		private static readonly IntPtr NativeFieldInfoPtr_s_iDefaultFlag;

		// Token: 0x04000E01 RID: 3585
		private static readonly IntPtr NativeFieldInfoPtr_s_iValidCompareOptionMask;

		// Token: 0x04000E02 RID: 3586
		private static readonly IntPtr NativeFieldInfoPtr_s_iValidSqlCompareOptionMask;

		// Token: 0x04000E03 RID: 3587
		private static readonly IntPtr NativeFieldInfoPtr_s_lcidUSEnglish;

		// Token: 0x04000E04 RID: 3588
		private static readonly IntPtr NativeFieldInfoPtr_s_lcidBinary;

		// Token: 0x04000E05 RID: 3589
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_0;

		// Token: 0x04000E06 RID: 3590
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_SqlCompareOptions_0;

		// Token: 0x04000E07 RID: 3591
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000E08 RID: 3592
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Int32_SqlCompareOptions_String_CompareInfo_0;

		// Token: 0x04000E09 RID: 3593
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000E0A RID: 3594
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_String_0;

		// Token: 0x04000E0B RID: 3595
		private static readonly IntPtr NativeMethodInfoPtr_SetCompareInfo_Private_Void_0;

		// Token: 0x04000E0C RID: 3596
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlString_String_0;

		// Token: 0x04000E0D RID: 3597
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000E0E RID: 3598
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_SqlString_SqlString_SqlString_0;

		// Token: 0x04000E0F RID: 3599
		private static readonly IntPtr NativeMethodInfoPtr_StringCompare_Private_Static_Int32_SqlString_SqlString_0;

		// Token: 0x04000E10 RID: 3600
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Private_Static_SqlBoolean_SqlString_SqlString_EComparison_0;

		// Token: 0x04000E11 RID: 3601
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlString_SqlString_0;

		// Token: 0x04000E12 RID: 3602
		private static readonly IntPtr NativeMethodInfoPtr_ValidateSqlCompareOptions_Private_Static_Void_SqlCompareOptions_0;

		// Token: 0x04000E13 RID: 3603
		private static readonly IntPtr NativeMethodInfoPtr_CompareOptionsFromSqlCompareOptions_Public_Static_CompareOptions_SqlCompareOptions_0;

		// Token: 0x04000E14 RID: 3604
		private static readonly IntPtr NativeMethodInfoPtr_FBinarySort_Private_Boolean_0;

		// Token: 0x04000E15 RID: 3605
		private static readonly IntPtr NativeMethodInfoPtr_CompareBinary_Private_Static_Int32_SqlString_SqlString_0;

		// Token: 0x04000E16 RID: 3606
		private static readonly IntPtr NativeMethodInfoPtr_CompareBinary2_Private_Static_Int32_SqlString_SqlString_0;

		// Token: 0x04000E17 RID: 3607
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000E18 RID: 3608
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Int32_SqlString_0;

		// Token: 0x04000E19 RID: 3609
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000E1A RID: 3610
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000E1B RID: 3611
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000E1C RID: 3612
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000E1D RID: 3613
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000E1E RID: 3614
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0;
	}
}
