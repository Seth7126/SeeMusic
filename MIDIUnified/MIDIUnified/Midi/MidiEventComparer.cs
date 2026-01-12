using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x02000105 RID: 261
	public class MidiEventComparer : Object
	{
		// Token: 0x06001172 RID: 4466 RVA: 0x0004EFF8 File Offset: 0x0004D1F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955316, XrefRangeEnd = 955321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Compare(MidiEvent x, MidiEvent y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_MidiEvent_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x0004F078 File Offset: 0x0004D278
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiEventComparer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiEventComparer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x0004F0C4 File Offset: 0x0004D2C4
		// Note: this type is marked as 'beforefieldinit'.
		static MidiEventComparer()
		{
			Il2CppClassPointerStore<MidiEventComparer>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "MidiEventComparer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiEventComparer>.NativeClassPtr);
			MidiEventComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_MidiEvent_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventComparer>.NativeClassPtr, 100665136);
			MidiEventComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventComparer>.NativeClassPtr, 100665137);
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiEventComparer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000DFE RID: 3582
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_MidiEvent_MidiEvent_0;

		// Token: 0x04000DFF RID: 3583
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
