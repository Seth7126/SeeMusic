using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.Events;

namespace MidiPlayerTK
{
	// Token: 0x020003C6 RID: 966
	[Serializable]
	public class EventMidiClass : UnityEvent<MPTKEvent>
	{
		// Token: 0x0600AB46 RID: 43846 RVA: 0x0038AF40 File Offset: 0x00389140
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 400166, RefRangeEnd = 400167, XrefRangeStart = 400163, XrefRangeEnd = 400166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventMidiClass()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventMidiClass>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventMidiClass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AB47 RID: 43847 RVA: 0x0038AF8B File Offset: 0x0038918B
		// Note: this type is marked as 'beforefieldinit'.
		static EventMidiClass()
		{
			Il2CppClassPointerStore<EventMidiClass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "EventMidiClass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventMidiClass>.NativeClassPtr);
			EventMidiClass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventMidiClass>.NativeClassPtr, 100690310);
		}

		// Token: 0x0600AB48 RID: 43848 RVA: 0x0038AFC4 File Offset: 0x003891C4
		public EventMidiClass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04008AB5 RID: 35509
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
