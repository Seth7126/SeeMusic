using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200013F RID: 319
	public class XDeclarationWrapper : XObjectWrapper
	{
		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x0005C4F0 File Offset: 0x0005A6F0
		public unsafe XDeclaration Declaration
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDeclarationWrapper.NativeMethodInfoPtr_get_Declaration_Internal_get_XDeclaration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XDeclaration>(intPtr3) : null;
			}
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x0005C548 File Offset: 0x0005A748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899907, XrefRangeEnd = 899910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XDeclarationWrapper(XDeclaration declaration)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XDeclarationWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(declaration);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDeclarationWrapper.NativeMethodInfoPtr__ctor_Public_Void_XDeclaration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x0005C5AC File Offset: 0x0005A7AC
		public unsafe override XmlNodeType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XDeclarationWrapper.NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XmlNodeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x0005C608 File Offset: 0x0005A808
		public unsafe virtual string Version
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 345234, RefRangeEnd = 345240, XrefRangeStart = 345234, XrefRangeEnd = 345240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDeclarationWrapper.NativeMethodInfoPtr_get_Version_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x0005C654 File Offset: 0x0005A854
		public unsafe virtual string Encoding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDeclarationWrapper.NativeMethodInfoPtr_get_Encoding_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x0005C6A0 File Offset: 0x0005A8A0
		public unsafe virtual string Standalone
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 503573, RefRangeEnd = 503575, XrefRangeStart = 503573, XrefRangeEnd = 503575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XDeclarationWrapper.NativeMethodInfoPtr_get_Standalone_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0005C6EC File Offset: 0x0005A8EC
		// Note: this type is marked as 'beforefieldinit'.
		static XDeclarationWrapper()
		{
			Il2CppClassPointerStore<XDeclarationWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "XDeclarationWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XDeclarationWrapper>.NativeClassPtr);
			XDeclarationWrapper.NativeFieldInfoPtr_field_Private_XDeclaration_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XDeclarationWrapper>.NativeClassPtr, "<Declaration>k__BackingField");
			XDeclarationWrapper.NativeMethodInfoPtr_get_Declaration_Internal_get_XDeclaration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDeclarationWrapper>.NativeClassPtr, 100665545);
			XDeclarationWrapper.NativeMethodInfoPtr__ctor_Public_Void_XDeclaration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDeclarationWrapper>.NativeClassPtr, 100665546);
			XDeclarationWrapper.NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDeclarationWrapper>.NativeClassPtr, 100665547);
			XDeclarationWrapper.NativeMethodInfoPtr_get_Version_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDeclarationWrapper>.NativeClassPtr, 100665548);
			XDeclarationWrapper.NativeMethodInfoPtr_get_Encoding_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDeclarationWrapper>.NativeClassPtr, 100665549);
			XDeclarationWrapper.NativeMethodInfoPtr_get_Standalone_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XDeclarationWrapper>.NativeClassPtr, 100665550);
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x0005C7A8 File Offset: 0x0005A9A8
		public XDeclarationWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x0005C7B4 File Offset: 0x0005A9B4
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x0005C7E8 File Offset: 0x0005A9E8
		public unsafe XDeclaration field_Private_XDeclaration_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDeclarationWrapper.NativeFieldInfoPtr_field_Private_XDeclaration_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XDeclaration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XDeclarationWrapper.NativeFieldInfoPtr_field_Private_XDeclaration_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C78 RID: 3192
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_XDeclaration_0;

		// Token: 0x04000C79 RID: 3193
		private static readonly IntPtr NativeMethodInfoPtr_get_Declaration_Internal_get_XDeclaration_0;

		// Token: 0x04000C7A RID: 3194
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XDeclaration_0;

		// Token: 0x04000C7B RID: 3195
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XmlNodeType_0;

		// Token: 0x04000C7C RID: 3196
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C7D RID: 3197
		private static readonly IntPtr NativeMethodInfoPtr_get_Encoding_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C7E RID: 3198
		private static readonly IntPtr NativeMethodInfoPtr_get_Standalone_Public_Virtual_Final_New_get_String_0;
	}
}
