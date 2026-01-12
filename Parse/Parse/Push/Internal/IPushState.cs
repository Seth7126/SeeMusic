using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse.Push.Internal
{
	// Token: 0x020000CE RID: 206
	public class IPushState : Il2CppObjectBase
	{
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00027E58 File Offset: 0x00026058
		public unsafe virtual ParseQuery<ParseInstallation> Query
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPushState.NativeMethodInfoPtr_get_Query_Public_Abstract_Virtual_New_get_ParseQuery_1_ParseInstallation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<ParseInstallation>>(intPtr3) : null;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00027EBC File Offset: 0x000260BC
		public unsafe virtual IEnumerable<string> Channels
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPushState.NativeMethodInfoPtr_get_Channels_Public_Abstract_Virtual_New_get_IEnumerable_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x00027F20 File Offset: 0x00026120
		public unsafe virtual Nullable<DateTime> Expiration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPushState.NativeMethodInfoPtr_get_Expiration_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x00027F78 File Offset: 0x00026178
		public unsafe virtual Nullable<TimeSpan> ExpirationInterval
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPushState.NativeMethodInfoPtr_get_ExpirationInterval_Public_Abstract_Virtual_New_get_Nullable_1_TimeSpan_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TimeSpan>(intPtr);
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x00027FD0 File Offset: 0x000261D0
		public unsafe virtual Nullable<DateTime> PushTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPushState.NativeMethodInfoPtr_get_PushTime_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x00028028 File Offset: 0x00026228
		public unsafe virtual IDictionary<string, Object> Data
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPushState.NativeMethodInfoPtr_get_Data_Public_Abstract_Virtual_New_get_IDictionary_2_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x0002808C File Offset: 0x0002628C
		public unsafe virtual string Alert
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPushState.NativeMethodInfoPtr_get_Alert_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x000280E4 File Offset: 0x000262E4
		[CallerCount(0)]
		public unsafe virtual IPushState MutatedClone(Action<MutablePushState> func)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(func);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPushState.NativeMethodInfoPtr_MutatedClone_Public_Abstract_Virtual_New_IPushState_Action_1_MutablePushState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPushState>(intPtr3) : null;
			}
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0002815C File Offset: 0x0002635C
		// Note: this type is marked as 'beforefieldinit'.
		static IPushState()
		{
			Il2CppClassPointerStore<IPushState>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Push.Internal", "IPushState");
			IPushState.NativeMethodInfoPtr_get_Query_Public_Abstract_Virtual_New_get_ParseQuery_1_ParseInstallation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPushState>.NativeClassPtr, 100664200);
			IPushState.NativeMethodInfoPtr_get_Channels_Public_Abstract_Virtual_New_get_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPushState>.NativeClassPtr, 100664201);
			IPushState.NativeMethodInfoPtr_get_Expiration_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPushState>.NativeClassPtr, 100664202);
			IPushState.NativeMethodInfoPtr_get_ExpirationInterval_Public_Abstract_Virtual_New_get_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPushState>.NativeClassPtr, 100664203);
			IPushState.NativeMethodInfoPtr_get_PushTime_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPushState>.NativeClassPtr, 100664204);
			IPushState.NativeMethodInfoPtr_get_Data_Public_Abstract_Virtual_New_get_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPushState>.NativeClassPtr, 100664205);
			IPushState.NativeMethodInfoPtr_get_Alert_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPushState>.NativeClassPtr, 100664206);
			IPushState.NativeMethodInfoPtr_MutatedClone_Public_Abstract_Virtual_New_IPushState_Action_1_MutablePushState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPushState>.NativeClassPtr, 100664207);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x000072A0 File Offset: 0x000054A0
		public IPushState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeMethodInfoPtr_get_Query_Public_Abstract_Virtual_New_get_ParseQuery_1_ParseInstallation_0;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeMethodInfoPtr_get_Channels_Public_Abstract_Virtual_New_get_IEnumerable_1_String_0;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeMethodInfoPtr_get_Expiration_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeMethodInfoPtr_get_ExpirationInterval_Public_Abstract_Virtual_New_get_Nullable_1_TimeSpan_0;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeMethodInfoPtr_get_PushTime_Public_Abstract_Virtual_New_get_Nullable_1_DateTime_0;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Public_Abstract_Virtual_New_get_IDictionary_2_String_Object_0;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeMethodInfoPtr_get_Alert_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr_MutatedClone_Public_Abstract_Virtual_New_IPushState_Action_1_MutablePushState_0;
	}
}
