using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.Events;

namespace MidiPlayerTK
{
	// Token: 0x0200016A RID: 362
	[Serializable]
	public class EventEndMidiClass : UnityEvent<string, EventEndMidiEnum>
	{
		// Token: 0x06004396 RID: 17302 RVA: 0x0016B9F4 File Offset: 0x00169BF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 161472, RefRangeEnd = 161474, XrefRangeStart = 161469, XrefRangeEnd = 161472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventEndMidiClass()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventEndMidiClass>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventEndMidiClass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004397 RID: 17303 RVA: 0x0016BA3F File Offset: 0x00169C3F
		// Note: this type is marked as 'beforefieldinit'.
		static EventEndMidiClass()
		{
			Il2CppClassPointerStore<EventEndMidiClass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "EventEndMidiClass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventEndMidiClass>.NativeClassPtr);
			EventEndMidiClass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventEndMidiClass>.NativeClassPtr, 100674296);
		}

		// Token: 0x06004398 RID: 17304 RVA: 0x0016BA78 File Offset: 0x00169C78
		public EventEndMidiClass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003775 RID: 14197
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
