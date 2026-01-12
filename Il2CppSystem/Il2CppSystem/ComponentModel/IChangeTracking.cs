using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002D8 RID: 728
	public class IChangeTracking : Il2CppObjectBase
	{
		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06002A0F RID: 10767 RVA: 0x000D2B70 File Offset: 0x000D0D70
		public unsafe virtual bool IsChanged
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IChangeTracking.NativeMethodInfoPtr_get_IsChanged_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x000D2BCC File Offset: 0x000D0DCC
		[CallerCount(0)]
		public unsafe virtual void AcceptChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IChangeTracking.NativeMethodInfoPtr_AcceptChanges_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x000D2C1C File Offset: 0x000D0E1C
		// Note: this type is marked as 'beforefieldinit'.
		static IChangeTracking()
		{
			Il2CppClassPointerStore<IChangeTracking>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "IChangeTracking");
			IChangeTracking.NativeMethodInfoPtr_get_IsChanged_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IChangeTracking>.NativeClassPtr, 100668349);
			IChangeTracking.NativeMethodInfoPtr_AcceptChanges_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IChangeTracking>.NativeClassPtr, 100668350);
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x00014B1A File Offset: 0x00012D1A
		public IChangeTracking(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400211F RID: 8479
		private static readonly IntPtr NativeMethodInfoPtr_get_IsChanged_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04002120 RID: 8480
		private static readonly IntPtr NativeMethodInfoPtr_AcceptChanges_Public_Abstract_Virtual_New_Void_0;
	}
}
