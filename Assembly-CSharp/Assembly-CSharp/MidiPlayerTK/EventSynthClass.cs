using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.Events;

namespace MidiPlayerTK
{
	// Token: 0x0200004E RID: 78
	[Serializable]
	public class EventSynthClass : UnityEvent<string>
	{
		// Token: 0x06000EC3 RID: 3779 RVA: 0x000581D0 File Offset: 0x000563D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 49391, RefRangeEnd = 49393, XrefRangeStart = 49388, XrefRangeEnd = 49391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventSynthClass()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventSynthClass>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventSynthClass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0005821B File Offset: 0x0005641B
		// Note: this type is marked as 'beforefieldinit'.
		static EventSynthClass()
		{
			Il2CppClassPointerStore<EventSynthClass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "EventSynthClass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventSynthClass>.NativeClassPtr);
			EventSynthClass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventSynthClass>.NativeClassPtr, 100666022);
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x00058254 File Offset: 0x00056454
		public EventSynthClass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C8B RID: 3211
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
