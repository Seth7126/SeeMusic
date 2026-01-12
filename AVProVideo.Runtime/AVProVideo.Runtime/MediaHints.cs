using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000045 RID: 69
	[Serializable]
	[StructLayout(2)]
	public struct MediaHints
	{
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0001F9EC File Offset: 0x0001DBEC
		public unsafe static MediaHints Default
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058756, XrefRangeEnd = 1058760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaHints.NativeMethodInfoPtr_get_Default_Public_Static_get_MediaHints_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001FA30 File Offset: 0x0001DC30
		// Note: this type is marked as 'beforefieldinit'.
		static MediaHints()
		{
			Il2CppClassPointerStore<MediaHints>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "MediaHints");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaHints>.NativeClassPtr);
			MediaHints.NativeFieldInfoPtr_transparency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaHints>.NativeClassPtr, "transparency");
			MediaHints.NativeFieldInfoPtr_alphaPacking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaHints>.NativeClassPtr, "alphaPacking");
			MediaHints.NativeFieldInfoPtr_stereoPacking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaHints>.NativeClassPtr, "stereoPacking");
			MediaHints.NativeFieldInfoPtr_defaultHints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaHints>.NativeClassPtr, "defaultHints");
			MediaHints.NativeMethodInfoPtr_get_Default_Public_Static_get_MediaHints_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaHints>.NativeClassPtr, 100664074);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001FAC4 File Offset: 0x0001DCC4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MediaHints>.NativeClassPtr, ref this));
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x0001FAD8 File Offset: 0x0001DCD8
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0001FAF6 File Offset: 0x0001DCF6
		public unsafe static MediaHints defaultHints
		{
			get
			{
				MediaHints mediaHints;
				IL2CPP.il2cpp_field_static_get_value(MediaHints.NativeFieldInfoPtr_defaultHints, (void*)(&mediaHints));
				return mediaHints;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MediaHints.NativeFieldInfoPtr_defaultHints, (void*)(&value));
			}
		}

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeFieldInfoPtr_transparency;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeFieldInfoPtr_alphaPacking;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeFieldInfoPtr_stereoPacking;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeFieldInfoPtr_defaultHints;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_get_Default_Public_Static_get_MediaHints_0;

		// Token: 0x04000517 RID: 1303
		[FieldOffset(0)]
		public TransparencyMode transparency;

		// Token: 0x04000518 RID: 1304
		[FieldOffset(4)]
		public AlphaPacking alphaPacking;

		// Token: 0x04000519 RID: 1305
		[FieldOffset(8)]
		public StereoPacking stereoPacking;
	}
}
