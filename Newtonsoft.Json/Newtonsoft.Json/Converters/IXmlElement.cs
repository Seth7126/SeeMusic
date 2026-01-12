using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200013D RID: 317
	public class IXmlElement : Il2CppObjectBase
	{
		// Token: 0x0600102F RID: 4143 RVA: 0x0005BF14 File Offset: 0x0005A114
		[CallerCount(0)]
		public unsafe virtual void SetAttributeNode(IXmlNode attribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attribute);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlElement.NativeMethodInfoPtr_SetAttributeNode_Public_Abstract_Virtual_New_Void_IXmlNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x0005BF78 File Offset: 0x0005A178
		[CallerCount(0)]
		public unsafe virtual string GetPrefixOfNamespace(string namespaceUri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlElement.NativeMethodInfoPtr_GetPrefixOfNamespace_Public_Abstract_Virtual_New_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0005BFE8 File Offset: 0x0005A1E8
		public unsafe virtual bool IsEmpty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlElement.NativeMethodInfoPtr_get_IsEmpty_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0005C044 File Offset: 0x0005A244
		// Note: this type is marked as 'beforefieldinit'.
		static IXmlElement()
		{
			Il2CppClassPointerStore<IXmlElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "IXmlElement");
			IXmlElement.NativeMethodInfoPtr_SetAttributeNode_Public_Abstract_Virtual_New_Void_IXmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlElement>.NativeClassPtr, 100665533);
			IXmlElement.NativeMethodInfoPtr_GetPrefixOfNamespace_Public_Abstract_Virtual_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlElement>.NativeClassPtr, 100665534);
			IXmlElement.NativeMethodInfoPtr_get_IsEmpty_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlElement>.NativeClassPtr, 100665535);
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x00002D91 File Offset: 0x00000F91
		public IXmlElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C6C RID: 3180
		private static readonly IntPtr NativeMethodInfoPtr_SetAttributeNode_Public_Abstract_Virtual_New_Void_IXmlNode_0;

		// Token: 0x04000C6D RID: 3181
		private static readonly IntPtr NativeMethodInfoPtr_GetPrefixOfNamespace_Public_Abstract_Virtual_New_String_String_0;

		// Token: 0x04000C6E RID: 3182
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEmpty_Public_Abstract_Virtual_New_get_Boolean_0;
	}
}
