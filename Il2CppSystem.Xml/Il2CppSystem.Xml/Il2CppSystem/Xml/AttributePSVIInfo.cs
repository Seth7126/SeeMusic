using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Xml
{
	// Token: 0x0200008A RID: 138
	public class AttributePSVIInfo : Object
	{
		// Token: 0x06000CA2 RID: 3234 RVA: 0x00046F5C File Offset: 0x0004515C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 503098, RefRangeEnd = 503099, XrefRangeStart = 503091, XrefRangeEnd = 503098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AttributePSVIInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AttributePSVIInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributePSVIInfo.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00046FA8 File Offset: 0x000451A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 503107, RefRangeEnd = 503108, XrefRangeStart = 503099, XrefRangeEnd = 503107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributePSVIInfo.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00046FEC File Offset: 0x000451EC
		// Note: this type is marked as 'beforefieldinit'.
		static AttributePSVIInfo()
		{
			Il2CppClassPointerStore<AttributePSVIInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "AttributePSVIInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AttributePSVIInfo>.NativeClassPtr);
			AttributePSVIInfo.NativeFieldInfoPtr_localName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributePSVIInfo>.NativeClassPtr, "localName");
			AttributePSVIInfo.NativeFieldInfoPtr_namespaceUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributePSVIInfo>.NativeClassPtr, "namespaceUri");
			AttributePSVIInfo.NativeFieldInfoPtr_typedAttributeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributePSVIInfo>.NativeClassPtr, "typedAttributeValue");
			AttributePSVIInfo.NativeFieldInfoPtr_attributeSchemaInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributePSVIInfo>.NativeClassPtr, "attributeSchemaInfo");
			AttributePSVIInfo.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributePSVIInfo>.NativeClassPtr, 100665089);
			AttributePSVIInfo.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributePSVIInfo>.NativeClassPtr, 100665090);
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x000021EC File Offset: 0x000003EC
		public AttributePSVIInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x00047094 File Offset: 0x00045294
		// (set) Token: 0x06000CA7 RID: 3239 RVA: 0x000470BD File Offset: 0x000452BD
		public unsafe string localName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributePSVIInfo.NativeFieldInfoPtr_localName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributePSVIInfo.NativeFieldInfoPtr_localName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x000470E4 File Offset: 0x000452E4
		// (set) Token: 0x06000CA9 RID: 3241 RVA: 0x0004710D File Offset: 0x0004530D
		public unsafe string namespaceUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributePSVIInfo.NativeFieldInfoPtr_namespaceUri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributePSVIInfo.NativeFieldInfoPtr_namespaceUri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x00047134 File Offset: 0x00045334
		// (set) Token: 0x06000CAB RID: 3243 RVA: 0x00047168 File Offset: 0x00045368
		public unsafe Object typedAttributeValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributePSVIInfo.NativeFieldInfoPtr_typedAttributeValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributePSVIInfo.NativeFieldInfoPtr_typedAttributeValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x00047190 File Offset: 0x00045390
		// (set) Token: 0x06000CAD RID: 3245 RVA: 0x000471C4 File Offset: 0x000453C4
		public unsafe XmlSchemaInfo attributeSchemaInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributePSVIInfo.NativeFieldInfoPtr_attributeSchemaInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributePSVIInfo.NativeFieldInfoPtr_attributeSchemaInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeFieldInfoPtr_localName;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeFieldInfoPtr_namespaceUri;

		// Token: 0x04000AE6 RID: 2790
		private static readonly IntPtr NativeFieldInfoPtr_typedAttributeValue;

		// Token: 0x04000AE7 RID: 2791
		private static readonly IntPtr NativeFieldInfoPtr_attributeSchemaInfo;

		// Token: 0x04000AE8 RID: 2792
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000AE9 RID: 2793
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;
	}
}
