using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	// Token: 0x02000030 RID: 48
	[Serializable]
	public class MarkerTrack : TrackAsset
	{
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00012C24 File Offset: 0x00010E24
		public unsafe override IEnumerable<PlayableBinding> outputs
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135787, XrefRangeEnd = 1135809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MarkerTrack.NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<PlayableBinding>>(intPtr3) : null;
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00012C88 File Offset: 0x00010E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1135809, XrefRangeEnd = 1135813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MarkerTrack()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MarkerTrack>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MarkerTrack.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00012CD4 File Offset: 0x00010ED4
		// Note: this type is marked as 'beforefieldinit'.
		static MarkerTrack()
		{
			Il2CppClassPointerStore<MarkerTrack>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "MarkerTrack");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MarkerTrack>.NativeClassPtr);
			MarkerTrack.NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerTrack>.NativeClassPtr, 100663769);
			MarkerTrack.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MarkerTrack>.NativeClassPtr, 100663770);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00006468 File Offset: 0x00004668
		public MarkerTrack(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_get_outputs_Public_Virtual_get_IEnumerable_1_PlayableBinding_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
