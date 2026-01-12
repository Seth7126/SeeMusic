using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x02000191 RID: 401
	public class SystemNetworkCredential : NetworkCredential
	{
		// Token: 0x06001799 RID: 6041 RVA: 0x00079F10 File Offset: 0x00078110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 591772, XrefRangeEnd = 591784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SystemNetworkCredential()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SystemNetworkCredential>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemNetworkCredential.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x00079F5C File Offset: 0x0007815C
		// Note: this type is marked as 'beforefieldinit'.
		static SystemNetworkCredential()
		{
			Il2CppClassPointerStore<SystemNetworkCredential>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "SystemNetworkCredential");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemNetworkCredential>.NativeClassPtr);
			SystemNetworkCredential.NativeFieldInfoPtr_defaultCredential = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemNetworkCredential>.NativeClassPtr, "defaultCredential");
			SystemNetworkCredential.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemNetworkCredential>.NativeClassPtr, 100666349);
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x00079FB4 File Offset: 0x000781B4
		public SystemNetworkCredential(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x0600179C RID: 6044 RVA: 0x00079FC0 File Offset: 0x000781C0
		// (set) Token: 0x0600179D RID: 6045 RVA: 0x00079FEB File Offset: 0x000781EB
		public unsafe static SystemNetworkCredential defaultCredential
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SystemNetworkCredential.NativeFieldInfoPtr_defaultCredential, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SystemNetworkCredential>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SystemNetworkCredential.NativeFieldInfoPtr_defaultCredential, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001358 RID: 4952
		private static readonly IntPtr NativeFieldInfoPtr_defaultCredential;

		// Token: 0x04001359 RID: 4953
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;
	}
}
