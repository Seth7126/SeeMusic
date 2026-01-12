using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Sanford.Multimedia.Midi
{
	// Token: 0x02000012 RID: 18
	public class TempoChangeBuilder : Object
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x000051F4 File Offset: 0x000033F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173611, XrefRangeEnd = 1173612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TempoChangeBuilder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TempoChangeBuilder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TempoChangeBuilder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005240 File Offset: 0x00003440
		// Note: this type is marked as 'beforefieldinit'.
		static TempoChangeBuilder()
		{
			Il2CppClassPointerStore<TempoChangeBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Sanford.Multimedia.Midi.dll", "Sanford.Multimedia.Midi", "TempoChangeBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TempoChangeBuilder>.NativeClassPtr);
			TempoChangeBuilder.NativeFieldInfoPtr_tempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TempoChangeBuilder>.NativeClassPtr, "tempo");
			TempoChangeBuilder.NativeFieldInfoPtr_changed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TempoChangeBuilder>.NativeClassPtr, "changed");
			TempoChangeBuilder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TempoChangeBuilder>.NativeClassPtr, 100663373);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000028DC File Offset: 0x00000ADC
		public TempoChangeBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000052AC File Offset: 0x000034AC
		// (set) Token: 0x060000BA RID: 186 RVA: 0x000052D4 File Offset: 0x000034D4
		public unsafe int tempo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TempoChangeBuilder.NativeFieldInfoPtr_tempo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TempoChangeBuilder.NativeFieldInfoPtr_tempo)) = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000052F8 File Offset: 0x000034F8
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00005320 File Offset: 0x00003520
		public unsafe bool changed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TempoChangeBuilder.NativeFieldInfoPtr_changed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TempoChangeBuilder.NativeFieldInfoPtr_changed)) = value;
			}
		}

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeFieldInfoPtr_tempo;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr_changed;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
