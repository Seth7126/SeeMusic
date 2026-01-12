using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000B4 RID: 180
	[Serializable]
	[StructLayout(2)]
	public struct SqlInt32
	{
		// Token: 0x06001014 RID: 4116 RVA: 0x0005BE34 File Offset: 0x0005A034
		[CallerCount(0)]
		public unsafe SqlInt32(bool fNull)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x0005BE7C File Offset: 0x0005A07C
		[CallerCount(90)]
		[CachedScanResults(RefRangeStart = 709240, RefRangeEnd = 709330, XrefRangeStart = 709240, XrefRangeEnd = 709240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlInt32(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x0005BEC4 File Offset: 0x0005A0C4
		public unsafe bool IsNull
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 706480, RefRangeEnd = 706496, XrefRangeStart = 706480, XrefRangeEnd = 706496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x0005BF08 File Offset: 0x0005A108
		public unsafe int Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709330, XrefRangeEnd = 709333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_get_Value_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x0005BF4C File Offset: 0x0005A14C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709333, RefRangeEnd = 709334, XrefRangeStart = 709333, XrefRangeEnd = 709333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlInt32(int x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0005BFA0 File Offset: 0x0005A1A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709334, XrefRangeEnd = 709339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0005BFDC File Offset: 0x0005A1DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709345, RefRangeEnd = 709346, XrefRangeStart = 709339, XrefRangeEnd = 709345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt32 operator -(SqlInt32 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlInt32_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x0005C030 File Offset: 0x0005A230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709346, XrefRangeEnd = 709355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt32 operator +(SqlInt32 x, SqlInt32 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_Addition_Public_Static_SqlInt32_SqlInt32_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x0005C098 File Offset: 0x0005A298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709355, XrefRangeEnd = 709364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt32 operator -(SqlInt32 x, SqlInt32 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlInt32_SqlInt32_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x0005C100 File Offset: 0x0005A300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709364, XrefRangeEnd = 709374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt32 operator *(SqlInt32 x, SqlInt32 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlInt32_SqlInt32_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x0005C168 File Offset: 0x0005A368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709374, XrefRangeEnd = 709382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlInt32 operator /(SqlInt32 x, SqlInt32 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_Division_Public_Static_SqlInt32_SqlInt32_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x0005C1D0 File Offset: 0x0005A3D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709382, XrefRangeEnd = 709390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlInt32(SqlByte x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt32_SqlByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x0005C224 File Offset: 0x0005A424
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709398, RefRangeEnd = 709399, XrefRangeStart = 709390, XrefRangeEnd = 709398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlInt32(SqlInt16 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt32_SqlInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x0005C278 File Offset: 0x0005A478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709399, XrefRangeEnd = 709405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator SqlInt32(SqlInt64 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_Explicit_Public_Static_SqlInt32_SqlInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x0005C2CC File Offset: 0x0005A4CC
		[CallerCount(0)]
		public unsafe static bool SameSignInt(int x, int y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_SameSignInt_Private_Static_Boolean_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x0005C334 File Offset: 0x0005A534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709405, XrefRangeEnd = 709411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator ==(SqlInt32 x, SqlInt32 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x0005C39C File Offset: 0x0005A59C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 709417, RefRangeEnd = 709419, XrefRangeStart = 709411, XrefRangeEnd = 709417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator <(SqlInt32 x, SqlInt32 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x0005C404 File Offset: 0x0005A604
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 709425, RefRangeEnd = 709427, XrefRangeStart = 709419, XrefRangeEnd = 709425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator >(SqlInt32 x, SqlInt32 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x0005C46C File Offset: 0x0005A66C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709431, RefRangeEnd = 709432, XrefRangeStart = 709427, XrefRangeEnd = 709431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean LessThan(SqlInt32 x, SqlInt32 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x0005C4D4 File Offset: 0x0005A6D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709436, RefRangeEnd = 709437, XrefRangeStart = 709432, XrefRangeEnd = 709436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean GreaterThan(SqlInt32 x, SqlInt32 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x0005C53C File Offset: 0x0005A73C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 709448, RefRangeEnd = 709451, XrefRangeStart = 709437, XrefRangeEnd = 709448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDouble ToSqlDouble()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x0005C580 File Offset: 0x0005A780
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 709462, RefRangeEnd = 709463, XrefRangeStart = 709451, XrefRangeEnd = 709462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlInt64 ToSqlInt64()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_ToSqlInt64_Public_SqlInt64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x0005C5C4 File Offset: 0x0005A7C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709463, XrefRangeEnd = 709481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x0005C61C File Offset: 0x0005A81C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 709503, RefRangeEnd = 709507, XrefRangeStart = 709481, XrefRangeEnd = 709503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(SqlInt32 value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x0005C670 File Offset: 0x0005A870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709507, XrefRangeEnd = 709530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0005C6C8 File Offset: 0x0005A8C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709530, XrefRangeEnd = 709534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0005C70C File Offset: 0x0005A90C
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0005C754 File Offset: 0x0005A954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709534, XrefRangeEnd = 709542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x0005C7A0 File Offset: 0x0005A9A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709542, XrefRangeEnd = 709558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x0005C7EC File Offset: 0x0005A9EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 709558, XrefRangeEnd = 709566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlInt32.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0005C84C File Offset: 0x0005AA4C
		// Note: this type is marked as 'beforefieldinit'.
		static SqlInt32()
		{
			Il2CppClassPointerStore<SqlInt32>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlInt32");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr);
			SqlInt32.NativeFieldInfoPtr_m_fNotNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, "m_fNotNull");
			SqlInt32.NativeFieldInfoPtr_m_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, "m_value");
			SqlInt32.NativeFieldInfoPtr_s_iIntMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, "s_iIntMin");
			SqlInt32.NativeFieldInfoPtr_s_lBitNotIntMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, "s_lBitNotIntMax");
			SqlInt32.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, "Null");
			SqlInt32.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, "Zero");
			SqlInt32.NativeFieldInfoPtr_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, "MinValue");
			SqlInt32.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, "MaxValue");
			SqlInt32.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665716);
			SqlInt32.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665717);
			SqlInt32.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665718);
			SqlInt32.NativeMethodInfoPtr_get_Value_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665719);
			SqlInt32.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665720);
			SqlInt32.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665721);
			SqlInt32.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlInt32_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665722);
			SqlInt32.NativeMethodInfoPtr_op_Addition_Public_Static_SqlInt32_SqlInt32_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665723);
			SqlInt32.NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlInt32_SqlInt32_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665724);
			SqlInt32.NativeMethodInfoPtr_op_Multiply_Public_Static_SqlInt32_SqlInt32_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665725);
			SqlInt32.NativeMethodInfoPtr_op_Division_Public_Static_SqlInt32_SqlInt32_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665726);
			SqlInt32.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt32_SqlByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665727);
			SqlInt32.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt32_SqlInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665728);
			SqlInt32.NativeMethodInfoPtr_op_Explicit_Public_Static_SqlInt32_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665729);
			SqlInt32.NativeMethodInfoPtr_SameSignInt_Private_Static_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665730);
			SqlInt32.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665731);
			SqlInt32.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665732);
			SqlInt32.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665733);
			SqlInt32.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665734);
			SqlInt32.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665735);
			SqlInt32.NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665736);
			SqlInt32.NativeMethodInfoPtr_ToSqlInt64_Public_SqlInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665737);
			SqlInt32.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665738);
			SqlInt32.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665739);
			SqlInt32.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665740);
			SqlInt32.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665741);
			SqlInt32.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665742);
			SqlInt32.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665743);
			SqlInt32.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665744);
			SqlInt32.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, 100665745);
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x0005CB74 File Offset: 0x0005AD74
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SqlInt32>.NativeClassPtr, ref this));
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x0005CB88 File Offset: 0x0005AD88
		// (set) Token: 0x06001035 RID: 4149 RVA: 0x0005CBA6 File Offset: 0x0005ADA6
		public unsafe static long s_iIntMin
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(SqlInt32.NativeFieldInfoPtr_s_iIntMin, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt32.NativeFieldInfoPtr_s_iIntMin, (void*)(&value));
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x0005CBB8 File Offset: 0x0005ADB8
		// (set) Token: 0x06001037 RID: 4151 RVA: 0x0005CBD6 File Offset: 0x0005ADD6
		public unsafe static long s_lBitNotIntMax
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(SqlInt32.NativeFieldInfoPtr_s_lBitNotIntMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt32.NativeFieldInfoPtr_s_lBitNotIntMax, (void*)(&value));
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x0005CBE8 File Offset: 0x0005ADE8
		// (set) Token: 0x06001039 RID: 4153 RVA: 0x0005CC06 File Offset: 0x0005AE06
		public unsafe static SqlInt32 Null
		{
			get
			{
				SqlInt32 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt32.NativeFieldInfoPtr_Null, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt32.NativeFieldInfoPtr_Null, (void*)(&value));
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x0005CC18 File Offset: 0x0005AE18
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x0005CC36 File Offset: 0x0005AE36
		public unsafe static SqlInt32 Zero
		{
			get
			{
				SqlInt32 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt32.NativeFieldInfoPtr_Zero, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt32.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x0005CC48 File Offset: 0x0005AE48
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x0005CC66 File Offset: 0x0005AE66
		public unsafe static SqlInt32 MinValue
		{
			get
			{
				SqlInt32 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt32.NativeFieldInfoPtr_MinValue, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt32.NativeFieldInfoPtr_MinValue, (void*)(&value));
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x0005CC78 File Offset: 0x0005AE78
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x0005CC96 File Offset: 0x0005AE96
		public unsafe static SqlInt32 MaxValue
		{
			get
			{
				SqlInt32 sqlInt;
				IL2CPP.il2cpp_field_static_get_value(SqlInt32.NativeFieldInfoPtr_MaxValue, (void*)(&sqlInt));
				return sqlInt;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlInt32.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x04000D3B RID: 3387
		private static readonly IntPtr NativeFieldInfoPtr_m_fNotNull;

		// Token: 0x04000D3C RID: 3388
		private static readonly IntPtr NativeFieldInfoPtr_m_value;

		// Token: 0x04000D3D RID: 3389
		private static readonly IntPtr NativeFieldInfoPtr_s_iIntMin;

		// Token: 0x04000D3E RID: 3390
		private static readonly IntPtr NativeFieldInfoPtr_s_lBitNotIntMax;

		// Token: 0x04000D3F RID: 3391
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04000D40 RID: 3392
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x04000D41 RID: 3393
		private static readonly IntPtr NativeFieldInfoPtr_MinValue;

		// Token: 0x04000D42 RID: 3394
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x04000D43 RID: 3395
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_0;

		// Token: 0x04000D44 RID: 3396
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000D45 RID: 3397
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000D46 RID: 3398
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Int32_0;

		// Token: 0x04000D47 RID: 3399
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt32_Int32_0;

		// Token: 0x04000D48 RID: 3400
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000D49 RID: 3401
		private static readonly IntPtr NativeMethodInfoPtr_op_UnaryNegation_Public_Static_SqlInt32_SqlInt32_0;

		// Token: 0x04000D4A RID: 3402
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_SqlInt32_SqlInt32_SqlInt32_0;

		// Token: 0x04000D4B RID: 3403
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_SqlInt32_SqlInt32_SqlInt32_0;

		// Token: 0x04000D4C RID: 3404
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_SqlInt32_SqlInt32_SqlInt32_0;

		// Token: 0x04000D4D RID: 3405
		private static readonly IntPtr NativeMethodInfoPtr_op_Division_Public_Static_SqlInt32_SqlInt32_SqlInt32_0;

		// Token: 0x04000D4E RID: 3406
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt32_SqlByte_0;

		// Token: 0x04000D4F RID: 3407
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlInt32_SqlInt16_0;

		// Token: 0x04000D50 RID: 3408
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_SqlInt32_SqlInt64_0;

		// Token: 0x04000D51 RID: 3409
		private static readonly IntPtr NativeMethodInfoPtr_SameSignInt_Private_Static_Boolean_Int32_Int32_0;

		// Token: 0x04000D52 RID: 3410
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0;

		// Token: 0x04000D53 RID: 3411
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0;

		// Token: 0x04000D54 RID: 3412
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0;

		// Token: 0x04000D55 RID: 3413
		private static readonly IntPtr NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0;

		// Token: 0x04000D56 RID: 3414
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlInt32_SqlInt32_0;

		// Token: 0x04000D57 RID: 3415
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlDouble_Public_SqlDouble_0;

		// Token: 0x04000D58 RID: 3416
		private static readonly IntPtr NativeMethodInfoPtr_ToSqlInt64_Public_SqlInt64_0;

		// Token: 0x04000D59 RID: 3417
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000D5A RID: 3418
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Int32_SqlInt32_0;

		// Token: 0x04000D5B RID: 3419
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000D5C RID: 3420
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000D5D RID: 3421
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000D5E RID: 3422
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000D5F RID: 3423
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000D60 RID: 3424
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0;

		// Token: 0x04000D61 RID: 3425
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool m_fNotNull;

		// Token: 0x04000D62 RID: 3426
		[FieldOffset(4)]
		public int m_value;
	}
}
