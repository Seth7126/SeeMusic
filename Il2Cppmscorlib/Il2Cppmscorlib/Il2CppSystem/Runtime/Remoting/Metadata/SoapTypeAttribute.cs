using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Metadata
{
	// Token: 0x02000479 RID: 1145
	public sealed class SoapTypeAttribute : SoapAttribute
	{
		// Token: 0x06003744 RID: 14148 RVA: 0x0013351C File Offset: 0x0013171C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoapTypeAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06003745 RID: 14149 RVA: 0x00133568 File Offset: 0x00131768
		public unsafe override bool UseAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapTypeAttribute.NativeMethodInfoPtr_get_UseAttribute_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06003746 RID: 14150 RVA: 0x001335B8 File Offset: 0x001317B8
		public unsafe string XmlElementName
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapTypeAttribute.NativeMethodInfoPtr_get_XmlElementName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06003747 RID: 14151 RVA: 0x00133604 File Offset: 0x00131804
		public unsafe override string XmlNamespace
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapTypeAttribute.NativeMethodInfoPtr_get_XmlNamespace_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06003748 RID: 14152 RVA: 0x00133650 File Offset: 0x00131850
		public unsafe string XmlTypeName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapTypeAttribute.NativeMethodInfoPtr_get_XmlTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06003749 RID: 14153 RVA: 0x0013369C File Offset: 0x0013189C
		public unsafe string XmlTypeNamespace
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapTypeAttribute.NativeMethodInfoPtr_get_XmlTypeNamespace_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x0600374A RID: 14154 RVA: 0x001336E8 File Offset: 0x001318E8
		public unsafe bool IsInteropXmlElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapTypeAttribute.NativeMethodInfoPtr_get_IsInteropXmlElement_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x0600374B RID: 14155 RVA: 0x00133738 File Offset: 0x00131938
		public unsafe bool IsInteropXmlType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapTypeAttribute.NativeMethodInfoPtr_get_IsInteropXmlType_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600374C RID: 14156 RVA: 0x00133788 File Offset: 0x00131988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324200, XrefRangeEnd = 1324219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetReflectionObject(Object reflectionObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reflectionObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapTypeAttribute.NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x001337E4 File Offset: 0x001319E4
		// Note: this type is marked as 'beforefieldinit'.
		static SoapTypeAttribute()
		{
			Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Metadata", "SoapTypeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr);
			SoapTypeAttribute.NativeFieldInfoPtr__useAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, "_useAttribute");
			SoapTypeAttribute.NativeFieldInfoPtr__xmlElementName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, "_xmlElementName");
			SoapTypeAttribute.NativeFieldInfoPtr__xmlNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, "_xmlNamespace");
			SoapTypeAttribute.NativeFieldInfoPtr__xmlTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, "_xmlTypeName");
			SoapTypeAttribute.NativeFieldInfoPtr__xmlTypeNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, "_xmlTypeNamespace");
			SoapTypeAttribute.NativeFieldInfoPtr__isType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, "_isType");
			SoapTypeAttribute.NativeFieldInfoPtr__isElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, "_isElement");
			SoapTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, 100671014);
			SoapTypeAttribute.NativeMethodInfoPtr_get_UseAttribute_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, 100671015);
			SoapTypeAttribute.NativeMethodInfoPtr_get_XmlElementName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, 100671016);
			SoapTypeAttribute.NativeMethodInfoPtr_get_XmlNamespace_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, 100671017);
			SoapTypeAttribute.NativeMethodInfoPtr_get_XmlTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, 100671018);
			SoapTypeAttribute.NativeMethodInfoPtr_get_XmlTypeNamespace_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, 100671019);
			SoapTypeAttribute.NativeMethodInfoPtr_get_IsInteropXmlElement_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, 100671020);
			SoapTypeAttribute.NativeMethodInfoPtr_get_IsInteropXmlType_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, 100671021);
			SoapTypeAttribute.NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapTypeAttribute>.NativeClassPtr, 100671022);
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x00132FD8 File Offset: 0x001311D8
		public SoapTypeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x0600374F RID: 14159 RVA: 0x00133954 File Offset: 0x00131B54
		// (set) Token: 0x06003750 RID: 14160 RVA: 0x0013397C File Offset: 0x00131B7C
		public new unsafe bool _useAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__useAttribute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__useAttribute)) = value;
			}
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06003751 RID: 14161 RVA: 0x001339A0 File Offset: 0x00131BA0
		// (set) Token: 0x06003752 RID: 14162 RVA: 0x001339C9 File Offset: 0x00131BC9
		public unsafe string _xmlElementName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__xmlElementName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__xmlElementName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06003753 RID: 14163 RVA: 0x001339F0 File Offset: 0x00131BF0
		// (set) Token: 0x06003754 RID: 14164 RVA: 0x00133A19 File Offset: 0x00131C19
		public unsafe string _xmlNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__xmlNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__xmlNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06003755 RID: 14165 RVA: 0x00133A40 File Offset: 0x00131C40
		// (set) Token: 0x06003756 RID: 14166 RVA: 0x00133A69 File Offset: 0x00131C69
		public unsafe string _xmlTypeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__xmlTypeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__xmlTypeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06003757 RID: 14167 RVA: 0x00133A90 File Offset: 0x00131C90
		// (set) Token: 0x06003758 RID: 14168 RVA: 0x00133AB9 File Offset: 0x00131CB9
		public unsafe string _xmlTypeNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__xmlTypeNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__xmlTypeNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06003759 RID: 14169 RVA: 0x00133AE0 File Offset: 0x00131CE0
		// (set) Token: 0x0600375A RID: 14170 RVA: 0x00133B08 File Offset: 0x00131D08
		public unsafe bool _isType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__isType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__isType)) = value;
			}
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x0600375B RID: 14171 RVA: 0x00133B2C File Offset: 0x00131D2C
		// (set) Token: 0x0600375C RID: 14172 RVA: 0x00133B54 File Offset: 0x00131D54
		public unsafe bool _isElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__isElement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapTypeAttribute.NativeFieldInfoPtr__isElement)) = value;
			}
		}

		// Token: 0x04002FAA RID: 12202
		private static readonly IntPtr NativeFieldInfoPtr__useAttribute;

		// Token: 0x04002FAB RID: 12203
		private static readonly IntPtr NativeFieldInfoPtr__xmlElementName;

		// Token: 0x04002FAC RID: 12204
		private static readonly IntPtr NativeFieldInfoPtr__xmlNamespace;

		// Token: 0x04002FAD RID: 12205
		private static readonly IntPtr NativeFieldInfoPtr__xmlTypeName;

		// Token: 0x04002FAE RID: 12206
		private static readonly IntPtr NativeFieldInfoPtr__xmlTypeNamespace;

		// Token: 0x04002FAF RID: 12207
		private static readonly IntPtr NativeFieldInfoPtr__isType;

		// Token: 0x04002FB0 RID: 12208
		private static readonly IntPtr NativeFieldInfoPtr__isElement;

		// Token: 0x04002FB1 RID: 12209
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002FB2 RID: 12210
		private static readonly IntPtr NativeMethodInfoPtr_get_UseAttribute_Public_Virtual_get_Boolean_0;

		// Token: 0x04002FB3 RID: 12211
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlElementName_Public_get_String_0;

		// Token: 0x04002FB4 RID: 12212
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlNamespace_Public_Virtual_get_String_0;

		// Token: 0x04002FB5 RID: 12213
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlTypeName_Public_get_String_0;

		// Token: 0x04002FB6 RID: 12214
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlTypeNamespace_Public_get_String_0;

		// Token: 0x04002FB7 RID: 12215
		private static readonly IntPtr NativeMethodInfoPtr_get_IsInteropXmlElement_Internal_get_Boolean_0;

		// Token: 0x04002FB8 RID: 12216
		private static readonly IntPtr NativeMethodInfoPtr_get_IsInteropXmlType_Internal_get_Boolean_0;

		// Token: 0x04002FB9 RID: 12217
		private static readonly IntPtr NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_Void_Object_0;
	}
}
