using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Metadata
{
	// Token: 0x02000476 RID: 1142
	public sealed class SoapFieldAttribute : SoapAttribute
	{
		// Token: 0x06003725 RID: 14117 RVA: 0x00132DEC File Offset: 0x00130FEC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoapFieldAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoapFieldAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapFieldAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06003726 RID: 14118 RVA: 0x00132E38 File Offset: 0x00131038
		public unsafe string XmlElementName
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapFieldAttribute.NativeMethodInfoPtr_get_XmlElementName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003727 RID: 14119 RVA: 0x00132E84 File Offset: 0x00131084
		[CallerCount(0)]
		public unsafe bool IsInteropXmlElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapFieldAttribute.NativeMethodInfoPtr_IsInteropXmlElement_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x00132ED4 File Offset: 0x001310D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324132, XrefRangeEnd = 1324135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetReflectionObject(Object reflectionObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reflectionObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoapFieldAttribute.NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x00132F30 File Offset: 0x00131130
		// Note: this type is marked as 'beforefieldinit'.
		static SoapFieldAttribute()
		{
			Il2CppClassPointerStore<SoapFieldAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Metadata", "SoapFieldAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoapFieldAttribute>.NativeClassPtr);
			SoapFieldAttribute.NativeFieldInfoPtr__elementName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapFieldAttribute>.NativeClassPtr, "_elementName");
			SoapFieldAttribute.NativeFieldInfoPtr__isElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoapFieldAttribute>.NativeClassPtr, "_isElement");
			SoapFieldAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapFieldAttribute>.NativeClassPtr, 100671005);
			SoapFieldAttribute.NativeMethodInfoPtr_get_XmlElementName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapFieldAttribute>.NativeClassPtr, 100671006);
			SoapFieldAttribute.NativeMethodInfoPtr_IsInteropXmlElement_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapFieldAttribute>.NativeClassPtr, 100671007);
			SoapFieldAttribute.NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoapFieldAttribute>.NativeClassPtr, 100671008);
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x00132FD8 File Offset: 0x001311D8
		public SoapFieldAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x0600372B RID: 14123 RVA: 0x00132FE4 File Offset: 0x001311E4
		// (set) Token: 0x0600372C RID: 14124 RVA: 0x0013300D File Offset: 0x0013120D
		public unsafe string _elementName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapFieldAttribute.NativeFieldInfoPtr__elementName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapFieldAttribute.NativeFieldInfoPtr__elementName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x0600372D RID: 14125 RVA: 0x00133034 File Offset: 0x00131234
		// (set) Token: 0x0600372E RID: 14126 RVA: 0x0013305C File Offset: 0x0013125C
		public unsafe bool _isElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapFieldAttribute.NativeFieldInfoPtr__isElement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoapFieldAttribute.NativeFieldInfoPtr__isElement)) = value;
			}
		}

		// Token: 0x04002F99 RID: 12185
		private static readonly IntPtr NativeFieldInfoPtr__elementName;

		// Token: 0x04002F9A RID: 12186
		private static readonly IntPtr NativeFieldInfoPtr__isElement;

		// Token: 0x04002F9B RID: 12187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002F9C RID: 12188
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlElementName_Public_get_String_0;

		// Token: 0x04002F9D RID: 12189
		private static readonly IntPtr NativeMethodInfoPtr_IsInteropXmlElement_Public_Boolean_0;

		// Token: 0x04002F9E RID: 12190
		private static readonly IntPtr NativeMethodInfoPtr_SetReflectionObject_Internal_Virtual_Void_Object_0;
	}
}
