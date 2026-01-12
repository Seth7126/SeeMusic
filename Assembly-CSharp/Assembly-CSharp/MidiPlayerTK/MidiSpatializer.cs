using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace MidiPlayerTK
{
	// Token: 0x020003A3 RID: 931
	public class MidiSpatializer : MidiFilePlayer
	{
		// Token: 0x0600A5AB RID: 42411 RVA: 0x0036C7E0 File Offset: 0x0036A9E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 390618, XrefRangeEnd = 390631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSpatializer.NativeMethodInfoPtr_Awake_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A5AC RID: 42412 RVA: 0x0036C824 File Offset: 0x0036AA24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 390631, XrefRangeEnd = 390641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSpatializer.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A5AD RID: 42413 RVA: 0x0036C868 File Offset: 0x0036AA68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 390661, RefRangeEnd = 390662, XrefRangeStart = 390641, XrefRangeEnd = 390661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_RefreshedUsedSynth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSpatializer.NativeMethodInfoPtr_MPTK_RefreshedUsedSynth_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A5AE RID: 42414 RVA: 0x0036C8AC File Offset: 0x0036AAAC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_DisableUnsedSynth(int countOfUsefulSynth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref countOfUsefulSynth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSpatializer.NativeMethodInfoPtr_MPTK_DisableUnsedSynth_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A5AF RID: 42415 RVA: 0x0036C900 File Offset: 0x0036AB00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiSpatializer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSpatializer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSpatializer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A5B0 RID: 42416 RVA: 0x0036C94C File Offset: 0x0036AB4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 390662, XrefRangeEnd = 390670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Start_b__1_0(string midiName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(midiName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSpatializer.NativeMethodInfoPtr__Start_b__1_0_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A5B1 RID: 42417 RVA: 0x0036C9A8 File Offset: 0x0036ABA8
		// Note: this type is marked as 'beforefieldinit'.
		static MidiSpatializer()
		{
			Il2CppClassPointerStore<MidiSpatializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiSpatializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSpatializer>.NativeClassPtr);
			MidiSpatializer.NativeMethodInfoPtr_Awake_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSpatializer>.NativeClassPtr, 100689282);
			MidiSpatializer.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSpatializer>.NativeClassPtr, 100689283);
			MidiSpatializer.NativeMethodInfoPtr_MPTK_RefreshedUsedSynth_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSpatializer>.NativeClassPtr, 100689284);
			MidiSpatializer.NativeMethodInfoPtr_MPTK_DisableUnsedSynth_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSpatializer>.NativeClassPtr, 100689285);
			MidiSpatializer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSpatializer>.NativeClassPtr, 100689286);
			MidiSpatializer.NativeMethodInfoPtr__Start_b__1_0_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSpatializer>.NativeClassPtr, 100689287);
		}

		// Token: 0x0600A5B2 RID: 42418 RVA: 0x0029C790 File Offset: 0x0029A990
		public MidiSpatializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040085D7 RID: 34263
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Void_0;

		// Token: 0x040085D8 RID: 34264
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x040085D9 RID: 34265
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_RefreshedUsedSynth_Public_Void_0;

		// Token: 0x040085DA RID: 34266
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_DisableUnsedSynth_Public_Void_Int32_0;

		// Token: 0x040085DB RID: 34267
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040085DC RID: 34268
		private static readonly IntPtr NativeMethodInfoPtr__Start_b__1_0_Private_Void_String_0;
	}
}
