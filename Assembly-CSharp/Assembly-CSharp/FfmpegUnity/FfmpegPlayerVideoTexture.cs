using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace FfmpegUnity
{
	// Token: 0x02000104 RID: 260
	public class FfmpegPlayerVideoTexture : MonoBehaviour
	{
		// Token: 0x06002F9D RID: 12189 RVA: 0x001000B0 File Offset: 0x000FE2B0
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FfmpegPlayerVideoTexture()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FfmpegPlayerVideoTexture>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FfmpegPlayerVideoTexture.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x001000FC File Offset: 0x000FE2FC
		// Note: this type is marked as 'beforefieldinit'.
		static FfmpegPlayerVideoTexture()
		{
			Il2CppClassPointerStore<FfmpegPlayerVideoTexture>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "FfmpegUnity", "FfmpegPlayerVideoTexture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FfmpegPlayerVideoTexture>.NativeClassPtr);
			FfmpegPlayerVideoTexture.NativeFieldInfoPtr_VideoTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FfmpegPlayerVideoTexture>.NativeClassPtr, "VideoTexture");
			FfmpegPlayerVideoTexture.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FfmpegPlayerVideoTexture>.NativeClassPtr, 100670840);
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x000057FC File Offset: 0x000039FC
		public FfmpegPlayerVideoTexture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06002FA0 RID: 12192 RVA: 0x00100154 File Offset: 0x000FE354
		// (set) Token: 0x06002FA1 RID: 12193 RVA: 0x00100188 File Offset: 0x000FE388
		public unsafe Texture VideoTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerVideoTexture.NativeFieldInfoPtr_VideoTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FfmpegPlayerVideoTexture.NativeFieldInfoPtr_VideoTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400266B RID: 9835
		private static readonly IntPtr NativeFieldInfoPtr_VideoTexture;

		// Token: 0x0400266C RID: 9836
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
