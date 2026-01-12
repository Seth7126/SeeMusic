using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000140 RID: 320
	public class XDocumentTypeWrapper : XObjectWrapper
	{
		// Token: 0x06001049 RID: 4169 RVA: 0x0005C810 File Offset: 0x0005AA10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 899913, RefRangeEnd = 899916, XrefRangeStart = 899910, XrefRangeEnd = 899913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XDocumentTypeWrapper(XDocumentType documentType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XDocumentTypeWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(documentType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDocumentTypeWrapper.NativeMethodInfoPtr__ctor_Public_Void_XDocumentType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x0005C874 File Offset: 0x0005AA74
		public unsafe virtual string Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDocumentTypeWrapper.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x0005C8C0 File Offset: 0x0005AAC0
		public unsafe virtual string System
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDocumentTypeWrapper.NativeMethodInfoPtr_get_System_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x0005C90C File Offset: 0x0005AB0C
		public unsafe virtual string Public
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDocumentTypeWrapper.NativeMethodInfoPtr_get_Public_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x0005C958 File Offset: 0x0005AB58
		public unsafe virtual string InternalSubset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDocumentTypeWrapper.NativeMethodInfoPtr_get_InternalSubset_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x0005C9A4 File Offset: 0x0005ABA4
		public unsafe override string LocalName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899916, XrefRangeEnd = 899918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XDocumentTypeWrapper.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0005C9FC File Offset: 0x0005ABFC
		// Note: this type is marked as 'beforefieldinit'.
		static XDocumentTypeWrapper()
		{
			Il2CppClassPointerStore<XDocumentTypeWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "XDocumentTypeWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XDocumentTypeWrapper>.NativeClassPtr);
			XDocumentTypeWrapper.NativeFieldInfoPtr__documentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XDocumentTypeWrapper>.NativeClassPtr, "_documentType");
			XDocumentTypeWrapper.NativeMethodInfoPtr__ctor_Public_Void_XDocumentType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDocumentTypeWrapper>.NativeClassPtr, 100665551);
			XDocumentTypeWrapper.NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDocumentTypeWrapper>.NativeClassPtr, 100665552);
			XDocumentTypeWrapper.NativeMethodInfoPtr_get_System_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDocumentTypeWrapper>.NativeClassPtr, 100665553);
			XDocumentTypeWrapper.NativeMethodInfoPtr_get_Public_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDocumentTypeWrapper>.NativeClassPtr, 100665554);
			XDocumentTypeWrapper.NativeMethodInfoPtr_get_InternalSubset_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDocumentTypeWrapper>.NativeClassPtr, 100665555);
			XDocumentTypeWrapper.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDocumentTypeWrapper>.NativeClassPtr, 100665556);
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x0005C7A8 File Offset: 0x0005A9A8
		public XDocumentTypeWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x0005CAB8 File Offset: 0x0005ACB8
		// (set) Token: 0x06001052 RID: 4178 RVA: 0x0005CAEC File Offset: 0x0005ACEC
		public unsafe XDocumentType _documentType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDocumentTypeWrapper.NativeFieldInfoPtr__documentType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XDocumentType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDocumentTypeWrapper.NativeFieldInfoPtr__documentType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C7F RID: 3199
		private static readonly IntPtr NativeFieldInfoPtr__documentType;

		// Token: 0x04000C80 RID: 3200
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XDocumentType_0;

		// Token: 0x04000C81 RID: 3201
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C82 RID: 3202
		private static readonly IntPtr NativeMethodInfoPtr_get_System_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C83 RID: 3203
		private static readonly IntPtr NativeMethodInfoPtr_get_Public_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C84 RID: 3204
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalSubset_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C85 RID: 3205
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0;
	}
}
