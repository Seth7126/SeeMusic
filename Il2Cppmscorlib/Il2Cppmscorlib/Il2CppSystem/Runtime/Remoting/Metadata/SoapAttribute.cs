using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Metadata
{
	// Token: 0x02000475 RID: 1141
	public class SoapAttribute : Attribute
	{
		// Token: 0x06003719 RID: 14105 RVA: 0x00132AD4 File Offset: 0x00130CD4
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoapAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoapAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x0600371A RID: 14106 RVA: 0x00132B20 File Offset: 0x00130D20
		public unsafe virtual bool UseAttribute
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SoapAttribute.NativeMethodInfoPtr_get_UseAttribute_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x0600371B RID: 14107 RVA: 0x00132B7C File Offset: 0x00130D7C
		public unsafe virtual string XmlNamespace
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SoapAttribute.NativeMethodInfoPtr_get_XmlNamespace_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x00132BD4 File Offset: 0x00130DD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetReflectionObject(Object reflectionObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reflectionObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SoapAttribute.NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600371D RID: 14109 RVA: 0x00132C38 File Offset: 0x00130E38
		// Note: this type is marked as 'beforefieldinit'.
		static SoapAttribute()
		{
			Il2CppClassPointerStore<SoapAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Metadata", "SoapAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoapAttribute>.NativeClassPtr);
			SoapAttribute.NativeFieldInfoPtr__useAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapAttribute>.NativeClassPtr, "_useAttribute");
			SoapAttribute.NativeFieldInfoPtr_ProtXmlNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapAttribute>.NativeClassPtr, "ProtXmlNamespace");
			SoapAttribute.NativeFieldInfoPtr_ReflectInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapAttribute>.NativeClassPtr, "ReflectInfo");
			SoapAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapAttribute>.NativeClassPtr, 100671001);
			SoapAttribute.NativeMethodInfoPtr_get_UseAttribute_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapAttribute>.NativeClassPtr, 100671002);
			SoapAttribute.NativeMethodInfoPtr_get_XmlNamespace_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapAttribute>.NativeClassPtr, 100671003);
			SoapAttribute.NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapAttribute>.NativeClassPtr, 100671004);
		}

		// Token: 0x0600371E RID: 14110 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public SoapAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x0600371F RID: 14111 RVA: 0x00132CF4 File Offset: 0x00130EF4
		// (set) Token: 0x06003720 RID: 14112 RVA: 0x00132D1C File Offset: 0x00130F1C
		public unsafe bool _useAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapAttribute.NativeFieldInfoPtr__useAttribute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapAttribute.NativeFieldInfoPtr__useAttribute)) = value;
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06003721 RID: 14113 RVA: 0x00132D40 File Offset: 0x00130F40
		// (set) Token: 0x06003722 RID: 14114 RVA: 0x00132D69 File Offset: 0x00130F69
		public unsafe string ProtXmlNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapAttribute.NativeFieldInfoPtr_ProtXmlNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapAttribute.NativeFieldInfoPtr_ProtXmlNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06003723 RID: 14115 RVA: 0x00132D90 File Offset: 0x00130F90
		// (set) Token: 0x06003724 RID: 14116 RVA: 0x00132DC4 File Offset: 0x00130FC4
		public unsafe Object ReflectInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapAttribute.NativeFieldInfoPtr_ReflectInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapAttribute.NativeFieldInfoPtr_ReflectInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002F92 RID: 12178
		private static readonly IntPtr NativeFieldInfoPtr__useAttribute;

		// Token: 0x04002F93 RID: 12179
		private static readonly IntPtr NativeFieldInfoPtr_ProtXmlNamespace;

		// Token: 0x04002F94 RID: 12180
		private static readonly IntPtr NativeFieldInfoPtr_ReflectInfo;

		// Token: 0x04002F95 RID: 12181
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002F96 RID: 12182
		private static readonly IntPtr NativeMethodInfoPtr_get_UseAttribute_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04002F97 RID: 12183
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlNamespace_Public_Virtual_New_get_String_0;

		// Token: 0x04002F98 RID: 12184
		private static readonly IntPtr NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_New_Void_Object_0;
	}
}
