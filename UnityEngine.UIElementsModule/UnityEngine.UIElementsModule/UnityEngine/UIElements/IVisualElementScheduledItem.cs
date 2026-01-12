using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F3 RID: 243
	public class IVisualElementScheduledItem : Il2CppObjectBase
	{
		// Token: 0x06000B5A RID: 2906 RVA: 0x00039EB4 File Offset: 0x000380B4
		[CallerCount(0)]
		public unsafe virtual void Resume()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualElementScheduledItem.NativeMethodInfoPtr_Resume_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x00039F04 File Offset: 0x00038104
		[CallerCount(0)]
		public unsafe virtual void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualElementScheduledItem.NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00039F54 File Offset: 0x00038154
		[CallerCount(0)]
		public unsafe virtual void ExecuteLater(long delayMs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delayMs;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualElementScheduledItem.NativeMethodInfoPtr_ExecuteLater_Public_Abstract_Virtual_New_Void_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00039FB4 File Offset: 0x000381B4
		[CallerCount(0)]
		public unsafe virtual IVisualElementScheduledItem StartingIn(long delayMs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delayMs;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualElementScheduledItem.NativeMethodInfoPtr_StartingIn_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr3) : null;
			}
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0003A028 File Offset: 0x00038228
		[CallerCount(0)]
		public unsafe virtual IVisualElementScheduledItem Every(long intervalMs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref intervalMs;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IVisualElementScheduledItem.NativeMethodInfoPtr_Every_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr3) : null;
			}
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0003A09C File Offset: 0x0003829C
		// Note: this type is marked as 'beforefieldinit'.
		static IVisualElementScheduledItem()
		{
			Il2CppClassPointerStore<IVisualElementScheduledItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IVisualElementScheduledItem");
			IVisualElementScheduledItem.NativeMethodInfoPtr_Resume_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualElementScheduledItem>.NativeClassPtr, 100664712);
			IVisualElementScheduledItem.NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualElementScheduledItem>.NativeClassPtr, 100664713);
			IVisualElementScheduledItem.NativeMethodInfoPtr_ExecuteLater_Public_Abstract_Virtual_New_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualElementScheduledItem>.NativeClassPtr, 100664714);
			IVisualElementScheduledItem.NativeMethodInfoPtr_StartingIn_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualElementScheduledItem>.NativeClassPtr, 100664715);
			IVisualElementScheduledItem.NativeMethodInfoPtr_Every_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IVisualElementScheduledItem>.NativeClassPtr, 100664716);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IVisualElementScheduledItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400084C RID: 2124
		private static readonly IntPtr NativeMethodInfoPtr_Resume_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400084D RID: 2125
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400084E RID: 2126
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteLater_Public_Abstract_Virtual_New_Void_Int64_0;

		// Token: 0x0400084F RID: 2127
		private static readonly IntPtr NativeMethodInfoPtr_StartingIn_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Int64_0;

		// Token: 0x04000850 RID: 2128
		private static readonly IntPtr NativeMethodInfoPtr_Every_Public_Abstract_Virtual_New_IVisualElementScheduledItem_Int64_0;
	}
}
