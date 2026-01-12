using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000029 RID: 41
	public class ResolveToRenderTexture : MonoBehaviour
	{
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00013FF4 File Offset: 0x000121F4
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x0001404C File Offset: 0x0001224C
		public unsafe MediaPlayer MediaPlayer
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_get_MediaPlayer_Public_get_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057730, XrefRangeEnd = 1057736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_set_MediaPlayer_Public_set_Void_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x000140A8 File Offset: 0x000122A8
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x000140F8 File Offset: 0x000122F8
		public unsafe VideoResolveOptions VideoResolveOptions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_get_VideoResolveOptions_Public_get_VideoResolveOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_set_VideoResolveOptions_Public_set_Void_VideoResolveOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0001414C File Offset: 0x0001234C
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x000141A4 File Offset: 0x000123A4
		public unsafe RenderTexture ExternalTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_get_ExternalTexture_Public_get_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_set_ExternalTexture_Public_set_Void_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00014200 File Offset: 0x00012400
		public unsafe RenderTexture TargetTexture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057736, XrefRangeEnd = 1057740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_get_TargetTexture_Public_get_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00014258 File Offset: 0x00012458
		[CallerCount(0)]
		public unsafe void SetMaterialDirty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_SetMaterialDirty_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0001429C File Offset: 0x0001249C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeMediaPlayer(MediaPlayer mediaPlayer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mediaPlayer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_ChangeMediaPlayer_Private_Void_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x000142F8 File Offset: 0x000124F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057740, XrefRangeEnd = 1057762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0001433C File Offset: 0x0001253C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057762, XrefRangeEnd = 1057763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00014380 File Offset: 0x00012580
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1057807, RefRangeEnd = 1057810, XrefRangeStart = 1057763, XrefRangeEnd = 1057807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Resolve()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_Resolve_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x000143C4 File Offset: 0x000125C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057810, XrefRangeEnd = 1057816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00014408 File Offset: 0x00012608
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057816, XrefRangeEnd = 1057824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0001444C File Offset: 0x0001264C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057824, XrefRangeEnd = 1057826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResolveToRenderTexture()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveToRenderTexture.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00014498 File Offset: 0x00012698
		// Note: this type is marked as 'beforefieldinit'.
		static ResolveToRenderTexture()
		{
			Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "ResolveToRenderTexture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr);
			ResolveToRenderTexture.NativeFieldInfoPtr__mediaPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_mediaPlayer");
			ResolveToRenderTexture.NativeFieldInfoPtr__options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_options");
			ResolveToRenderTexture.NativeFieldInfoPtr__resolveFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_resolveFlags");
			ResolveToRenderTexture.NativeFieldInfoPtr__externalTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_externalTexture");
			ResolveToRenderTexture.NativeFieldInfoPtr__materialResolve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_materialResolve");
			ResolveToRenderTexture.NativeFieldInfoPtr__isMaterialSetup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_isMaterialSetup");
			ResolveToRenderTexture.NativeFieldInfoPtr__isMaterialDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_isMaterialDirty");
			ResolveToRenderTexture.NativeFieldInfoPtr__isMaterialOES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_isMaterialOES");
			ResolveToRenderTexture.NativeFieldInfoPtr__internalTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_internalTexture");
			ResolveToRenderTexture.NativeFieldInfoPtr__textureFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_textureFrameCount");
			ResolveToRenderTexture.NativeFieldInfoPtr__materialBlit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_materialBlit");
			ResolveToRenderTexture.NativeFieldInfoPtr__srcTexId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, "_srcTexId");
			ResolveToRenderTexture.NativeMethodInfoPtr_get_MediaPlayer_Public_get_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663727);
			ResolveToRenderTexture.NativeMethodInfoPtr_set_MediaPlayer_Public_set_Void_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663728);
			ResolveToRenderTexture.NativeMethodInfoPtr_get_VideoResolveOptions_Public_get_VideoResolveOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663729);
			ResolveToRenderTexture.NativeMethodInfoPtr_set_VideoResolveOptions_Public_set_Void_VideoResolveOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663730);
			ResolveToRenderTexture.NativeMethodInfoPtr_get_ExternalTexture_Public_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663731);
			ResolveToRenderTexture.NativeMethodInfoPtr_set_ExternalTexture_Public_set_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663732);
			ResolveToRenderTexture.NativeMethodInfoPtr_get_TargetTexture_Public_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663733);
			ResolveToRenderTexture.NativeMethodInfoPtr_SetMaterialDirty_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663734);
			ResolveToRenderTexture.NativeMethodInfoPtr_ChangeMediaPlayer_Private_Void_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663735);
			ResolveToRenderTexture.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663736);
			ResolveToRenderTexture.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663737);
			ResolveToRenderTexture.NativeMethodInfoPtr_Resolve_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663738);
			ResolveToRenderTexture.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663739);
			ResolveToRenderTexture.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663740);
			ResolveToRenderTexture.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveToRenderTexture>.NativeClassPtr, 100663741);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x000041E8 File Offset: 0x000023E8
		public ResolveToRenderTexture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x000146E4 File Offset: 0x000128E4
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x00014718 File Offset: 0x00012918
		public unsafe MediaPlayer _mediaPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__mediaPlayer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__mediaPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00014740 File Offset: 0x00012940
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x00014768 File Offset: 0x00012968
		public unsafe VideoResolveOptions _options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__options);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__options)) = value;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0001478C File Offset: 0x0001298C
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x000147B4 File Offset: 0x000129B4
		public unsafe VideoRender.ResolveFlags _resolveFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__resolveFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__resolveFlags)) = value;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x000147D8 File Offset: 0x000129D8
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x0001480C File Offset: 0x00012A0C
		public unsafe RenderTexture _externalTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__externalTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__externalTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00014834 File Offset: 0x00012A34
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x00014868 File Offset: 0x00012A68
		public unsafe Material _materialResolve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__materialResolve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__materialResolve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00014890 File Offset: 0x00012A90
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x000148B8 File Offset: 0x00012AB8
		public unsafe bool _isMaterialSetup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__isMaterialSetup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__isMaterialSetup)) = value;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x000148DC File Offset: 0x00012ADC
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x00014904 File Offset: 0x00012B04
		public unsafe bool _isMaterialDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__isMaterialDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__isMaterialDirty)) = value;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00014928 File Offset: 0x00012B28
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x00014950 File Offset: 0x00012B50
		public unsafe bool _isMaterialOES
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__isMaterialOES);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__isMaterialOES)) = value;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00014974 File Offset: 0x00012B74
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x000149A8 File Offset: 0x00012BA8
		public unsafe RenderTexture _internalTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__internalTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__internalTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x000149D0 File Offset: 0x00012BD0
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x000149F8 File Offset: 0x00012BF8
		public unsafe int _textureFrameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__textureFrameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__textureFrameCount)) = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00014A1C File Offset: 0x00012C1C
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x00014A50 File Offset: 0x00012C50
		public unsafe Material _materialBlit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__materialBlit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__materialBlit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00014A78 File Offset: 0x00012C78
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x00014AA0 File Offset: 0x00012CA0
		public unsafe int _srcTexId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__srcTexId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResolveToRenderTexture.NativeFieldInfoPtr__srcTexId)) = value;
			}
		}

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeFieldInfoPtr__mediaPlayer;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeFieldInfoPtr__options;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeFieldInfoPtr__resolveFlags;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeFieldInfoPtr__externalTexture;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeFieldInfoPtr__materialResolve;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeFieldInfoPtr__isMaterialSetup;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeFieldInfoPtr__isMaterialDirty;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeFieldInfoPtr__isMaterialOES;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeFieldInfoPtr__internalTexture;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeFieldInfoPtr__textureFrameCount;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeFieldInfoPtr__materialBlit;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeFieldInfoPtr__srcTexId;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeMethodInfoPtr_get_MediaPlayer_Public_get_MediaPlayer_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr_set_MediaPlayer_Public_set_Void_MediaPlayer_0;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeMethodInfoPtr_get_VideoResolveOptions_Public_get_VideoResolveOptions_0;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_set_VideoResolveOptions_Public_set_Void_VideoResolveOptions_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr_get_ExternalTexture_Public_get_RenderTexture_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_set_ExternalTexture_Public_set_Void_RenderTexture_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetTexture_Public_get_RenderTexture_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_SetMaterialDirty_Public_Void_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_ChangeMediaPlayer_Private_Void_MediaPlayer_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeMethodInfoPtr_Resolve_Public_Void_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
