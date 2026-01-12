using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x02000067 RID: 103
	public class IScheduler : Il2CppObjectBase
	{
		// Token: 0x060004F3 RID: 1267 RVA: 0x00018AB0 File Offset: 0x00016CB0
		[CallerCount(0)]
		public unsafe virtual void Unschedule(ScheduledItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IScheduler.NativeMethodInfoPtr_Unschedule_Public_Abstract_Virtual_New_Void_ScheduledItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00018B14 File Offset: 0x00016D14
		[CallerCount(0)]
		public unsafe virtual void Schedule(ScheduledItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IScheduler.NativeMethodInfoPtr_Schedule_Public_Abstract_Virtual_New_Void_ScheduledItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00018B78 File Offset: 0x00016D78
		[CallerCount(0)]
		public unsafe virtual void UpdateScheduledEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IScheduler.NativeMethodInfoPtr_UpdateScheduledEvents_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00018BC8 File Offset: 0x00016DC8
		// Note: this type is marked as 'beforefieldinit'.
		static IScheduler()
		{
			Il2CppClassPointerStore<IScheduler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IScheduler");
			IScheduler.NativeMethodInfoPtr_Unschedule_Public_Abstract_Virtual_New_Void_ScheduledItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IScheduler>.NativeClassPtr, 100663866);
			IScheduler.NativeMethodInfoPtr_Schedule_Public_Abstract_Virtual_New_Void_ScheduledItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IScheduler>.NativeClassPtr, 100663867);
			IScheduler.NativeMethodInfoPtr_UpdateScheduledEvents_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IScheduler>.NativeClassPtr, 100663868);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IScheduler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeMethodInfoPtr_Unschedule_Public_Abstract_Virtual_New_Void_ScheduledItem_0;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeMethodInfoPtr_Schedule_Public_Abstract_Virtual_New_Void_ScheduledItem_0;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeMethodInfoPtr_UpdateScheduledEvents_Public_Abstract_Virtual_New_Void_0;
	}
}
