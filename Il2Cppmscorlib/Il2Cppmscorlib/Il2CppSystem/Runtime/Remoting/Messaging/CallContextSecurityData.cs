using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x0200047E RID: 1150
	[Serializable]
	public class CallContextSecurityData : Object
	{
		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06003799 RID: 14233 RVA: 0x00134D3C File Offset: 0x00132F3C
		public unsafe bool HasInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContextSecurityData.NativeMethodInfoPtr_get_HasInfo_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600379A RID: 14234 RVA: 0x00134D8C File Offset: 0x00132F8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1324470, XrefRangeEnd = 1324475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContextSecurityData.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x00134DE4 File Offset: 0x00132FE4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallContextSecurityData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallContextSecurityData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallContextSecurityData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x00134E30 File Offset: 0x00133030
		// Note: this type is marked as 'beforefieldinit'.
		static CallContextSecurityData()
		{
			Il2CppClassPointerStore<CallContextSecurityData>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "CallContextSecurityData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallContextSecurityData>.NativeClassPtr);
			CallContextSecurityData.NativeFieldInfoPtr__principal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallContextSecurityData>.NativeClassPtr, "_principal");
			CallContextSecurityData.NativeMethodInfoPtr_get_HasInfo_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContextSecurityData>.NativeClassPtr, 100671051);
			CallContextSecurityData.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContextSecurityData>.NativeClassPtr, 100671052);
			CallContextSecurityData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallContextSecurityData>.NativeClassPtr, 100671053);
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x0000215C File Offset: 0x0000035C
		public CallContextSecurityData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x0600379E RID: 14238 RVA: 0x00134EB0 File Offset: 0x001330B0
		// (set) Token: 0x0600379F RID: 14239 RVA: 0x00134EE4 File Offset: 0x001330E4
		public unsafe IPrincipal _principal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallContextSecurityData.NativeFieldInfoPtr__principal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPrincipal>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallContextSecurityData.NativeFieldInfoPtr__principal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002FE1 RID: 12257
		private static readonly IntPtr NativeFieldInfoPtr__principal;

		// Token: 0x04002FE2 RID: 12258
		private static readonly IntPtr NativeMethodInfoPtr_get_HasInfo_Internal_get_Boolean_0;

		// Token: 0x04002FE3 RID: 12259
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

		// Token: 0x04002FE4 RID: 12260
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
