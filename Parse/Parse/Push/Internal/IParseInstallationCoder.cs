using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Push.Internal
{
	// Token: 0x020000C5 RID: 197
	public class IParseInstallationCoder : Il2CppObjectBase
	{
		// Token: 0x06000709 RID: 1801 RVA: 0x0002622C File Offset: 0x0002442C
		[CallerCount(0)]
		public unsafe virtual IDictionary<string, Object> Encode(ParseInstallation installation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(installation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseInstallationCoder.NativeMethodInfoPtr_Encode_Public_Abstract_Virtual_New_IDictionary_2_String_Object_ParseInstallation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x000262A4 File Offset: 0x000244A4
		[CallerCount(0)]
		public unsafe virtual ParseInstallation Decode(IDictionary<string, Object> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseInstallationCoder.NativeMethodInfoPtr_Decode_Public_Abstract_Virtual_New_ParseInstallation_IDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseInstallation>(intPtr3) : null;
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0002631C File Offset: 0x0002451C
		// Note: this type is marked as 'beforefieldinit'.
		static IParseInstallationCoder()
		{
			Il2CppClassPointerStore<IParseInstallationCoder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "IParseInstallationCoder");
			IParseInstallationCoder.NativeMethodInfoPtr_Encode_Public_Abstract_Virtual_New_IDictionary_2_String_Object_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseInstallationCoder>.NativeClassPtr, 100664160);
			IParseInstallationCoder.NativeMethodInfoPtr_Decode_Public_Abstract_Virtual_New_ParseInstallation_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseInstallationCoder>.NativeClassPtr, 100664161);
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseInstallationCoder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Public_Abstract_Virtual_New_IDictionary_2_String_Object_ParseInstallation_0;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Public_Abstract_Virtual_New_ParseInstallation_IDictionary_2_String_Object_0;
	}
}
