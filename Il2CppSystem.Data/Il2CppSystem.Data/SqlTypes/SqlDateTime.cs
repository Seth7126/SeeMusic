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
	// Token: 0x020000AF RID: 175
	[Serializable]
	[StructLayout(2)]
	public struct SqlDateTime
	{
		// Token: 0x06000EA4 RID: 3748 RVA: 0x00055910 File Offset: 0x00053B10
		[CallerCount(0)]
		public unsafe SqlDateTime(bool fNull)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00055958 File Offset: 0x00053B58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707112, XrefRangeEnd = 707116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDateTime(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr__ctor_Public_Void_DateTime_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x000559A0 File Offset: 0x00053BA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707126, RefRangeEnd = 707127, XrefRangeStart = 707116, XrefRangeEnd = 707126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlDateTime(int dayTicks, int timeTicks)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dayTicks;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeTicks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x000559F8 File Offset: 0x00053BF8
		public unsafe bool IsNull
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 706480, RefRangeEnd = 706496, XrefRangeStart = 706480, XrefRangeEnd = 706496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x00055A3C File Offset: 0x00053C3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707127, XrefRangeEnd = 707131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan ToTimeSpan(SqlDateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_ToTimeSpan_Private_Static_TimeSpan_SqlDateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00055A90 File Offset: 0x00053C90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 707143, RefRangeEnd = 707145, XrefRangeStart = 707131, XrefRangeEnd = 707143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ToDateTime(SqlDateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_ToDateTime_Private_Static_DateTime_SqlDateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x00055AE4 File Offset: 0x00053CE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707166, RefRangeEnd = 707167, XrefRangeStart = 707145, XrefRangeEnd = 707166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDateTime FromTimeSpan(TimeSpan value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_FromTimeSpan_Private_Static_SqlDateTime_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00055B38 File Offset: 0x00053D38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 707184, RefRangeEnd = 707186, XrefRangeStart = 707167, XrefRangeEnd = 707184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlDateTime FromDateTime(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_FromDateTime_Private_Static_SqlDateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x00055B8C File Offset: 0x00053D8C
		public unsafe DateTime Value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 707190, RefRangeEnd = 707191, XrefRangeStart = 707186, XrefRangeEnd = 707190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_get_Value_Public_get_DateTime_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x00055BD0 File Offset: 0x00053DD0
		public unsafe int DayTicks
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_get_DayTicks_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x00055C14 File Offset: 0x00053E14
		public unsafe int TimeTicks
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_get_TimeTicks_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00055C58 File Offset: 0x00053E58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707195, RefRangeEnd = 707196, XrefRangeStart = 707191, XrefRangeEnd = 707195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlDateTime(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00055CAC File Offset: 0x00053EAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707196, XrefRangeEnd = 707206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x00055CE8 File Offset: 0x00053EE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707206, XrefRangeEnd = 707212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator ==(SqlDateTime x, SqlDateTime y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00055D50 File Offset: 0x00053F50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707218, RefRangeEnd = 707219, XrefRangeStart = 707212, XrefRangeEnd = 707218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator <(SqlDateTime x, SqlDateTime y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x00055DB8 File Offset: 0x00053FB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707225, RefRangeEnd = 707226, XrefRangeStart = 707219, XrefRangeEnd = 707225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator >(SqlDateTime x, SqlDateTime y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00055E20 File Offset: 0x00054020
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707235, RefRangeEnd = 707236, XrefRangeStart = 707226, XrefRangeEnd = 707235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean LessThan(SqlDateTime x, SqlDateTime y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x00055E88 File Offset: 0x00054088
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 707245, RefRangeEnd = 707246, XrefRangeStart = 707236, XrefRangeEnd = 707245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean GreaterThan(SqlDateTime x, SqlDateTime y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00055EF0 File Offset: 0x000540F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707246, XrefRangeEnd = 707252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00055F48 File Offset: 0x00054148
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 707274, RefRangeEnd = 707278, XrefRangeStart = 707252, XrefRangeEnd = 707274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(SqlDateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlDateTime_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x00055F9C File Offset: 0x0005419C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707278, XrefRangeEnd = 707301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x00055FF4 File Offset: 0x000541F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707301, XrefRangeEnd = 707306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x00056038 File Offset: 0x00054238
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00056080 File Offset: 0x00054280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707306, XrefRangeEnd = 707316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x000560CC File Offset: 0x000542CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707316, XrefRangeEnd = 707336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x00056118 File Offset: 0x00054318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 707336, XrefRangeEnd = 707344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlDateTime.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x00056178 File Offset: 0x00054378
		// Note: this type is marked as 'beforefieldinit'.
		static SqlDateTime()
		{
			Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlDateTime");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr);
			SqlDateTime.NativeFieldInfoPtr_m_fNotNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "m_fNotNull");
			SqlDateTime.NativeFieldInfoPtr_m_day = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "m_day");
			SqlDateTime.NativeFieldInfoPtr_m_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "m_time");
			SqlDateTime.NativeFieldInfoPtr_s_SQLTicksPerMillisecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_SQLTicksPerMillisecond");
			SqlDateTime.NativeFieldInfoPtr_SQLTicksPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "SQLTicksPerSecond");
			SqlDateTime.NativeFieldInfoPtr_SQLTicksPerMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "SQLTicksPerMinute");
			SqlDateTime.NativeFieldInfoPtr_SQLTicksPerHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "SQLTicksPerHour");
			SqlDateTime.NativeFieldInfoPtr_s_SQLTicksPerDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_SQLTicksPerDay");
			SqlDateTime.NativeFieldInfoPtr_s_ticksPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_ticksPerSecond");
			SqlDateTime.NativeFieldInfoPtr_s_SQLBaseDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_SQLBaseDate");
			SqlDateTime.NativeFieldInfoPtr_s_SQLBaseDateTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_SQLBaseDateTicks");
			SqlDateTime.NativeFieldInfoPtr_s_minYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_minYear");
			SqlDateTime.NativeFieldInfoPtr_s_maxYear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_maxYear");
			SqlDateTime.NativeFieldInfoPtr_s_minDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_minDay");
			SqlDateTime.NativeFieldInfoPtr_s_maxDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_maxDay");
			SqlDateTime.NativeFieldInfoPtr_s_minTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_minTime");
			SqlDateTime.NativeFieldInfoPtr_s_maxTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_maxTime");
			SqlDateTime.NativeFieldInfoPtr_s_dayBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_dayBase");
			SqlDateTime.NativeFieldInfoPtr_s_daysToMonth365 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_daysToMonth365");
			SqlDateTime.NativeFieldInfoPtr_s_daysToMonth366 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_daysToMonth366");
			SqlDateTime.NativeFieldInfoPtr_s_minDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_minDateTime");
			SqlDateTime.NativeFieldInfoPtr_s_maxDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_maxDateTime");
			SqlDateTime.NativeFieldInfoPtr_s_minTimeSpan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_minTimeSpan");
			SqlDateTime.NativeFieldInfoPtr_s_maxTimeSpan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_maxTimeSpan");
			SqlDateTime.NativeFieldInfoPtr_s_ISO8601_DateTimeFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_ISO8601_DateTimeFormat");
			SqlDateTime.NativeFieldInfoPtr_s_dateTimeFormats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "s_dateTimeFormats");
			SqlDateTime.NativeFieldInfoPtr_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "MinValue");
			SqlDateTime.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "MaxValue");
			SqlDateTime.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, "Null");
			SqlDateTime.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665536);
			SqlDateTime.NativeMethodInfoPtr__ctor_Public_Void_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665537);
			SqlDateTime.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665538);
			SqlDateTime.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665539);
			SqlDateTime.NativeMethodInfoPtr_ToTimeSpan_Private_Static_TimeSpan_SqlDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665540);
			SqlDateTime.NativeMethodInfoPtr_ToDateTime_Private_Static_DateTime_SqlDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665541);
			SqlDateTime.NativeMethodInfoPtr_FromTimeSpan_Private_Static_SqlDateTime_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665542);
			SqlDateTime.NativeMethodInfoPtr_FromDateTime_Private_Static_SqlDateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665543);
			SqlDateTime.NativeMethodInfoPtr_get_Value_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665544);
			SqlDateTime.NativeMethodInfoPtr_get_DayTicks_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665545);
			SqlDateTime.NativeMethodInfoPtr_get_TimeTicks_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665546);
			SqlDateTime.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665547);
			SqlDateTime.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665548);
			SqlDateTime.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665549);
			SqlDateTime.NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665550);
			SqlDateTime.NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665551);
			SqlDateTime.NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665552);
			SqlDateTime.NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665553);
			SqlDateTime.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665554);
			SqlDateTime.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665555);
			SqlDateTime.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665556);
			SqlDateTime.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665557);
			SqlDateTime.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665558);
			SqlDateTime.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665559);
			SqlDateTime.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665560);
			SqlDateTime.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, 100665561);
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x000565F4 File Offset: 0x000547F4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SqlDateTime>.NativeClassPtr, ref this));
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x00056608 File Offset: 0x00054808
		// (set) Token: 0x06000EC1 RID: 3777 RVA: 0x00056626 File Offset: 0x00054826
		public unsafe static double s_SQLTicksPerMillisecond
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_SQLTicksPerMillisecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_SQLTicksPerMillisecond, (void*)(&value));
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x00056638 File Offset: 0x00054838
		// (set) Token: 0x06000EC3 RID: 3779 RVA: 0x00056656 File Offset: 0x00054856
		public unsafe static int SQLTicksPerSecond
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_SQLTicksPerSecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_SQLTicksPerSecond, (void*)(&value));
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00056668 File Offset: 0x00054868
		// (set) Token: 0x06000EC5 RID: 3781 RVA: 0x00056686 File Offset: 0x00054886
		public unsafe static int SQLTicksPerMinute
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_SQLTicksPerMinute, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_SQLTicksPerMinute, (void*)(&value));
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x00056698 File Offset: 0x00054898
		// (set) Token: 0x06000EC7 RID: 3783 RVA: 0x000566B6 File Offset: 0x000548B6
		public unsafe static int SQLTicksPerHour
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_SQLTicksPerHour, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_SQLTicksPerHour, (void*)(&value));
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x000566C8 File Offset: 0x000548C8
		// (set) Token: 0x06000EC9 RID: 3785 RVA: 0x000566E6 File Offset: 0x000548E6
		public unsafe static int s_SQLTicksPerDay
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_SQLTicksPerDay, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_SQLTicksPerDay, (void*)(&value));
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x000566F8 File Offset: 0x000548F8
		// (set) Token: 0x06000ECB RID: 3787 RVA: 0x00056716 File Offset: 0x00054916
		public unsafe static long s_ticksPerSecond
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_ticksPerSecond, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_ticksPerSecond, (void*)(&value));
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x00056728 File Offset: 0x00054928
		// (set) Token: 0x06000ECD RID: 3789 RVA: 0x00056746 File Offset: 0x00054946
		public unsafe static DateTime s_SQLBaseDate
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_SQLBaseDate, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_SQLBaseDate, (void*)(&value));
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x00056758 File Offset: 0x00054958
		// (set) Token: 0x06000ECF RID: 3791 RVA: 0x00056776 File Offset: 0x00054976
		public unsafe static long s_SQLBaseDateTicks
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_SQLBaseDateTicks, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_SQLBaseDateTicks, (void*)(&value));
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x00056788 File Offset: 0x00054988
		// (set) Token: 0x06000ED1 RID: 3793 RVA: 0x000567A6 File Offset: 0x000549A6
		public unsafe static int s_minYear
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_minYear, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_minYear, (void*)(&value));
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x000567B8 File Offset: 0x000549B8
		// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x000567D6 File Offset: 0x000549D6
		public unsafe static int s_maxYear
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_maxYear, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_maxYear, (void*)(&value));
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x000567E8 File Offset: 0x000549E8
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x00056806 File Offset: 0x00054A06
		public unsafe static int s_minDay
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_minDay, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_minDay, (void*)(&value));
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x00056818 File Offset: 0x00054A18
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x00056836 File Offset: 0x00054A36
		public unsafe static int s_maxDay
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_maxDay, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_maxDay, (void*)(&value));
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x00056848 File Offset: 0x00054A48
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x00056866 File Offset: 0x00054A66
		public unsafe static int s_minTime
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_minTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_minTime, (void*)(&value));
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x00056878 File Offset: 0x00054A78
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x00056896 File Offset: 0x00054A96
		public unsafe static int s_maxTime
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_maxTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_maxTime, (void*)(&value));
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x000568A8 File Offset: 0x00054AA8
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x000568C6 File Offset: 0x00054AC6
		public unsafe static int s_dayBase
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_dayBase, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_dayBase, (void*)(&value));
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x000568D8 File Offset: 0x00054AD8
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x00056903 File Offset: 0x00054B03
		public unsafe static Il2CppStructArray<int> s_daysToMonth365
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_daysToMonth365, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_daysToMonth365, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x00056918 File Offset: 0x00054B18
		// (set) Token: 0x06000EE1 RID: 3809 RVA: 0x00056943 File Offset: 0x00054B43
		public unsafe static Il2CppStructArray<int> s_daysToMonth366
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_daysToMonth366, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_daysToMonth366, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x00056958 File Offset: 0x00054B58
		// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x00056976 File Offset: 0x00054B76
		public unsafe static DateTime s_minDateTime
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_minDateTime, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_minDateTime, (void*)(&value));
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x00056988 File Offset: 0x00054B88
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x000569A6 File Offset: 0x00054BA6
		public unsafe static DateTime s_maxDateTime
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_maxDateTime, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_maxDateTime, (void*)(&value));
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x000569B8 File Offset: 0x00054BB8
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x000569D6 File Offset: 0x00054BD6
		public unsafe static TimeSpan s_minTimeSpan
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_minTimeSpan, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_minTimeSpan, (void*)(&value));
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x000569E8 File Offset: 0x00054BE8
		// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x00056A06 File Offset: 0x00054C06
		public unsafe static TimeSpan s_maxTimeSpan
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_maxTimeSpan, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_maxTimeSpan, (void*)(&value));
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x00056A18 File Offset: 0x00054C18
		// (set) Token: 0x06000EEB RID: 3819 RVA: 0x00056A38 File Offset: 0x00054C38
		public unsafe static string s_ISO8601_DateTimeFormat
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_ISO8601_DateTimeFormat, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_ISO8601_DateTimeFormat, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x00056A50 File Offset: 0x00054C50
		// (set) Token: 0x06000EED RID: 3821 RVA: 0x00056A7B File Offset: 0x00054C7B
		public unsafe static Il2CppStringArray s_dateTimeFormats
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_s_dateTimeFormats, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_s_dateTimeFormats, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00056A90 File Offset: 0x00054C90
		// (set) Token: 0x06000EEF RID: 3823 RVA: 0x00056AAE File Offset: 0x00054CAE
		public unsafe static SqlDateTime MinValue
		{
			get
			{
				SqlDateTime sqlDateTime;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_MinValue, (void*)(&sqlDateTime));
				return sqlDateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_MinValue, (void*)(&value));
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x00056AC0 File Offset: 0x00054CC0
		// (set) Token: 0x06000EF1 RID: 3825 RVA: 0x00056ADE File Offset: 0x00054CDE
		public unsafe static SqlDateTime MaxValue
		{
			get
			{
				SqlDateTime sqlDateTime;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_MaxValue, (void*)(&sqlDateTime));
				return sqlDateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x00056AF0 File Offset: 0x00054CF0
		// (set) Token: 0x06000EF3 RID: 3827 RVA: 0x00056B0E File Offset: 0x00054D0E
		public unsafe static SqlDateTime Null
		{
			get
			{
				SqlDateTime sqlDateTime;
				IL2CPP.il2cpp_field_static_get_value(SqlDateTime.NativeFieldInfoPtr_Null, (void*)(&sqlDateTime));
				return sqlDateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlDateTime.NativeFieldInfoPtr_Null, (void*)(&value));
			}
		}

		// Token: 0x04000C13 RID: 3091
		private static readonly IntPtr NativeFieldInfoPtr_m_fNotNull;

		// Token: 0x04000C14 RID: 3092
		private static readonly IntPtr NativeFieldInfoPtr_m_day;

		// Token: 0x04000C15 RID: 3093
		private static readonly IntPtr NativeFieldInfoPtr_m_time;

		// Token: 0x04000C16 RID: 3094
		private static readonly IntPtr NativeFieldInfoPtr_s_SQLTicksPerMillisecond;

		// Token: 0x04000C17 RID: 3095
		private static readonly IntPtr NativeFieldInfoPtr_SQLTicksPerSecond;

		// Token: 0x04000C18 RID: 3096
		private static readonly IntPtr NativeFieldInfoPtr_SQLTicksPerMinute;

		// Token: 0x04000C19 RID: 3097
		private static readonly IntPtr NativeFieldInfoPtr_SQLTicksPerHour;

		// Token: 0x04000C1A RID: 3098
		private static readonly IntPtr NativeFieldInfoPtr_s_SQLTicksPerDay;

		// Token: 0x04000C1B RID: 3099
		private static readonly IntPtr NativeFieldInfoPtr_s_ticksPerSecond;

		// Token: 0x04000C1C RID: 3100
		private static readonly IntPtr NativeFieldInfoPtr_s_SQLBaseDate;

		// Token: 0x04000C1D RID: 3101
		private static readonly IntPtr NativeFieldInfoPtr_s_SQLBaseDateTicks;

		// Token: 0x04000C1E RID: 3102
		private static readonly IntPtr NativeFieldInfoPtr_s_minYear;

		// Token: 0x04000C1F RID: 3103
		private static readonly IntPtr NativeFieldInfoPtr_s_maxYear;

		// Token: 0x04000C20 RID: 3104
		private static readonly IntPtr NativeFieldInfoPtr_s_minDay;

		// Token: 0x04000C21 RID: 3105
		private static readonly IntPtr NativeFieldInfoPtr_s_maxDay;

		// Token: 0x04000C22 RID: 3106
		private static readonly IntPtr NativeFieldInfoPtr_s_minTime;

		// Token: 0x04000C23 RID: 3107
		private static readonly IntPtr NativeFieldInfoPtr_s_maxTime;

		// Token: 0x04000C24 RID: 3108
		private static readonly IntPtr NativeFieldInfoPtr_s_dayBase;

		// Token: 0x04000C25 RID: 3109
		private static readonly IntPtr NativeFieldInfoPtr_s_daysToMonth365;

		// Token: 0x04000C26 RID: 3110
		private static readonly IntPtr NativeFieldInfoPtr_s_daysToMonth366;

		// Token: 0x04000C27 RID: 3111
		private static readonly IntPtr NativeFieldInfoPtr_s_minDateTime;

		// Token: 0x04000C28 RID: 3112
		private static readonly IntPtr NativeFieldInfoPtr_s_maxDateTime;

		// Token: 0x04000C29 RID: 3113
		private static readonly IntPtr NativeFieldInfoPtr_s_minTimeSpan;

		// Token: 0x04000C2A RID: 3114
		private static readonly IntPtr NativeFieldInfoPtr_s_maxTimeSpan;

		// Token: 0x04000C2B RID: 3115
		private static readonly IntPtr NativeFieldInfoPtr_s_ISO8601_DateTimeFormat;

		// Token: 0x04000C2C RID: 3116
		private static readonly IntPtr NativeFieldInfoPtr_s_dateTimeFormats;

		// Token: 0x04000C2D RID: 3117
		private static readonly IntPtr NativeFieldInfoPtr_MinValue;

		// Token: 0x04000C2E RID: 3118
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x04000C2F RID: 3119
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04000C30 RID: 3120
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_0;

		// Token: 0x04000C31 RID: 3121
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DateTime_0;

		// Token: 0x04000C32 RID: 3122
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x04000C33 RID: 3123
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000C34 RID: 3124
		private static readonly IntPtr NativeMethodInfoPtr_ToTimeSpan_Private_Static_TimeSpan_SqlDateTime_0;

		// Token: 0x04000C35 RID: 3125
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Private_Static_DateTime_SqlDateTime_0;

		// Token: 0x04000C36 RID: 3126
		private static readonly IntPtr NativeMethodInfoPtr_FromTimeSpan_Private_Static_SqlDateTime_TimeSpan_0;

		// Token: 0x04000C37 RID: 3127
		private static readonly IntPtr NativeMethodInfoPtr_FromDateTime_Private_Static_SqlDateTime_DateTime_0;

		// Token: 0x04000C38 RID: 3128
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_DateTime_0;

		// Token: 0x04000C39 RID: 3129
		private static readonly IntPtr NativeMethodInfoPtr_get_DayTicks_Public_get_Int32_0;

		// Token: 0x04000C3A RID: 3130
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeTicks_Public_get_Int32_0;

		// Token: 0x04000C3B RID: 3131
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlDateTime_DateTime_0;

		// Token: 0x04000C3C RID: 3132
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000C3D RID: 3133
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0;

		// Token: 0x04000C3E RID: 3134
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0;

		// Token: 0x04000C3F RID: 3135
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0;

		// Token: 0x04000C40 RID: 3136
		private static readonly IntPtr NativeMethodInfoPtr_LessThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0;

		// Token: 0x04000C41 RID: 3137
		private static readonly IntPtr NativeMethodInfoPtr_GreaterThan_Public_Static_SqlBoolean_SqlDateTime_SqlDateTime_0;

		// Token: 0x04000C42 RID: 3138
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000C43 RID: 3139
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Int32_SqlDateTime_0;

		// Token: 0x04000C44 RID: 3140
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000C45 RID: 3141
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000C46 RID: 3142
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000C47 RID: 3143
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000C48 RID: 3144
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000C49 RID: 3145
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0;

		// Token: 0x04000C4A RID: 3146
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool m_fNotNull;

		// Token: 0x04000C4B RID: 3147
		[FieldOffset(4)]
		public int m_day;

		// Token: 0x04000C4C RID: 3148
		[FieldOffset(8)]
		public int m_time;
	}
}
