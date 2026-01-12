using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000FB RID: 251
	public class IXmlTextParser : Il2CppObjectBase
	{
		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x0600150D RID: 5389 RVA: 0x00076EF8 File Offset: 0x000750F8
		// (set) Token: 0x0600150E RID: 5390 RVA: 0x00076F54 File Offset: 0x00075154
		public unsafe virtual bool Normalized
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlTextParser.NativeMethodInfoPtr_get_Normalized_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlTextParser.NativeMethodInfoPtr_set_Normalized_Public_Abstract_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x00076FB4 File Offset: 0x000751B4
		// Note: this type is marked as 'beforefieldinit'.
		static IXmlTextParser()
		{
			Il2CppClassPointerStore<IXmlTextParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "IXmlTextParser");
			IXmlTextParser.NativeMethodInfoPtr_get_Normalized_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlTextParser>.NativeClassPtr, 100666359);
			IXmlTextParser.NativeMethodInfoPtr_set_Normalized_Public_Abstract_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlTextParser>.NativeClassPtr, 100666360);
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x0000F896 File Offset: 0x0000DA96
		public IXmlTextParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011D3 RID: 4563
		private static readonly IntPtr NativeMethodInfoPtr_get_Normalized_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x040011D4 RID: 4564
		private static readonly IntPtr NativeMethodInfoPtr_set_Normalized_Public_Abstract_Virtual_New_set_Void_Boolean_0;
	}
}
