using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace NatML.API.Types
{
	// Token: 0x0200003C RID: 60
	[Serializable]
	public sealed class AudioFormat : Object
	{
		// Token: 0x060002ED RID: 749 RVA: 0x00010110 File Offset: 0x0000E310
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioFormat()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioFormat>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioFormat.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0001015C File Offset: 0x0000E35C
		// Note: this type is marked as 'beforefieldinit'.
		static AudioFormat()
		{
			Il2CppClassPointerStore<AudioFormat>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Types", "AudioFormat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioFormat>.NativeClassPtr);
			AudioFormat.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioFormat>.NativeClassPtr, "sampleRate");
			AudioFormat.NativeFieldInfoPtr_channelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioFormat>.NativeClassPtr, "channelCount");
			AudioFormat.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioFormat>.NativeClassPtr, 100663611);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00002833 File Offset: 0x00000A33
		public AudioFormat(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x000101C8 File Offset: 0x0000E3C8
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x000101F0 File Offset: 0x0000E3F0
		public unsafe int sampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioFormat.NativeFieldInfoPtr_sampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioFormat.NativeFieldInfoPtr_sampleRate)) = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00010214 File Offset: 0x0000E414
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x0001023C File Offset: 0x0000E43C
		public unsafe int channelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioFormat.NativeFieldInfoPtr_channelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioFormat.NativeFieldInfoPtr_channelCount)) = value;
			}
		}

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeFieldInfoPtr_channelCount;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
