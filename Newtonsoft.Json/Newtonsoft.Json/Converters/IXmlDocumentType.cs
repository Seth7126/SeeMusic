using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200013C RID: 316
	public class IXmlDocumentType : Il2CppObjectBase
	{
		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0005BD3C File Offset: 0x00059F3C
		public unsafe virtual string Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocumentType.NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x0005BD94 File Offset: 0x00059F94
		public unsafe virtual string System
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocumentType.NativeMethodInfoPtr_get_System_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0005BDEC File Offset: 0x00059FEC
		public unsafe virtual string Public
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocumentType.NativeMethodInfoPtr_get_Public_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x0005BE44 File Offset: 0x0005A044
		public unsafe virtual string InternalSubset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDocumentType.NativeMethodInfoPtr_get_InternalSubset_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0005BE9C File Offset: 0x0005A09C
		// Note: this type is marked as 'beforefieldinit'.
		static IXmlDocumentType()
		{
			Il2CppClassPointerStore<IXmlDocumentType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "IXmlDocumentType");
			IXmlDocumentType.NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocumentType>.NativeClassPtr, 100665529);
			IXmlDocumentType.NativeMethodInfoPtr_get_System_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocumentType>.NativeClassPtr, 100665530);
			IXmlDocumentType.NativeMethodInfoPtr_get_Public_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocumentType>.NativeClassPtr, 100665531);
			IXmlDocumentType.NativeMethodInfoPtr_get_InternalSubset_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDocumentType>.NativeClassPtr, 100665532);
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x00002D91 File Offset: 0x00000F91
		public IXmlDocumentType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C68 RID: 3176
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000C69 RID: 3177
		private static readonly IntPtr NativeMethodInfoPtr_get_System_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000C6A RID: 3178
		private static readonly IntPtr NativeMethodInfoPtr_get_Public_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000C6B RID: 3179
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalSubset_Public_Abstract_Virtual_New_get_String_0;
	}
}
