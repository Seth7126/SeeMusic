using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.Events;

namespace MidiPlayerTK
{
	// Token: 0x020003E1 RID: 993
	[Serializable]
	public class EventStartMidiClass : UnityEvent<string>
	{
		// Token: 0x0600B1C1 RID: 45505 RVA: 0x003AE464 File Offset: 0x003AC664
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 419137, RefRangeEnd = 419139, XrefRangeStart = 419134, XrefRangeEnd = 419137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventStartMidiClass()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventStartMidiClass>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventStartMidiClass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1C2 RID: 45506 RVA: 0x003AE4AF File Offset: 0x003AC6AF
		// Note: this type is marked as 'beforefieldinit'.
		static EventStartMidiClass()
		{
			Il2CppClassPointerStore<EventStartMidiClass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "EventStartMidiClass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventStartMidiClass>.NativeClassPtr);
			EventStartMidiClass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventStartMidiClass>.NativeClassPtr, 100691572);
		}

		// Token: 0x0600B1C3 RID: 45507 RVA: 0x00058254 File Offset: 0x00056454
		public EventStartMidiClass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400905F RID: 36959
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
