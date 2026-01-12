using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Sanford.Multimedia.Midi
{
	// Token: 0x02000015 RID: 21
	public class MidiMessageBase : Object
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00005964 File Offset: 0x00003B64
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiMessageBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiMessageBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiMessageBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000059AF File Offset: 0x00003BAF
		// Note: this type is marked as 'beforefieldinit'.
		static MidiMessageBase()
		{
			Il2CppClassPointerStore<MidiMessageBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Sanford.Multimedia.Midi.dll", "Sanford.Multimedia.Midi", "MidiMessageBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiMessageBase>.NativeClassPtr);
			MidiMessageBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiMessageBase>.NativeClassPtr, 100663385);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000028DC File Offset: 0x00000ADC
		public MidiMessageBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
