using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace NJsonSchema
{
	// Token: 0x0200000B RID: 11
	public class IDocumentPathProvider : Il2CppObjectBase
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002E5C File Offset: 0x0000105C
		public unsafe virtual string DocumentPath
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDocumentPathProvider.NativeMethodInfoPtr_get_DocumentPath_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002EB2 File Offset: 0x000010B2
		// Note: this type is marked as 'beforefieldinit'.
		static IDocumentPathProvider()
		{
			Il2CppClassPointerStore<IDocumentPathProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "IDocumentPathProvider");
			IDocumentPathProvider.NativeMethodInfoPtr_get_DocumentPath_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDocumentPathProvider>.NativeClassPtr, 100663318);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002EE1 File Offset: 0x000010E1
		public IDocumentPathProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_get_DocumentPath_Public_Abstract_Virtual_New_get_String_0;
	}
}
