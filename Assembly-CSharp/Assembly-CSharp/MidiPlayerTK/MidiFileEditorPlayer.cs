using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace MidiPlayerTK
{
	// Token: 0x020002CE RID: 718
	public class MidiFileEditorPlayer : MidiFilePlayer
	{
		// Token: 0x0600808B RID: 32907 RVA: 0x002AB740 File Offset: 0x002A9940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiFileEditorPlayer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFileEditorPlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileEditorPlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600808C RID: 32908 RVA: 0x002AB78B File Offset: 0x002A998B
		// Note: this type is marked as 'beforefieldinit'.
		static MidiFileEditorPlayer()
		{
			Il2CppClassPointerStore<MidiFileEditorPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiFileEditorPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFileEditorPlayer>.NativeClassPtr);
			MidiFileEditorPlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileEditorPlayer>.NativeClassPtr, 100683660);
		}

		// Token: 0x0600808D RID: 32909 RVA: 0x0029C790 File Offset: 0x0029A990
		public MidiFileEditorPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400680F RID: 26639
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
