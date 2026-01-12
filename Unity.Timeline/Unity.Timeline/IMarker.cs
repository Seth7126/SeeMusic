using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Timeline
{
	// Token: 0x0200002D RID: 45
	public class IMarker : Il2CppObjectBase
	{
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000325 RID: 805 RVA: 0x000120CC File Offset: 0x000102CC
		// (set) Token: 0x06000326 RID: 806 RVA: 0x00012128 File Offset: 0x00010328
		public unsafe virtual double time
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMarker.NativeMethodInfoPtr_get_time_Public_Abstract_Virtual_New_get_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMarker.NativeMethodInfoPtr_set_time_Public_Abstract_Virtual_New_set_Void_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00012188 File Offset: 0x00010388
		public unsafe virtual TrackAsset parent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMarker.NativeMethodInfoPtr_get_parent_Public_Abstract_Virtual_New_get_TrackAsset_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackAsset>(intPtr3) : null;
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000121EC File Offset: 0x000103EC
		[CallerCount(0)]
		public unsafe virtual void Initialize(TrackAsset parent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMarker.NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Void_TrackAsset_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00012250 File Offset: 0x00010450
		// Note: this type is marked as 'beforefieldinit'.
		static IMarker()
		{
			Il2CppClassPointerStore<IMarker>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "IMarker");
			IMarker.NativeMethodInfoPtr_get_time_Public_Abstract_Virtual_New_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMarker>.NativeClassPtr, 100663749);
			IMarker.NativeMethodInfoPtr_set_time_Public_Abstract_Virtual_New_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMarker>.NativeClassPtr, 100663750);
			IMarker.NativeMethodInfoPtr_get_parent_Public_Abstract_Virtual_New_get_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMarker>.NativeClassPtr, 100663751);
			IMarker.NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Void_TrackAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMarker>.NativeClassPtr, 100663752);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x000072E6 File Offset: 0x000054E6
		public IMarker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeMethodInfoPtr_get_time_Public_Abstract_Virtual_New_get_Double_0;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeMethodInfoPtr_set_time_Public_Abstract_Virtual_New_set_Void_Double_0;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeMethodInfoPtr_get_parent_Public_Abstract_Virtual_New_get_TrackAsset_0;

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Void_TrackAsset_0;
	}
}
