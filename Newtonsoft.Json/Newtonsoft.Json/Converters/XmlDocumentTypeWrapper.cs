using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000138 RID: 312
	public class XmlDocumentTypeWrapper : XmlNodeWrapper
	{
		// Token: 0x06000FF6 RID: 4086 RVA: 0x0005A9A8 File Offset: 0x00058BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlDocumentTypeWrapper(XmlDocumentType documentType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDocumentTypeWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(documentType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocumentTypeWrapper.NativeMethodInfoPtr__ctor_Public_Void_XmlDocumentType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x0005AA0C File Offset: 0x00058C0C
		public unsafe virtual string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899749, XrefRangeEnd = 899750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocumentTypeWrapper.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x0005AA58 File Offset: 0x00058C58
		public unsafe virtual string System
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocumentTypeWrapper.NativeMethodInfoPtr_get_System_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x0005AAA4 File Offset: 0x00058CA4
		public unsafe virtual string Public
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocumentTypeWrapper.NativeMethodInfoPtr_get_Public_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x0005AAF0 File Offset: 0x00058CF0
		public unsafe virtual string InternalSubset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDocumentTypeWrapper.NativeMethodInfoPtr_get_InternalSubset_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0005AB3C File Offset: 0x00058D3C
		public unsafe override string LocalName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899750, XrefRangeEnd = 899752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlDocumentTypeWrapper.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0005AB94 File Offset: 0x00058D94
		// Note: this type is marked as 'beforefieldinit'.
		static XmlDocumentTypeWrapper()
		{
			Il2CppClassPointerStore<XmlDocumentTypeWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "XmlDocumentTypeWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDocumentTypeWrapper>.NativeClassPtr);
			XmlDocumentTypeWrapper.NativeFieldInfoPtr__documentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDocumentTypeWrapper>.NativeClassPtr, "_documentType");
			XmlDocumentTypeWrapper.NativeMethodInfoPtr__ctor_Public_Void_XmlDocumentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocumentTypeWrapper>.NativeClassPtr, 100665494);
			XmlDocumentTypeWrapper.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocumentTypeWrapper>.NativeClassPtr, 100665495);
			XmlDocumentTypeWrapper.NativeMethodInfoPtr_get_System_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocumentTypeWrapper>.NativeClassPtr, 100665496);
			XmlDocumentTypeWrapper.NativeMethodInfoPtr_get_Public_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocumentTypeWrapper>.NativeClassPtr, 100665497);
			XmlDocumentTypeWrapper.NativeMethodInfoPtr_get_InternalSubset_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocumentTypeWrapper>.NativeClassPtr, 100665498);
			XmlDocumentTypeWrapper.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDocumentTypeWrapper>.NativeClassPtr, 100665499);
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0005A4A4 File Offset: 0x000586A4
		public XmlDocumentTypeWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x0005AC50 File Offset: 0x00058E50
		// (set) Token: 0x06000FFF RID: 4095 RVA: 0x0005AC84 File Offset: 0x00058E84
		public unsafe XmlDocumentType _documentType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocumentTypeWrapper.NativeFieldInfoPtr__documentType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlDocumentType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDocumentTypeWrapper.NativeFieldInfoPtr__documentType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C41 RID: 3137
		private static readonly IntPtr NativeFieldInfoPtr__documentType;

		// Token: 0x04000C42 RID: 3138
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlDocumentType_0;

		// Token: 0x04000C43 RID: 3139
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C44 RID: 3140
		private static readonly IntPtr NativeMethodInfoPtr_get_System_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C45 RID: 3141
		private static readonly IntPtr NativeMethodInfoPtr_get_Public_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C46 RID: 3142
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalSubset_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C47 RID: 3143
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0;
	}
}
