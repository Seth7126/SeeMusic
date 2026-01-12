using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200013A RID: 314
	public class IXmlDocument : Il2CppObjectBase
	{
		// Token: 0x06001015 RID: 4117 RVA: 0x0005B3B0 File Offset: 0x000595B0
		[CallerCount(0)]
		public unsafe virtual IXmlNode CreateComment(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateComment_Public_Abstract_Virtual_New_IXmlNode_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x0005B428 File Offset: 0x00059628
		[CallerCount(0)]
		public unsafe virtual IXmlNode CreateTextNode(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateTextNode_Public_Abstract_Virtual_New_IXmlNode_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0005B4A0 File Offset: 0x000596A0
		[CallerCount(0)]
		public unsafe virtual IXmlNode CreateCDataSection(string data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateCDataSection_Public_Abstract_Virtual_New_IXmlNode_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x0005B518 File Offset: 0x00059718
		[CallerCount(0)]
		public unsafe virtual IXmlNode CreateWhitespace(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateWhitespace_Public_Abstract_Virtual_New_IXmlNode_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0005B590 File Offset: 0x00059790
		[CallerCount(0)]
		public unsafe virtual IXmlNode CreateSignificantWhitespace(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateSignificantWhitespace_Public_Abstract_Virtual_New_IXmlNode_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0005B608 File Offset: 0x00059808
		[CallerCount(0)]
		public unsafe virtual IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(version);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encoding);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(standalone);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateXmlDeclaration_Public_Abstract_Virtual_New_IXmlNode_String_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x0005B6B0 File Offset: 0x000598B0
		[CallerCount(0)]
		public unsafe virtual IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(publicId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(systemId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(internalSubset);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateXmlDocumentType_Public_Abstract_Virtual_New_IXmlNode_String_String_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x0005B770 File Offset: 0x00059970
		[CallerCount(0)]
		public unsafe virtual IXmlNode CreateProcessingInstruction(string target, string data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateProcessingInstruction_Public_Abstract_Virtual_New_IXmlNode_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x0005B800 File Offset: 0x00059A00
		[CallerCount(0)]
		public unsafe virtual IXmlElement CreateElement(string elementName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(elementName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateElement_Public_Abstract_Virtual_New_IXmlElement_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlElement>(intPtr3) : null;
			}
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x0005B878 File Offset: 0x00059A78
		[CallerCount(0)]
		public unsafe virtual IXmlElement CreateElement(string qualifiedName, string namespaceUri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(qualifiedName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateElement_Public_Abstract_Virtual_New_IXmlElement_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlElement>(intPtr3) : null;
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x0005B908 File Offset: 0x00059B08
		[CallerCount(0)]
		public unsafe virtual IXmlNode CreateAttribute(string name, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateAttribute_Public_Abstract_Virtual_New_IXmlNode_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x0005B998 File Offset: 0x00059B98
		[CallerCount(0)]
		public unsafe virtual IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(qualifiedName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_CreateAttribute_Public_Abstract_Virtual_New_IXmlNode_String_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x0005BA40 File Offset: 0x00059C40
		public unsafe virtual IXmlElement DocumentElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocument.NativeMethodInfoPtr_get_DocumentElement_Public_Abstract_Virtual_New_get_IXmlElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlElement>(intPtr3) : null;
			}
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x0005BAA4 File Offset: 0x00059CA4
		// Note: this type is marked as 'beforefieldinit'.
		static IXmlDocument()
		{
			Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "IXmlDocument");
			IXmlDocument.NativeMethodInfoPtr_CreateComment_Public_Abstract_Virtual_New_IXmlNode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665513);
			IXmlDocument.NativeMethodInfoPtr_CreateTextNode_Public_Abstract_Virtual_New_IXmlNode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665514);
			IXmlDocument.NativeMethodInfoPtr_CreateCDataSection_Public_Abstract_Virtual_New_IXmlNode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665515);
			IXmlDocument.NativeMethodInfoPtr_CreateWhitespace_Public_Abstract_Virtual_New_IXmlNode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665516);
			IXmlDocument.NativeMethodInfoPtr_CreateSignificantWhitespace_Public_Abstract_Virtual_New_IXmlNode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665517);
			IXmlDocument.NativeMethodInfoPtr_CreateXmlDeclaration_Public_Abstract_Virtual_New_IXmlNode_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665518);
			IXmlDocument.NativeMethodInfoPtr_CreateXmlDocumentType_Public_Abstract_Virtual_New_IXmlNode_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665519);
			IXmlDocument.NativeMethodInfoPtr_CreateProcessingInstruction_Public_Abstract_Virtual_New_IXmlNode_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665520);
			IXmlDocument.NativeMethodInfoPtr_CreateElement_Public_Abstract_Virtual_New_IXmlElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665521);
			IXmlDocument.NativeMethodInfoPtr_CreateElement_Public_Abstract_Virtual_New_IXmlElement_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665522);
			IXmlDocument.NativeMethodInfoPtr_CreateAttribute_Public_Abstract_Virtual_New_IXmlNode_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665523);
			IXmlDocument.NativeMethodInfoPtr_CreateAttribute_Public_Abstract_Virtual_New_IXmlNode_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665524);
			IXmlDocument.NativeMethodInfoPtr_get_DocumentElement_Public_Abstract_Virtual_New_get_IXmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocument>.NativeClassPtr, 100665525);
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x00002D91 File Offset: 0x00000F91
		public IXmlDocument(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C58 RID: 3160
		private static readonly IntPtr NativeMethodInfoPtr_CreateComment_Public_Abstract_Virtual_New_IXmlNode_String_0;

		// Token: 0x04000C59 RID: 3161
		private static readonly IntPtr NativeMethodInfoPtr_CreateTextNode_Public_Abstract_Virtual_New_IXmlNode_String_0;

		// Token: 0x04000C5A RID: 3162
		private static readonly IntPtr NativeMethodInfoPtr_CreateCDataSection_Public_Abstract_Virtual_New_IXmlNode_String_0;

		// Token: 0x04000C5B RID: 3163
		private static readonly IntPtr NativeMethodInfoPtr_CreateWhitespace_Public_Abstract_Virtual_New_IXmlNode_String_0;

		// Token: 0x04000C5C RID: 3164
		private static readonly IntPtr NativeMethodInfoPtr_CreateSignificantWhitespace_Public_Abstract_Virtual_New_IXmlNode_String_0;

		// Token: 0x04000C5D RID: 3165
		private static readonly IntPtr NativeMethodInfoPtr_CreateXmlDeclaration_Public_Abstract_Virtual_New_IXmlNode_String_String_String_0;

		// Token: 0x04000C5E RID: 3166
		private static readonly IntPtr NativeMethodInfoPtr_CreateXmlDocumentType_Public_Abstract_Virtual_New_IXmlNode_String_String_String_String_0;

		// Token: 0x04000C5F RID: 3167
		private static readonly IntPtr NativeMethodInfoPtr_CreateProcessingInstruction_Public_Abstract_Virtual_New_IXmlNode_String_String_0;

		// Token: 0x04000C60 RID: 3168
		private static readonly IntPtr NativeMethodInfoPtr_CreateElement_Public_Abstract_Virtual_New_IXmlElement_String_0;

		// Token: 0x04000C61 RID: 3169
		private static readonly IntPtr NativeMethodInfoPtr_CreateElement_Public_Abstract_Virtual_New_IXmlElement_String_String_0;

		// Token: 0x04000C62 RID: 3170
		private static readonly IntPtr NativeMethodInfoPtr_CreateAttribute_Public_Abstract_Virtual_New_IXmlNode_String_String_0;

		// Token: 0x04000C63 RID: 3171
		private static readonly IntPtr NativeMethodInfoPtr_CreateAttribute_Public_Abstract_Virtual_New_IXmlNode_String_String_String_0;

		// Token: 0x04000C64 RID: 3172
		private static readonly IntPtr NativeMethodInfoPtr_get_DocumentElement_Public_Abstract_Virtual_New_get_IXmlElement_0;
	}
}
