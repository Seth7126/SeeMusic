using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x02000148 RID: 328
	public class EnumMap : ObjectMap
	{
		// Token: 0x06001A28 RID: 6696 RVA: 0x00091960 File Offset: 0x0008FB60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 521705, RefRangeEnd = 521706, XrefRangeStart = 521687, XrefRangeEnd = 521705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnumMap(Il2CppReferenceArray<EnumMap.EnumMapMember> members, bool isFlags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumMap>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(members);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMap.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_EnumMapMember_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06001A29 RID: 6697 RVA: 0x000919D8 File Offset: 0x0008FBD8
		public unsafe bool IsFlags
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMap.NativeMethodInfoPtr_get_IsFlags_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06001A2A RID: 6698 RVA: 0x00091A28 File Offset: 0x0008FC28
		public unsafe Il2CppStringArray EnumNames
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMap.NativeMethodInfoPtr_get_EnumNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001A2B RID: 6699 RVA: 0x00091A80 File Offset: 0x0008FC80
		public unsafe Il2CppStringArray XmlNames
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMap.NativeMethodInfoPtr_get_XmlNames_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06001A2C RID: 6700 RVA: 0x00091AD8 File Offset: 0x0008FCD8
		public unsafe Il2CppStructArray<long> Values
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMap.NativeMethodInfoPtr_get_Values_Public_get_Il2CppStructArray_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr3) : null;
			}
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x00091B30 File Offset: 0x0008FD30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 521722, RefRangeEnd = 521724, XrefRangeStart = 521706, XrefRangeEnd = 521722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetXmlName(string typeName, Object enumValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enumValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMap.NativeMethodInfoPtr_GetXmlName_Public_String_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x00091BAC File Offset: 0x0008FDAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 521729, RefRangeEnd = 521732, XrefRangeStart = 521724, XrefRangeEnd = 521729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetEnumName(string typeName, string xmlName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xmlName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMap.NativeMethodInfoPtr_GetEnumName_Public_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x00091C28 File Offset: 0x0008FE28
		// Note: this type is marked as 'beforefieldinit'.
		static EnumMap()
		{
			Il2CppClassPointerStore<EnumMap>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "EnumMap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumMap>.NativeClassPtr);
			EnumMap.NativeFieldInfoPtr__members = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, "_members");
			EnumMap.NativeFieldInfoPtr__isFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, "_isFlags");
			EnumMap.NativeFieldInfoPtr__enumNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, "_enumNames");
			EnumMap.NativeFieldInfoPtr__xmlNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, "_xmlNames");
			EnumMap.NativeFieldInfoPtr__values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, "_values");
			EnumMap.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_EnumMapMember_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, 100666984);
			EnumMap.NativeMethodInfoPtr_get_IsFlags_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, 100666985);
			EnumMap.NativeMethodInfoPtr_get_EnumNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, 100666986);
			EnumMap.NativeMethodInfoPtr_get_XmlNames_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, 100666987);
			EnumMap.NativeMethodInfoPtr_get_Values_Public_get_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, 100666988);
			EnumMap.NativeMethodInfoPtr_GetXmlName_Public_String_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, 100666989);
			EnumMap.NativeMethodInfoPtr_GetEnumName_Public_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, 100666990);
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x00090D94 File Offset: 0x0008EF94
		public EnumMap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06001A31 RID: 6705 RVA: 0x00091D48 File Offset: 0x0008FF48
		// (set) Token: 0x06001A32 RID: 6706 RVA: 0x00091D7C File Offset: 0x0008FF7C
		public unsafe Il2CppReferenceArray<EnumMap.EnumMapMember> _members
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.NativeFieldInfoPtr__members);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<EnumMap.EnumMapMember>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.NativeFieldInfoPtr__members), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06001A33 RID: 6707 RVA: 0x00091DA4 File Offset: 0x0008FFA4
		// (set) Token: 0x06001A34 RID: 6708 RVA: 0x00091DCC File Offset: 0x0008FFCC
		public unsafe bool _isFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.NativeFieldInfoPtr__isFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.NativeFieldInfoPtr__isFlags)) = value;
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06001A35 RID: 6709 RVA: 0x00091DF0 File Offset: 0x0008FFF0
		// (set) Token: 0x06001A36 RID: 6710 RVA: 0x00091E24 File Offset: 0x00090024
		public unsafe Il2CppStringArray _enumNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.NativeFieldInfoPtr__enumNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.NativeFieldInfoPtr__enumNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06001A37 RID: 6711 RVA: 0x00091E4C File Offset: 0x0009004C
		// (set) Token: 0x06001A38 RID: 6712 RVA: 0x00091E80 File Offset: 0x00090080
		public unsafe Il2CppStringArray _xmlNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.NativeFieldInfoPtr__xmlNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.NativeFieldInfoPtr__xmlNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06001A39 RID: 6713 RVA: 0x00091EA8 File Offset: 0x000900A8
		// (set) Token: 0x06001A3A RID: 6714 RVA: 0x00091EDC File Offset: 0x000900DC
		public unsafe Il2CppStructArray<long> _values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.NativeFieldInfoPtr__values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.NativeFieldInfoPtr__values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400154F RID: 5455
		private static readonly IntPtr NativeFieldInfoPtr__members;

		// Token: 0x04001550 RID: 5456
		private static readonly IntPtr NativeFieldInfoPtr__isFlags;

		// Token: 0x04001551 RID: 5457
		private static readonly IntPtr NativeFieldInfoPtr__enumNames;

		// Token: 0x04001552 RID: 5458
		private static readonly IntPtr NativeFieldInfoPtr__xmlNames;

		// Token: 0x04001553 RID: 5459
		private static readonly IntPtr NativeFieldInfoPtr__values;

		// Token: 0x04001554 RID: 5460
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_EnumMapMember_Boolean_0;

		// Token: 0x04001555 RID: 5461
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFlags_Public_get_Boolean_0;

		// Token: 0x04001556 RID: 5462
		private static readonly IntPtr NativeMethodInfoPtr_get_EnumNames_Public_get_Il2CppStringArray_0;

		// Token: 0x04001557 RID: 5463
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlNames_Public_get_Il2CppStringArray_0;

		// Token: 0x04001558 RID: 5464
		private static readonly IntPtr NativeMethodInfoPtr_get_Values_Public_get_Il2CppStructArray_1_Int64_0;

		// Token: 0x04001559 RID: 5465
		private static readonly IntPtr NativeMethodInfoPtr_GetXmlName_Public_String_String_Object_0;

		// Token: 0x0400155A RID: 5466
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumName_Public_String_String_String_0;

		// Token: 0x02000149 RID: 329
		public class EnumMapMember : Object
		{
			// Token: 0x06001A3B RID: 6715 RVA: 0x00091F04 File Offset: 0x00090104
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 521686, RefRangeEnd = 521687, XrefRangeStart = 521683, XrefRangeEnd = 521686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EnumMapMember(string xmlName, string enumName, long value)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumMap.EnumMapMember>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlName);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(enumName);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMap.EnumMapMember.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700086E RID: 2158
			// (get) Token: 0x06001A3C RID: 6716 RVA: 0x00091F94 File Offset: 0x00090194
			public unsafe string XmlName
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMap.EnumMapMember.NativeMethodInfoPtr_get_XmlName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x1700086F RID: 2159
			// (get) Token: 0x06001A3D RID: 6717 RVA: 0x00091FE0 File Offset: 0x000901E0
			public unsafe string EnumName
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMap.EnumMapMember.NativeMethodInfoPtr_get_EnumName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17000870 RID: 2160
			// (get) Token: 0x06001A3E RID: 6718 RVA: 0x0009202C File Offset: 0x0009022C
			public unsafe long Value
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMap.EnumMapMember.NativeMethodInfoPtr_get_Value_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001A3F RID: 6719 RVA: 0x0009207C File Offset: 0x0009027C
			// Note: this type is marked as 'beforefieldinit'.
			static EnumMapMember()
			{
				Il2CppClassPointerStore<EnumMap.EnumMapMember>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnumMap>.NativeClassPtr, "EnumMapMember");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumMap.EnumMapMember>.NativeClassPtr);
				EnumMap.EnumMapMember.NativeFieldInfoPtr__xmlName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumMap.EnumMapMember>.NativeClassPtr, "_xmlName");
				EnumMap.EnumMapMember.NativeFieldInfoPtr__enumName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumMap.EnumMapMember>.NativeClassPtr, "_enumName");
				EnumMap.EnumMapMember.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumMap.EnumMapMember>.NativeClassPtr, "_value");
				EnumMap.EnumMapMember.NativeMethodInfoPtr__ctor_Public_Void_String_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMap.EnumMapMember>.NativeClassPtr, 100666991);
				EnumMap.EnumMapMember.NativeMethodInfoPtr_get_XmlName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMap.EnumMapMember>.NativeClassPtr, 100666992);
				EnumMap.EnumMapMember.NativeMethodInfoPtr_get_EnumName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMap.EnumMapMember>.NativeClassPtr, 100666993);
				EnumMap.EnumMapMember.NativeMethodInfoPtr_get_Value_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMap.EnumMapMember>.NativeClassPtr, 100666994);
			}

			// Token: 0x06001A40 RID: 6720 RVA: 0x000021EC File Offset: 0x000003EC
			public EnumMapMember(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700086B RID: 2155
			// (get) Token: 0x06001A41 RID: 6721 RVA: 0x00092134 File Offset: 0x00090334
			// (set) Token: 0x06001A42 RID: 6722 RVA: 0x0009215D File Offset: 0x0009035D
			public unsafe string _xmlName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.EnumMapMember.NativeFieldInfoPtr__xmlName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.EnumMapMember.NativeFieldInfoPtr__xmlName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700086C RID: 2156
			// (get) Token: 0x06001A43 RID: 6723 RVA: 0x00092184 File Offset: 0x00090384
			// (set) Token: 0x06001A44 RID: 6724 RVA: 0x000921AD File Offset: 0x000903AD
			public unsafe string _enumName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.EnumMapMember.NativeFieldInfoPtr__enumName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.EnumMapMember.NativeFieldInfoPtr__enumName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700086D RID: 2157
			// (get) Token: 0x06001A45 RID: 6725 RVA: 0x000921D4 File Offset: 0x000903D4
			// (set) Token: 0x06001A46 RID: 6726 RVA: 0x000921FC File Offset: 0x000903FC
			public unsafe long _value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.EnumMapMember.NativeFieldInfoPtr__value);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumMap.EnumMapMember.NativeFieldInfoPtr__value)) = value;
				}
			}

			// Token: 0x0400155B RID: 5467
			private static readonly IntPtr NativeFieldInfoPtr__xmlName;

			// Token: 0x0400155C RID: 5468
			private static readonly IntPtr NativeFieldInfoPtr__enumName;

			// Token: 0x0400155D RID: 5469
			private static readonly IntPtr NativeFieldInfoPtr__value;

			// Token: 0x0400155E RID: 5470
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Int64_0;

			// Token: 0x0400155F RID: 5471
			private static readonly IntPtr NativeMethodInfoPtr_get_XmlName_Public_get_String_0;

			// Token: 0x04001560 RID: 5472
			private static readonly IntPtr NativeMethodInfoPtr_get_EnumName_Public_get_String_0;

			// Token: 0x04001561 RID: 5473
			private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Int64_0;
		}
	}
}
