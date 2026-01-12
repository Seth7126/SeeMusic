using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000AA RID: 170
	[Serializable]
	[StructLayout(2)]
	public struct SqlBoolean
	{
		// Token: 0x06000E20 RID: 3616 RVA: 0x00052E98 File Offset: 0x00051098
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 706470, RefRangeEnd = 706477, XrefRangeStart = 706470, XrefRangeEnd = 706470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlBoolean(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x00052EE0 File Offset: 0x000510E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706477, XrefRangeEnd = 706480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlBoolean(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x00052F28 File Offset: 0x00051128
		[CallerCount(0)]
		public unsafe SqlBoolean(int value, bool fNull)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x00052F80 File Offset: 0x00051180
		public unsafe bool IsNull
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 706480, RefRangeEnd = 706496, XrefRangeStart = 706480, XrefRangeEnd = 706480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x00052FC4 File Offset: 0x000511C4
		public unsafe bool Value
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 706496, RefRangeEnd = 706498, XrefRangeStart = 706496, XrefRangeEnd = 706496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_get_Value_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x00053008 File Offset: 0x00051208
		public unsafe bool IsTrue
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 706498, RefRangeEnd = 706517, XrefRangeStart = 706498, XrefRangeEnd = 706498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_get_IsTrue_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x0005304C File Offset: 0x0005124C
		public unsafe bool IsFalse
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 706517, RefRangeEnd = 706518, XrefRangeStart = 706517, XrefRangeEnd = 706517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_get_IsFalse_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00053090 File Offset: 0x00051290
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 706518, RefRangeEnd = 706521, XrefRangeStart = 706518, XrefRangeEnd = 706518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator SqlBoolean(bool x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlBoolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x000530E4 File Offset: 0x000512E4
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 706524, RefRangeEnd = 706542, XrefRangeStart = 706521, XrefRangeEnd = 706524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator true(SqlBoolean x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_op_True_Public_Static_Boolean_SqlBoolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x00053138 File Offset: 0x00051338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706542, XrefRangeEnd = 706546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator &(SqlBoolean x, SqlBoolean y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_op_BitwiseAnd_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x000531A0 File Offset: 0x000513A0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 706550, RefRangeEnd = 706558, XrefRangeStart = 706546, XrefRangeEnd = 706550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator |(SqlBoolean x, SqlBoolean y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_op_BitwiseOr_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x00053208 File Offset: 0x00051408
		public unsafe byte ByteValue
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 706561, RefRangeEnd = 706565, XrefRangeStart = 706558, XrefRangeEnd = 706561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_get_ByteValue_Public_get_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0005324C File Offset: 0x0005144C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706565, XrefRangeEnd = 706572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x00053288 File Offset: 0x00051488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706572, XrefRangeEnd = 706578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean operator ==(SqlBoolean x, SqlBoolean y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x000532F0 File Offset: 0x000514F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 706586, RefRangeEnd = 706587, XrefRangeStart = 706578, XrefRangeEnd = 706586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean And(SqlBoolean x, SqlBoolean y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_And_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x00053358 File Offset: 0x00051558
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 706595, RefRangeEnd = 706596, XrefRangeStart = 706587, XrefRangeEnd = 706595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SqlBoolean Or(SqlBoolean x, SqlBoolean y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_Or_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x000533C0 File Offset: 0x000515C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706596, XrefRangeEnd = 706614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00053418 File Offset: 0x00051618
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 706627, RefRangeEnd = 706631, XrefRangeStart = 706614, XrefRangeEnd = 706627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(SqlBoolean value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlBoolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0005346C File Offset: 0x0005166C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706631, XrefRangeEnd = 706646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x000534C4 File Offset: 0x000516C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706646, XrefRangeEnd = 706651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x00053508 File Offset: 0x00051708
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchema System_Xml_Serialization_IXmlSerializable_GetSchema()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchema>(intPtr3) : null;
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x00053550 File Offset: 0x00051750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706651, XrefRangeEnd = 706659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_ReadXml(XmlReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x0005359C File Offset: 0x0005179C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706659, XrefRangeEnd = 706674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Xml_Serialization_IXmlSerializable_WriteXml(XmlWriter writer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x000535E8 File Offset: 0x000517E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 706674, XrefRangeEnd = 706682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlBoolean.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x00053648 File Offset: 0x00051848
		// Note: this type is marked as 'beforefieldinit'.
		static SqlBoolean()
		{
			Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlBoolean");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr);
			SqlBoolean.NativeFieldInfoPtr_m_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, "m_value");
			SqlBoolean.NativeFieldInfoPtr_True = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, "True");
			SqlBoolean.NativeFieldInfoPtr_False = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, "False");
			SqlBoolean.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, "Null");
			SqlBoolean.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, "Zero");
			SqlBoolean.NativeFieldInfoPtr_One = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, "One");
			SqlBoolean.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665450);
			SqlBoolean.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665451);
			SqlBoolean.NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665452);
			SqlBoolean.NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665453);
			SqlBoolean.NativeMethodInfoPtr_get_Value_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665454);
			SqlBoolean.NativeMethodInfoPtr_get_IsTrue_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665455);
			SqlBoolean.NativeMethodInfoPtr_get_IsFalse_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665456);
			SqlBoolean.NativeMethodInfoPtr_op_Implicit_Public_Static_SqlBoolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665457);
			SqlBoolean.NativeMethodInfoPtr_op_True_Public_Static_Boolean_SqlBoolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665458);
			SqlBoolean.NativeMethodInfoPtr_op_BitwiseAnd_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665459);
			SqlBoolean.NativeMethodInfoPtr_op_BitwiseOr_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665460);
			SqlBoolean.NativeMethodInfoPtr_get_ByteValue_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665461);
			SqlBoolean.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665462);
			SqlBoolean.NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665463);
			SqlBoolean.NativeMethodInfoPtr_And_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665464);
			SqlBoolean.NativeMethodInfoPtr_Or_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665465);
			SqlBoolean.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665466);
			SqlBoolean.NativeMethodInfoPtr_CompareTo_Public_Int32_SqlBoolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665467);
			SqlBoolean.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665468);
			SqlBoolean.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665469);
			SqlBoolean.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665470);
			SqlBoolean.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665471);
			SqlBoolean.NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665472);
			SqlBoolean.NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, 100665473);
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x000538D0 File Offset: 0x00051AD0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SqlBoolean>.NativeClassPtr, ref this));
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x000538E4 File Offset: 0x00051AE4
		// (set) Token: 0x06000E3B RID: 3643 RVA: 0x00053902 File Offset: 0x00051B02
		public unsafe static SqlBoolean True
		{
			get
			{
				SqlBoolean sqlBoolean;
				IL2CPP.il2cpp_field_static_get_value(SqlBoolean.NativeFieldInfoPtr_True, (void*)(&sqlBoolean));
				return sqlBoolean;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlBoolean.NativeFieldInfoPtr_True, (void*)(&value));
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x00053914 File Offset: 0x00051B14
		// (set) Token: 0x06000E3D RID: 3645 RVA: 0x00053932 File Offset: 0x00051B32
		public unsafe static SqlBoolean False
		{
			get
			{
				SqlBoolean sqlBoolean;
				IL2CPP.il2cpp_field_static_get_value(SqlBoolean.NativeFieldInfoPtr_False, (void*)(&sqlBoolean));
				return sqlBoolean;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlBoolean.NativeFieldInfoPtr_False, (void*)(&value));
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x00053944 File Offset: 0x00051B44
		// (set) Token: 0x06000E3F RID: 3647 RVA: 0x00053962 File Offset: 0x00051B62
		public unsafe static SqlBoolean Null
		{
			get
			{
				SqlBoolean sqlBoolean;
				IL2CPP.il2cpp_field_static_get_value(SqlBoolean.NativeFieldInfoPtr_Null, (void*)(&sqlBoolean));
				return sqlBoolean;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlBoolean.NativeFieldInfoPtr_Null, (void*)(&value));
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x00053974 File Offset: 0x00051B74
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x00053992 File Offset: 0x00051B92
		public unsafe static SqlBoolean Zero
		{
			get
			{
				SqlBoolean sqlBoolean;
				IL2CPP.il2cpp_field_static_get_value(SqlBoolean.NativeFieldInfoPtr_Zero, (void*)(&sqlBoolean));
				return sqlBoolean;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlBoolean.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x000539A4 File Offset: 0x00051BA4
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x000539C2 File Offset: 0x00051BC2
		public unsafe static SqlBoolean One
		{
			get
			{
				SqlBoolean sqlBoolean;
				IL2CPP.il2cpp_field_static_get_value(SqlBoolean.NativeFieldInfoPtr_One, (void*)(&sqlBoolean));
				return sqlBoolean;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SqlBoolean.NativeFieldInfoPtr_One, (void*)(&value));
			}
		}

		// Token: 0x04000BA1 RID: 2977
		private static readonly IntPtr NativeFieldInfoPtr_m_value;

		// Token: 0x04000BA2 RID: 2978
		private static readonly IntPtr NativeFieldInfoPtr_True;

		// Token: 0x04000BA3 RID: 2979
		private static readonly IntPtr NativeFieldInfoPtr_False;

		// Token: 0x04000BA4 RID: 2980
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04000BA5 RID: 2981
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x04000BA6 RID: 2982
		private static readonly IntPtr NativeFieldInfoPtr_One;

		// Token: 0x04000BA7 RID: 2983
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04000BA8 RID: 2984
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000BA9 RID: 2985
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_0;

		// Token: 0x04000BAA RID: 2986
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNull_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000BAB RID: 2987
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Boolean_0;

		// Token: 0x04000BAC RID: 2988
		private static readonly IntPtr NativeMethodInfoPtr_get_IsTrue_Public_get_Boolean_0;

		// Token: 0x04000BAD RID: 2989
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFalse_Public_get_Boolean_0;

		// Token: 0x04000BAE RID: 2990
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_SqlBoolean_Boolean_0;

		// Token: 0x04000BAF RID: 2991
		private static readonly IntPtr NativeMethodInfoPtr_op_True_Public_Static_Boolean_SqlBoolean_0;

		// Token: 0x04000BB0 RID: 2992
		private static readonly IntPtr NativeMethodInfoPtr_op_BitwiseAnd_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0;

		// Token: 0x04000BB1 RID: 2993
		private static readonly IntPtr NativeMethodInfoPtr_op_BitwiseOr_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0;

		// Token: 0x04000BB2 RID: 2994
		private static readonly IntPtr NativeMethodInfoPtr_get_ByteValue_Public_get_Byte_0;

		// Token: 0x04000BB3 RID: 2995
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000BB4 RID: 2996
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0;

		// Token: 0x04000BB5 RID: 2997
		private static readonly IntPtr NativeMethodInfoPtr_And_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0;

		// Token: 0x04000BB6 RID: 2998
		private static readonly IntPtr NativeMethodInfoPtr_Or_Public_Static_SqlBoolean_SqlBoolean_SqlBoolean_0;

		// Token: 0x04000BB7 RID: 2999
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04000BB8 RID: 3000
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Int32_SqlBoolean_0;

		// Token: 0x04000BB9 RID: 3001
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000BBA RID: 3002
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000BBB RID: 3003
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_GetSchema_Private_Virtual_Final_New_XmlSchema_0;

		// Token: 0x04000BBC RID: 3004
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_ReadXml_Private_Virtual_Final_New_Void_XmlReader_0;

		// Token: 0x04000BBD RID: 3005
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_Serialization_IXmlSerializable_WriteXml_Private_Virtual_Final_New_Void_XmlWriter_0;

		// Token: 0x04000BBE RID: 3006
		private static readonly IntPtr NativeMethodInfoPtr_GetXsdType_Public_Static_XmlQualifiedName_XmlSchemaSet_0;

		// Token: 0x04000BBF RID: 3007
		[FieldOffset(0)]
		public byte m_value;
	}
}
