using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public sealed class XName : Object
	{
		// Token: 0x06000168 RID: 360 RVA: 0x00009348 File Offset: 0x00007548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154944, XrefRangeEnd = 1154951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XName(XNamespace ns, string localName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XName>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr__ctor_Internal_Void_XNamespace_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000093C4 File Offset: 0x000075C4
		public unsafe string LocalName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_get_LocalName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00009410 File Offset: 0x00007610
		public unsafe XNamespace Namespace
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_get_Namespace_Public_get_XNamespace_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr3) : null;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00009468 File Offset: 0x00007668
		public unsafe string NamespaceName
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 531949, RefRangeEnd = 531952, XrefRangeStart = 531949, XrefRangeEnd = 531952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_get_NamespaceName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000094B4 File Offset: 0x000076B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154951, XrefRangeEnd = 1154956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00009500 File Offset: 0x00007700
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1154959, RefRangeEnd = 1154960, XrefRangeStart = 1154956, XrefRangeEnd = 1154959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XName Get(string expandedName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(expandedName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_Get_Public_Static_XName_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XName>(intPtr3) : null;
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00009560 File Offset: 0x00007760
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1154962, RefRangeEnd = 1154964, XrefRangeStart = 1154960, XrefRangeEnd = 1154962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XName Get(string localName, string namespaceName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_Get_Public_Static_XName_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XName>(intPtr3) : null;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x000095D8 File Offset: 0x000077D8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1154965, RefRangeEnd = 1154972, XrefRangeStart = 1154964, XrefRangeEnd = 1154965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator XName(string expandedName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(expandedName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_op_Implicit_Public_Static_XName_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XName>(intPtr3) : null;
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00009638 File Offset: 0x00007838
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000096A0 File Offset: 0x000078A0
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000096F0 File Offset: 0x000078F0
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(XName left, XName right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XName_XName_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00009760 File Offset: 0x00007960
		[CallerCount(630)]
		[CachedScanResults(RefRangeStart = 934399, RefRangeEnd = 935029, XrefRangeStart = 934399, XrefRangeEnd = 935029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(XName left, XName right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XName_XName_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000097D0 File Offset: 0x000079D0
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool System_IEquatable_System_Xml_Linq_XName__Equals(XName other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_System_IEquatable_System_Xml_Linq_XName__Equals_Private_Virtual_Final_New_Boolean_XName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00009838 File Offset: 0x00007A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154972, XrefRangeEnd = 1154978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000098B0 File Offset: 0x00007AB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154978, XrefRangeEnd = 1154981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XName()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XName>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XName.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000098FC File Offset: 0x00007AFC
		// Note: this type is marked as 'beforefieldinit'.
		static XName()
		{
			Il2CppClassPointerStore<XName>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "XName");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XName>.NativeClassPtr);
			XName.NativeFieldInfoPtr__ns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XName>.NativeClassPtr, "_ns");
			XName.NativeFieldInfoPtr__localName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XName>.NativeClassPtr, "_localName");
			XName.NativeFieldInfoPtr__hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XName>.NativeClassPtr, "_hashCode");
			XName.NativeMethodInfoPtr__ctor_Internal_Void_XNamespace_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663469);
			XName.NativeMethodInfoPtr_get_LocalName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663470);
			XName.NativeMethodInfoPtr_get_Namespace_Public_get_XNamespace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663471);
			XName.NativeMethodInfoPtr_get_NamespaceName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663472);
			XName.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663473);
			XName.NativeMethodInfoPtr_Get_Public_Static_XName_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663474);
			XName.NativeMethodInfoPtr_Get_Public_Static_XName_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663475);
			XName.NativeMethodInfoPtr_op_Implicit_Public_Static_XName_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663476);
			XName.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663477);
			XName.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663478);
			XName.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XName_XName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663479);
			XName.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XName_XName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663480);
			XName.NativeMethodInfoPtr_System_IEquatable_System_Xml_Linq_XName__Equals_Private_Virtual_Final_New_Boolean_XName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663481);
			XName.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663482);
			XName.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XName>.NativeClassPtr, 100663483);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00002198 File Offset: 0x00000398
		public XName(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00009A94 File Offset: 0x00007C94
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00009AC8 File Offset: 0x00007CC8
		public unsafe XNamespace _ns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XName.NativeFieldInfoPtr__ns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XName.NativeFieldInfoPtr__ns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00009AF0 File Offset: 0x00007CF0
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00009B19 File Offset: 0x00007D19
		public unsafe string _localName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XName.NativeFieldInfoPtr__localName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XName.NativeFieldInfoPtr__localName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00009B40 File Offset: 0x00007D40
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00009B68 File Offset: 0x00007D68
		public unsafe int _hashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XName.NativeFieldInfoPtr__hashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XName.NativeFieldInfoPtr__hashCode)) = value;
			}
		}

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeFieldInfoPtr__ns;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeFieldInfoPtr__localName;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeFieldInfoPtr__hashCode;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XNamespace_String_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_get_String_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_get_Namespace_Public_get_XNamespace_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceName_Public_get_String_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_XName_String_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_XName_String_String_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_XName_String_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XName_XName_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XName_XName_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_System_IEquatable_System_Xml_Linq_XName__Equals_Private_Virtual_Final_New_Boolean_XName_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
