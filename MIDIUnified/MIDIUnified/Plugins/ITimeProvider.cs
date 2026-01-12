using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace ForieroEngine.MIDIUnified.Plugins
{
	// Token: 0x02000130 RID: 304
	public class ITimeProvider : Il2CppObjectBase
	{
		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001345 RID: 4933 RVA: 0x000584D8 File Offset: 0x000566D8
		public unsafe virtual string Id
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITimeProvider.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x00058530 File Offset: 0x00056730
		[CallerCount(0)]
		public unsafe virtual float GetTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITimeProvider.NativeMethodInfoPtr_GetTime_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x0005858C File Offset: 0x0005678C
		[CallerCount(0)]
		public unsafe virtual void SetTime(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITimeProvider.NativeMethodInfoPtr_SetTime_Public_Abstract_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x000585EC File Offset: 0x000567EC
		[CallerCount(0)]
		public unsafe virtual void EnableTimeProvider()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITimeProvider.NativeMethodInfoPtr_EnableTimeProvider_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x0005863C File Offset: 0x0005683C
		[CallerCount(0)]
		public unsafe virtual void DisableTimeProvider()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITimeProvider.NativeMethodInfoPtr_DisableTimeProvider_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x0005868C File Offset: 0x0005688C
		// Note: this type is marked as 'beforefieldinit'.
		static ITimeProvider()
		{
			Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "ITimeProvider");
			ITimeProvider.NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr, 100665391);
			ITimeProvider.NativeMethodInfoPtr_GetTime_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr, 100665392);
			ITimeProvider.NativeMethodInfoPtr_SetTime_Public_Abstract_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr, 100665393);
			ITimeProvider.NativeMethodInfoPtr_EnableTimeProvider_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr, 100665394);
			ITimeProvider.NativeMethodInfoPtr_DisableTimeProvider_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr, 100665395);
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00017431 File Offset: 0x00015631
		public ITimeProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000F4A RID: 3914
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000F4B RID: 3915
		private static readonly IntPtr NativeMethodInfoPtr_GetTime_Public_Abstract_Virtual_New_Single_0;

		// Token: 0x04000F4C RID: 3916
		private static readonly IntPtr NativeMethodInfoPtr_SetTime_Public_Abstract_Virtual_New_Void_Single_0;

		// Token: 0x04000F4D RID: 3917
		private static readonly IntPtr NativeMethodInfoPtr_EnableTimeProvider_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000F4E RID: 3918
		private static readonly IntPtr NativeMethodInfoPtr_DisableTimeProvider_Public_Abstract_Virtual_New_Void_0;
	}
}
