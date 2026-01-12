using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200013B RID: 315
	public class IXmlDeclaration : Il2CppObjectBase
	{
		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001024 RID: 4132 RVA: 0x0005BBD0 File Offset: 0x00059DD0
		public unsafe virtual string Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDeclaration.NativeMethodInfoPtr_get_Version_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x0005BC28 File Offset: 0x00059E28
		public unsafe virtual string Encoding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDeclaration.NativeMethodInfoPtr_get_Encoding_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x0005BC80 File Offset: 0x00059E80
		public unsafe virtual string Standalone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlDeclaration.NativeMethodInfoPtr_get_Standalone_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x0005BCD8 File Offset: 0x00059ED8
		// Note: this type is marked as 'beforefieldinit'.
		static IXmlDeclaration()
		{
			Il2CppClassPointerStore<IXmlDeclaration>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "IXmlDeclaration");
			IXmlDeclaration.NativeMethodInfoPtr_get_Version_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDeclaration>.NativeClassPtr, 100665526);
			IXmlDeclaration.NativeMethodInfoPtr_get_Encoding_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDeclaration>.NativeClassPtr, 100665527);
			IXmlDeclaration.NativeMethodInfoPtr_get_Standalone_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlDeclaration>.NativeClassPtr, 100665528);
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x00002D91 File Offset: 0x00000F91
		public IXmlDeclaration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C65 RID: 3173
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000C66 RID: 3174
		private static readonly IntPtr NativeMethodInfoPtr_get_Encoding_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000C67 RID: 3175
		private static readonly IntPtr NativeMethodInfoPtr_get_Standalone_Public_Abstract_Virtual_New_get_String_0;
	}
}
