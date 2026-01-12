using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.Remoting.Lifetime
{
	// Token: 0x02000445 RID: 1093
	public class ILease : Il2CppObjectBase
	{
		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06003586 RID: 13702 RVA: 0x0012B7E4 File Offset: 0x001299E4
		public unsafe virtual TimeSpan CurrentLeaseTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ILease.NativeMethodInfoPtr_get_CurrentLeaseTime_Public_Abstract_Virtual_New_get_TimeSpan_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06003587 RID: 13703 RVA: 0x0012B840 File Offset: 0x00129A40
		public unsafe virtual LeaseState CurrentState
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ILease.NativeMethodInfoPtr_get_CurrentState_Public_Abstract_Virtual_New_get_LeaseState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06003588 RID: 13704 RVA: 0x0012B89C File Offset: 0x00129A9C
		public unsafe virtual TimeSpan RenewOnCallTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ILease.NativeMethodInfoPtr_get_RenewOnCallTime_Public_Abstract_Virtual_New_get_TimeSpan_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x0012B8F8 File Offset: 0x00129AF8
		[CallerCount(0)]
		public unsafe virtual TimeSpan Renew(TimeSpan renewalTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renewalTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ILease.NativeMethodInfoPtr_Renew_Public_Abstract_Virtual_New_TimeSpan_TimeSpan_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x0012B968 File Offset: 0x00129B68
		// Note: this type is marked as 'beforefieldinit'.
		static ILease()
		{
			Il2CppClassPointerStore<ILease>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Lifetime", "ILease");
			ILease.NativeMethodInfoPtr_get_CurrentLeaseTime_Public_Abstract_Virtual_New_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ILease>.NativeClassPtr, 100670816);
			ILease.NativeMethodInfoPtr_get_CurrentState_Public_Abstract_Virtual_New_get_LeaseState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ILease>.NativeClassPtr, 100670817);
			ILease.NativeMethodInfoPtr_get_RenewOnCallTime_Public_Abstract_Virtual_New_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ILease>.NativeClassPtr, 100670818);
			ILease.NativeMethodInfoPtr_Renew_Public_Abstract_Virtual_New_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ILease>.NativeClassPtr, 100670819);
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x000068BA File Offset: 0x00004ABA
		public ILease(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002E9B RID: 11931
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentLeaseTime_Public_Abstract_Virtual_New_get_TimeSpan_0;

		// Token: 0x04002E9C RID: 11932
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentState_Public_Abstract_Virtual_New_get_LeaseState_0;

		// Token: 0x04002E9D RID: 11933
		private static readonly IntPtr NativeMethodInfoPtr_get_RenewOnCallTime_Public_Abstract_Virtual_New_get_TimeSpan_0;

		// Token: 0x04002E9E RID: 11934
		private static readonly IntPtr NativeMethodInfoPtr_Renew_Public_Abstract_Virtual_New_TimeSpan_TimeSpan_0;
	}
}
