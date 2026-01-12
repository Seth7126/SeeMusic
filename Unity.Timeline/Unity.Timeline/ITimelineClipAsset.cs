using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Timeline
{
	// Token: 0x02000040 RID: 64
	public class ITimelineClipAsset : Il2CppObjectBase
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x000144BC File Offset: 0x000126BC
		public unsafe virtual ClipCaps clipCaps
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITimelineClipAsset.NativeMethodInfoPtr_get_clipCaps_Public_Abstract_Virtual_New_get_ClipCaps_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00014517 File Offset: 0x00012717
		// Note: this type is marked as 'beforefieldinit'.
		static ITimelineClipAsset()
		{
			Il2CppClassPointerStore<ITimelineClipAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "ITimelineClipAsset");
			ITimelineClipAsset.NativeMethodInfoPtr_get_clipCaps_Public_Abstract_Virtual_New_get_ClipCaps_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITimelineClipAsset>.NativeClassPtr, 100663804);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000072E6 File Offset: 0x000054E6
		public ITimelineClipAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeMethodInfoPtr_get_clipCaps_Public_Abstract_Virtual_New_get_ClipCaps_0;
	}
}
