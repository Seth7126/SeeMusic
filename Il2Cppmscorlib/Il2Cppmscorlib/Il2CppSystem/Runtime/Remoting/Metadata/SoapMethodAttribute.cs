using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Metadata
{
	// Token: 0x02000477 RID: 1143
	public sealed class SoapMethodAttribute : SoapAttribute
	{
		// Token: 0x0600372F RID: 14127 RVA: 0x00133080 File Offset: 0x00131280
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoapMethodAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapMethodAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06003730 RID: 14128 RVA: 0x001330CC File Offset: 0x001312CC
		public unsafe override bool UseAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapMethodAttribute.NativeMethodInfoPtr_get_UseAttribute_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06003731 RID: 14129 RVA: 0x0013311C File Offset: 0x0013131C
		public unsafe override string XmlNamespace
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapMethodAttribute.NativeMethodInfoPtr_get_XmlNamespace_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003732 RID: 14130 RVA: 0x00133168 File Offset: 0x00131368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324135, XrefRangeEnd = 1324200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetReflectionObject(Object reflectionObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reflectionObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapMethodAttribute.NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003733 RID: 14131 RVA: 0x001331C4 File Offset: 0x001313C4
		// Note: this type is marked as 'beforefieldinit'.
		static SoapMethodAttribute()
		{
			Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Metadata", "SoapMethodAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr);
			SoapMethodAttribute.NativeFieldInfoPtr__responseElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr, "_responseElement");
			SoapMethodAttribute.NativeFieldInfoPtr__responseNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr, "_responseNamespace");
			SoapMethodAttribute.NativeFieldInfoPtr__returnElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr, "_returnElement");
			SoapMethodAttribute.NativeFieldInfoPtr__soapAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr, "_soapAction");
			SoapMethodAttribute.NativeFieldInfoPtr__useAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr, "_useAttribute");
			SoapMethodAttribute.NativeFieldInfoPtr__namespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr, "_namespace");
			SoapMethodAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr, 100671009);
			SoapMethodAttribute.NativeMethodInfoPtr_get_UseAttribute_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr, 100671010);
			SoapMethodAttribute.NativeMethodInfoPtr_get_XmlNamespace_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr, 100671011);
			SoapMethodAttribute.NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapMethodAttribute>.NativeClassPtr, 100671012);
		}

		// Token: 0x06003734 RID: 14132 RVA: 0x00132FD8 File Offset: 0x001311D8
		public SoapMethodAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06003735 RID: 14133 RVA: 0x001332BC File Offset: 0x001314BC
		// (set) Token: 0x06003736 RID: 14134 RVA: 0x001332E5 File Offset: 0x001314E5
		public unsafe string _responseElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__responseElement);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__responseElement), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06003737 RID: 14135 RVA: 0x0013330C File Offset: 0x0013150C
		// (set) Token: 0x06003738 RID: 14136 RVA: 0x00133335 File Offset: 0x00131535
		public unsafe string _responseNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__responseNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__responseNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06003739 RID: 14137 RVA: 0x0013335C File Offset: 0x0013155C
		// (set) Token: 0x0600373A RID: 14138 RVA: 0x00133385 File Offset: 0x00131585
		public unsafe string _returnElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__returnElement);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__returnElement), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x0600373B RID: 14139 RVA: 0x001333AC File Offset: 0x001315AC
		// (set) Token: 0x0600373C RID: 14140 RVA: 0x001333D5 File Offset: 0x001315D5
		public unsafe string _soapAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__soapAction);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__soapAction), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x0600373D RID: 14141 RVA: 0x001333FC File Offset: 0x001315FC
		// (set) Token: 0x0600373E RID: 14142 RVA: 0x00133424 File Offset: 0x00131624
		public new unsafe bool _useAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__useAttribute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__useAttribute)) = value;
			}
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x0600373F RID: 14143 RVA: 0x00133448 File Offset: 0x00131648
		// (set) Token: 0x06003740 RID: 14144 RVA: 0x00133471 File Offset: 0x00131671
		public unsafe string _namespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__namespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapMethodAttribute.NativeFieldInfoPtr__namespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04002F9F RID: 12191
		private static readonly IntPtr NativeFieldInfoPtr__responseElement;

		// Token: 0x04002FA0 RID: 12192
		private static readonly IntPtr NativeFieldInfoPtr__responseNamespace;

		// Token: 0x04002FA1 RID: 12193
		private static readonly IntPtr NativeFieldInfoPtr__returnElement;

		// Token: 0x04002FA2 RID: 12194
		private static readonly IntPtr NativeFieldInfoPtr__soapAction;

		// Token: 0x04002FA3 RID: 12195
		private static readonly IntPtr NativeFieldInfoPtr__useAttribute;

		// Token: 0x04002FA4 RID: 12196
		private static readonly IntPtr NativeFieldInfoPtr__namespace;

		// Token: 0x04002FA5 RID: 12197
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002FA6 RID: 12198
		private static readonly IntPtr NativeMethodInfoPtr_get_UseAttribute_Public_Virtual_get_Boolean_0;

		// Token: 0x04002FA7 RID: 12199
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlNamespace_Public_Virtual_get_String_0;

		// Token: 0x04002FA8 RID: 12200
		private static readonly IntPtr NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_Void_Object_0;
	}
}
