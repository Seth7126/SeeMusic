using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Events;

namespace MidiPlayerTK
{
	// Token: 0x02000457 RID: 1111
	[Serializable]
	public class EventNotesMidiClass : UnityEvent<List<MPTKEvent>>
	{
		// Token: 0x0600CA19 RID: 51737 RVA: 0x0042DFAC File Offset: 0x0042C1AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 476836, RefRangeEnd = 476837, XrefRangeStart = 476833, XrefRangeEnd = 476836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventNotesMidiClass()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventNotesMidiClass>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventNotesMidiClass.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600CA1A RID: 51738 RVA: 0x0042DFF7 File Offset: 0x0042C1F7
		// Note: this type is marked as 'beforefieldinit'.
		static EventNotesMidiClass()
		{
			Il2CppClassPointerStore<EventNotesMidiClass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "EventNotesMidiClass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventNotesMidiClass>.NativeClassPtr);
			EventNotesMidiClass.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventNotesMidiClass>.NativeClassPtr, 100695457);
		}

		// Token: 0x0600CA1B RID: 51739 RVA: 0x0042E030 File Offset: 0x0042C230
		public EventNotesMidiClass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400A433 RID: 42035
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
