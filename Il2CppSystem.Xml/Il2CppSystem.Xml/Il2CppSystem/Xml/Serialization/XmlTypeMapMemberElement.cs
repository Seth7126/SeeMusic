using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200013D RID: 317
	public class XmlTypeMapMemberElement : XmlTypeMapMember
	{
		// Token: 0x0600197F RID: 6527 RVA: 0x0008E5F0 File Offset: 0x0008C7F0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 521118, RefRangeEnd = 521124, XrefRangeStart = 521117, XrefRangeEnd = 521118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapMemberElement()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberElement.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001980 RID: 6528 RVA: 0x0008E63C File Offset: 0x0008C83C
		// (set) Token: 0x06001981 RID: 6529 RVA: 0x0008E694 File Offset: 0x0008C894
		public unsafe XmlTypeMapElementInfoList ElementInfo
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 521129, RefRangeEnd = 521135, XrefRangeStart = 521124, XrefRangeEnd = 521129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberElement.NativeMethodInfoPtr_get_ElementInfo_Public_get_XmlTypeMapElementInfoList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapElementInfoList>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberElement.NativeMethodInfoPtr_set_ElementInfo_Public_set_Void_XmlTypeMapElementInfoList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06001982 RID: 6530 RVA: 0x0008E6F0 File Offset: 0x0008C8F0
		// (set) Token: 0x06001983 RID: 6531 RVA: 0x0008E73C File Offset: 0x0008C93C
		public unsafe string ChoiceMember
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberElement.NativeMethodInfoPtr_get_ChoiceMember_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberElement.NativeMethodInfoPtr_set_ChoiceMember_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06001984 RID: 6532 RVA: 0x0008E798 File Offset: 0x0008C998
		// (set) Token: 0x06001985 RID: 6533 RVA: 0x0008E7F0 File Offset: 0x0008C9F0
		public unsafe TypeData ChoiceTypeData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberElement.NativeMethodInfoPtr_get_ChoiceTypeData_Public_get_TypeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberElement.NativeMethodInfoPtr_set_ChoiceTypeData_Public_set_Void_TypeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x0008E84C File Offset: 0x0008CA4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 521175, RefRangeEnd = 521176, XrefRangeStart = 521135, XrefRangeEnd = 521175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTypeMapElementInfo FindElement(Object ob, Object memberValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ob);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberElement.NativeMethodInfoPtr_FindElement_Public_XmlTypeMapElementInfo_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTypeMapElementInfo>(intPtr3) : null;
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x0008E8D4 File Offset: 0x0008CAD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 521176, XrefRangeEnd = 521177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetChoice(Object ob, Object choice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ob);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(choice);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberElement.NativeMethodInfoPtr_SetChoice_Public_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06001988 RID: 6536 RVA: 0x0008E948 File Offset: 0x0008CB48
		// (set) Token: 0x06001989 RID: 6537 RVA: 0x0008E998 File Offset: 0x0008CB98
		public unsafe bool IsXmlTextCollector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberElement.NativeMethodInfoPtr_get_IsXmlTextCollector_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTypeMapMemberElement.NativeMethodInfoPtr_set_IsXmlTextCollector_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x0008E9EC File Offset: 0x0008CBEC
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTypeMapMemberElement()
		{
			Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlTypeMapMemberElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr);
			XmlTypeMapMemberElement.NativeFieldInfoPtr__elementInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, "_elementInfo");
			XmlTypeMapMemberElement.NativeFieldInfoPtr__choiceMember = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, "_choiceMember");
			XmlTypeMapMemberElement.NativeFieldInfoPtr__isTextCollector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, "_isTextCollector");
			XmlTypeMapMemberElement.NativeFieldInfoPtr__choiceTypeData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, "_choiceTypeData");
			XmlTypeMapMemberElement.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, 100666909);
			XmlTypeMapMemberElement.NativeMethodInfoPtr_get_ElementInfo_Public_get_XmlTypeMapElementInfoList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, 100666910);
			XmlTypeMapMemberElement.NativeMethodInfoPtr_set_ElementInfo_Public_set_Void_XmlTypeMapElementInfoList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, 100666911);
			XmlTypeMapMemberElement.NativeMethodInfoPtr_get_ChoiceMember_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, 100666912);
			XmlTypeMapMemberElement.NativeMethodInfoPtr_set_ChoiceMember_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, 100666913);
			XmlTypeMapMemberElement.NativeMethodInfoPtr_get_ChoiceTypeData_Public_get_TypeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, 100666914);
			XmlTypeMapMemberElement.NativeMethodInfoPtr_set_ChoiceTypeData_Public_set_Void_TypeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, 100666915);
			XmlTypeMapMemberElement.NativeMethodInfoPtr_FindElement_Public_XmlTypeMapElementInfo_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, 100666916);
			XmlTypeMapMemberElement.NativeMethodInfoPtr_SetChoice_Public_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, 100666917);
			XmlTypeMapMemberElement.NativeMethodInfoPtr_get_IsXmlTextCollector_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, 100666918);
			XmlTypeMapMemberElement.NativeMethodInfoPtr_set_IsXmlTextCollector_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTypeMapMemberElement>.NativeClassPtr, 100666919);
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x0008E49C File Offset: 0x0008C69C
		public XmlTypeMapMemberElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x0600198C RID: 6540 RVA: 0x0008EB48 File Offset: 0x0008CD48
		// (set) Token: 0x0600198D RID: 6541 RVA: 0x0008EB7C File Offset: 0x0008CD7C
		public unsafe XmlTypeMapElementInfoList _elementInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberElement.NativeFieldInfoPtr__elementInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTypeMapElementInfoList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberElement.NativeFieldInfoPtr__elementInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x0008EBA4 File Offset: 0x0008CDA4
		// (set) Token: 0x0600198F RID: 6543 RVA: 0x0008EBCD File Offset: 0x0008CDCD
		public unsafe string _choiceMember
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberElement.NativeFieldInfoPtr__choiceMember);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberElement.NativeFieldInfoPtr__choiceMember), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06001990 RID: 6544 RVA: 0x0008EBF4 File Offset: 0x0008CDF4
		// (set) Token: 0x06001991 RID: 6545 RVA: 0x0008EC1C File Offset: 0x0008CE1C
		public unsafe bool _isTextCollector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberElement.NativeFieldInfoPtr__isTextCollector);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberElement.NativeFieldInfoPtr__isTextCollector)) = value;
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001992 RID: 6546 RVA: 0x0008EC40 File Offset: 0x0008CE40
		// (set) Token: 0x06001993 RID: 6547 RVA: 0x0008EC74 File Offset: 0x0008CE74
		public unsafe TypeData _choiceTypeData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberElement.NativeFieldInfoPtr__choiceTypeData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTypeMapMemberElement.NativeFieldInfoPtr__choiceTypeData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040014E0 RID: 5344
		private static readonly IntPtr NativeFieldInfoPtr__elementInfo;

		// Token: 0x040014E1 RID: 5345
		private static readonly IntPtr NativeFieldInfoPtr__choiceMember;

		// Token: 0x040014E2 RID: 5346
		private static readonly IntPtr NativeFieldInfoPtr__isTextCollector;

		// Token: 0x040014E3 RID: 5347
		private static readonly IntPtr NativeFieldInfoPtr__choiceTypeData;

		// Token: 0x040014E4 RID: 5348
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040014E5 RID: 5349
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementInfo_Public_get_XmlTypeMapElementInfoList_0;

		// Token: 0x040014E6 RID: 5350
		private static readonly IntPtr NativeMethodInfoPtr_set_ElementInfo_Public_set_Void_XmlTypeMapElementInfoList_0;

		// Token: 0x040014E7 RID: 5351
		private static readonly IntPtr NativeMethodInfoPtr_get_ChoiceMember_Public_get_String_0;

		// Token: 0x040014E8 RID: 5352
		private static readonly IntPtr NativeMethodInfoPtr_set_ChoiceMember_Public_set_Void_String_0;

		// Token: 0x040014E9 RID: 5353
		private static readonly IntPtr NativeMethodInfoPtr_get_ChoiceTypeData_Public_get_TypeData_0;

		// Token: 0x040014EA RID: 5354
		private static readonly IntPtr NativeMethodInfoPtr_set_ChoiceTypeData_Public_set_Void_TypeData_0;

		// Token: 0x040014EB RID: 5355
		private static readonly IntPtr NativeMethodInfoPtr_FindElement_Public_XmlTypeMapElementInfo_Object_Object_0;

		// Token: 0x040014EC RID: 5356
		private static readonly IntPtr NativeMethodInfoPtr_SetChoice_Public_Void_Object_Object_0;

		// Token: 0x040014ED RID: 5357
		private static readonly IntPtr NativeMethodInfoPtr_get_IsXmlTextCollector_Public_get_Boolean_0;

		// Token: 0x040014EE RID: 5358
		private static readonly IntPtr NativeMethodInfoPtr_set_IsXmlTextCollector_Public_set_Void_Boolean_0;
	}
}
