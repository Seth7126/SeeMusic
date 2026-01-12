using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000007 RID: 7
public class AnimateSprite : MonoBehaviour
{
	// Token: 0x17000042 RID: 66
	// (get) Token: 0x06000083 RID: 131 RVA: 0x00004860 File Offset: 0x00002A60
	// (set) Token: 0x06000082 RID: 130 RVA: 0x0000480C File Offset: 0x00002A0C
	public unsafe float spritesPerSecond
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_get_spritesPerSecond_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_set_spritesPerSecond_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x06000085 RID: 133 RVA: 0x00004904 File Offset: 0x00002B04
	// (set) Token: 0x06000084 RID: 132 RVA: 0x000048B0 File Offset: 0x00002AB0
	public unsafe float spriteDuration
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_get_spriteDuration_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_set_spriteDuration_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000044 RID: 68
	// (get) Token: 0x06000087 RID: 135 RVA: 0x000049A8 File Offset: 0x00002BA8
	// (set) Token: 0x06000086 RID: 134 RVA: 0x00004954 File Offset: 0x00002B54
	public unsafe AnimateSprite.AnimateState state
	{
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_get_state_Public_get_AnimateState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_set_state_Public_set_Void_AnimateState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06000088 RID: 136 RVA: 0x000049F8 File Offset: 0x00002BF8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114564, XrefRangeEnd = 1114588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00004A3C File Offset: 0x00002C3C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114588, XrefRangeEnd = 1114599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Play()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_Play_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x00004A80 File Offset: 0x00002C80
	[CallerCount(0)]
	public unsafe void Pause()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_Pause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00004AC4 File Offset: 0x00002CC4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114599, XrefRangeEnd = 1114601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Stop()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600008C RID: 140 RVA: 0x00004B08 File Offset: 0x00002D08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114601, XrefRangeEnd = 1114602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetSprite()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_ResetSprite_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00004B4C File Offset: 0x00002D4C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114602, XrefRangeEnd = 1114603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Reset()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00004B90 File Offset: 0x00002D90
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 1114612, RefRangeEnd = 1114618, XrefRangeStart = 1114603, XrefRangeEnd = 1114612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSprite()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_SetSprite_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600008F RID: 143 RVA: 0x00004BD4 File Offset: 0x00002DD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114618, XrefRangeEnd = 1114619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00004C18 File Offset: 0x00002E18
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114619, XrefRangeEnd = 1114622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayAnimation()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_PlayAnimation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00004C5C File Offset: 0x00002E5C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1114633, RefRangeEnd = 1114634, XrefRangeStart = 1114622, XrefRangeEnd = 1114633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PlayAnimationFinished()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr_PlayAnimationFinished_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000092 RID: 146 RVA: 0x00004CA0 File Offset: 0x00002EA0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114634, XrefRangeEnd = 1114635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AnimateSprite()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnimateSprite.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00004CEC File Offset: 0x00002EEC
	// Note: this type is marked as 'beforefieldinit'.
	static AnimateSprite()
	{
		Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "AnimateSprite");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr);
		AnimateSprite.NativeFieldInfoPtr_spriteRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "spriteRenderer");
		AnimateSprite.NativeFieldInfoPtr_image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "image");
		AnimateSprite.NativeFieldInfoPtr__spritePerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "_spritePerSecond");
		AnimateSprite.NativeFieldInfoPtr__spriteDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "_spriteDuration");
		AnimateSprite.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "_state");
		AnimateSprite.NativeFieldInfoPtr_OnStateChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "OnStateChanged");
		AnimateSprite.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "type");
		AnimateSprite.NativeFieldInfoPtr_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "direction");
		AnimateSprite.NativeFieldInfoPtr_playOnAwake = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "playOnAwake");
		AnimateSprite.NativeFieldInfoPtr_delayed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "delayed");
		AnimateSprite.NativeFieldInfoPtr_delayMIN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "delayMIN");
		AnimateSprite.NativeFieldInfoPtr_delayMAX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "delayMAX");
		AnimateSprite.NativeFieldInfoPtr_delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "delay");
		AnimateSprite.NativeFieldInfoPtr_playOnceRepeated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "playOnceRepeated");
		AnimateSprite.NativeFieldInfoPtr_audioClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "audioClip");
		AnimateSprite.NativeFieldInfoPtr_sprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "sprites");
		AnimateSprite.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "index");
		AnimateSprite.NativeFieldInfoPtr_indexDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "indexDirection");
		AnimateSprite.NativeFieldInfoPtr_timeElapsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "timeElapsed");
		AnimateSprite.NativeFieldInfoPtr_delayElapsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "delayElapsed");
		AnimateSprite.NativeFieldInfoPtr_loops = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "loops");
		AnimateSprite.NativeFieldInfoPtr_setSpriteIndexOnPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "setSpriteIndexOnPlay");
		AnimateSprite.NativeFieldInfoPtr_firstSpriteAfterDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, "firstSpriteAfterDelay");
		AnimateSprite.NativeMethodInfoPtr_set_spritesPerSecond_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663374);
		AnimateSprite.NativeMethodInfoPtr_get_spritesPerSecond_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663375);
		AnimateSprite.NativeMethodInfoPtr_set_spriteDuration_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663376);
		AnimateSprite.NativeMethodInfoPtr_get_spriteDuration_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663377);
		AnimateSprite.NativeMethodInfoPtr_set_state_Public_set_Void_AnimateState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663378);
		AnimateSprite.NativeMethodInfoPtr_get_state_Public_get_AnimateState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663379);
		AnimateSprite.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663380);
		AnimateSprite.NativeMethodInfoPtr_Play_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663381);
		AnimateSprite.NativeMethodInfoPtr_Pause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663382);
		AnimateSprite.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663383);
		AnimateSprite.NativeMethodInfoPtr_ResetSprite_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663384);
		AnimateSprite.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663385);
		AnimateSprite.NativeMethodInfoPtr_SetSprite_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663386);
		AnimateSprite.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663387);
		AnimateSprite.NativeMethodInfoPtr_PlayAnimation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663388);
		AnimateSprite.NativeMethodInfoPtr_PlayAnimationFinished_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663389);
		AnimateSprite.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnimateSprite>.NativeClassPtr, 100663390);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00002C74 File Offset: 0x00000E74
	public AnimateSprite(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x06000095 RID: 149 RVA: 0x0000503C File Offset: 0x0000323C
	// (set) Token: 0x06000096 RID: 150 RVA: 0x00005070 File Offset: 0x00003270
	public unsafe SpriteRenderer spriteRenderer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_spriteRenderer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpriteRenderer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_spriteRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x06000097 RID: 151 RVA: 0x00005098 File Offset: 0x00003298
	// (set) Token: 0x06000098 RID: 152 RVA: 0x000050CC File Offset: 0x000032CC
	public unsafe Image image
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_image);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_image), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x06000099 RID: 153 RVA: 0x000050F4 File Offset: 0x000032F4
	// (set) Token: 0x0600009A RID: 154 RVA: 0x0000511C File Offset: 0x0000331C
	public unsafe float _spritePerSecond
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr__spritePerSecond);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr__spritePerSecond)) = value;
		}
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x0600009B RID: 155 RVA: 0x00005140 File Offset: 0x00003340
	// (set) Token: 0x0600009C RID: 156 RVA: 0x00005168 File Offset: 0x00003368
	public unsafe float _spriteDuration
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr__spriteDuration);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr__spriteDuration)) = value;
		}
	}

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x0600009D RID: 157 RVA: 0x0000518C File Offset: 0x0000338C
	// (set) Token: 0x0600009E RID: 158 RVA: 0x000051B4 File Offset: 0x000033B4
	public unsafe AnimateSprite.AnimateState _state
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr__state);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr__state)) = value;
		}
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x0600009F RID: 159 RVA: 0x000051D8 File Offset: 0x000033D8
	// (set) Token: 0x060000A0 RID: 160 RVA: 0x0000520C File Offset: 0x0000340C
	public unsafe Action<AnimateSprite.AnimateState> OnStateChanged
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_OnStateChanged);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AnimateSprite.AnimateState>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_OnStateChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x060000A1 RID: 161 RVA: 0x00005234 File Offset: 0x00003434
	// (set) Token: 0x060000A2 RID: 162 RVA: 0x0000525C File Offset: 0x0000345C
	public unsafe AnimateSprite.AnimateType type
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_type);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_type)) = value;
		}
	}

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x060000A3 RID: 163 RVA: 0x00005280 File Offset: 0x00003480
	// (set) Token: 0x060000A4 RID: 164 RVA: 0x000052A8 File Offset: 0x000034A8
	public unsafe AnimateSprite.AnimateDirection direction
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_direction);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_direction)) = value;
		}
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x060000A5 RID: 165 RVA: 0x000052CC File Offset: 0x000034CC
	// (set) Token: 0x060000A6 RID: 166 RVA: 0x000052F4 File Offset: 0x000034F4
	public unsafe bool playOnAwake
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_playOnAwake);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_playOnAwake)) = value;
		}
	}

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x060000A7 RID: 167 RVA: 0x00005318 File Offset: 0x00003518
	// (set) Token: 0x060000A8 RID: 168 RVA: 0x00005340 File Offset: 0x00003540
	public unsafe bool delayed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_delayed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_delayed)) = value;
		}
	}

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x060000A9 RID: 169 RVA: 0x00005364 File Offset: 0x00003564
	// (set) Token: 0x060000AA RID: 170 RVA: 0x0000538C File Offset: 0x0000358C
	public unsafe float delayMIN
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_delayMIN);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_delayMIN)) = value;
		}
	}

	// Token: 0x17000036 RID: 54
	// (get) Token: 0x060000AB RID: 171 RVA: 0x000053B0 File Offset: 0x000035B0
	// (set) Token: 0x060000AC RID: 172 RVA: 0x000053D8 File Offset: 0x000035D8
	public unsafe float delayMAX
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_delayMAX);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_delayMAX)) = value;
		}
	}

	// Token: 0x17000037 RID: 55
	// (get) Token: 0x060000AD RID: 173 RVA: 0x000053FC File Offset: 0x000035FC
	// (set) Token: 0x060000AE RID: 174 RVA: 0x00005424 File Offset: 0x00003624
	public unsafe float delay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_delay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_delay)) = value;
		}
	}

	// Token: 0x17000038 RID: 56
	// (get) Token: 0x060000AF RID: 175 RVA: 0x00005448 File Offset: 0x00003648
	// (set) Token: 0x060000B0 RID: 176 RVA: 0x00005470 File Offset: 0x00003670
	public unsafe bool playOnceRepeated
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_playOnceRepeated);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_playOnceRepeated)) = value;
		}
	}

	// Token: 0x17000039 RID: 57
	// (get) Token: 0x060000B1 RID: 177 RVA: 0x00005494 File Offset: 0x00003694
	// (set) Token: 0x060000B2 RID: 178 RVA: 0x000054C8 File Offset: 0x000036C8
	public unsafe AudioClip audioClip
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_audioClip);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_audioClip), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700003A RID: 58
	// (get) Token: 0x060000B3 RID: 179 RVA: 0x000054F0 File Offset: 0x000036F0
	// (set) Token: 0x060000B4 RID: 180 RVA: 0x00005524 File Offset: 0x00003724
	public unsafe Il2CppReferenceArray<Sprite> sprites
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_sprites);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Sprite>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_sprites), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000554C File Offset: 0x0000374C
	// (set) Token: 0x060000B6 RID: 182 RVA: 0x00005574 File Offset: 0x00003774
	public unsafe int index
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_index);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_index)) = value;
		}
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x060000B7 RID: 183 RVA: 0x00005598 File Offset: 0x00003798
	// (set) Token: 0x060000B8 RID: 184 RVA: 0x000055C0 File Offset: 0x000037C0
	public unsafe AnimateSprite.AnimateDirection indexDirection
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_indexDirection);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_indexDirection)) = value;
		}
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x060000B9 RID: 185 RVA: 0x000055E4 File Offset: 0x000037E4
	// (set) Token: 0x060000BA RID: 186 RVA: 0x0000560C File Offset: 0x0000380C
	public unsafe float timeElapsed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_timeElapsed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_timeElapsed)) = value;
		}
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x060000BB RID: 187 RVA: 0x00005630 File Offset: 0x00003830
	// (set) Token: 0x060000BC RID: 188 RVA: 0x00005658 File Offset: 0x00003858
	public unsafe float delayElapsed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_delayElapsed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_delayElapsed)) = value;
		}
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x060000BD RID: 189 RVA: 0x0000567C File Offset: 0x0000387C
	// (set) Token: 0x060000BE RID: 190 RVA: 0x000056A4 File Offset: 0x000038A4
	public unsafe int loops
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_loops);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_loops)) = value;
		}
	}

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x060000BF RID: 191 RVA: 0x000056C8 File Offset: 0x000038C8
	// (set) Token: 0x060000C0 RID: 192 RVA: 0x000056F0 File Offset: 0x000038F0
	public unsafe bool setSpriteIndexOnPlay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_setSpriteIndexOnPlay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_setSpriteIndexOnPlay)) = value;
		}
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005714 File Offset: 0x00003914
	// (set) Token: 0x060000C2 RID: 194 RVA: 0x0000573C File Offset: 0x0000393C
	public unsafe bool firstSpriteAfterDelay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_firstSpriteAfterDelay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnimateSprite.NativeFieldInfoPtr_firstSpriteAfterDelay)) = value;
		}
	}

	// Token: 0x04000063 RID: 99
	private static readonly IntPtr NativeFieldInfoPtr_spriteRenderer;

	// Token: 0x04000064 RID: 100
	private static readonly IntPtr NativeFieldInfoPtr_image;

	// Token: 0x04000065 RID: 101
	private static readonly IntPtr NativeFieldInfoPtr__spritePerSecond;

	// Token: 0x04000066 RID: 102
	private static readonly IntPtr NativeFieldInfoPtr__spriteDuration;

	// Token: 0x04000067 RID: 103
	private static readonly IntPtr NativeFieldInfoPtr__state;

	// Token: 0x04000068 RID: 104
	private static readonly IntPtr NativeFieldInfoPtr_OnStateChanged;

	// Token: 0x04000069 RID: 105
	private static readonly IntPtr NativeFieldInfoPtr_type;

	// Token: 0x0400006A RID: 106
	private static readonly IntPtr NativeFieldInfoPtr_direction;

	// Token: 0x0400006B RID: 107
	private static readonly IntPtr NativeFieldInfoPtr_playOnAwake;

	// Token: 0x0400006C RID: 108
	private static readonly IntPtr NativeFieldInfoPtr_delayed;

	// Token: 0x0400006D RID: 109
	private static readonly IntPtr NativeFieldInfoPtr_delayMIN;

	// Token: 0x0400006E RID: 110
	private static readonly IntPtr NativeFieldInfoPtr_delayMAX;

	// Token: 0x0400006F RID: 111
	private static readonly IntPtr NativeFieldInfoPtr_delay;

	// Token: 0x04000070 RID: 112
	private static readonly IntPtr NativeFieldInfoPtr_playOnceRepeated;

	// Token: 0x04000071 RID: 113
	private static readonly IntPtr NativeFieldInfoPtr_audioClip;

	// Token: 0x04000072 RID: 114
	private static readonly IntPtr NativeFieldInfoPtr_sprites;

	// Token: 0x04000073 RID: 115
	private static readonly IntPtr NativeFieldInfoPtr_index;

	// Token: 0x04000074 RID: 116
	private static readonly IntPtr NativeFieldInfoPtr_indexDirection;

	// Token: 0x04000075 RID: 117
	private static readonly IntPtr NativeFieldInfoPtr_timeElapsed;

	// Token: 0x04000076 RID: 118
	private static readonly IntPtr NativeFieldInfoPtr_delayElapsed;

	// Token: 0x04000077 RID: 119
	private static readonly IntPtr NativeFieldInfoPtr_loops;

	// Token: 0x04000078 RID: 120
	private static readonly IntPtr NativeFieldInfoPtr_setSpriteIndexOnPlay;

	// Token: 0x04000079 RID: 121
	private static readonly IntPtr NativeFieldInfoPtr_firstSpriteAfterDelay;

	// Token: 0x0400007A RID: 122
	private static readonly IntPtr NativeMethodInfoPtr_set_spritesPerSecond_Public_set_Void_Single_0;

	// Token: 0x0400007B RID: 123
	private static readonly IntPtr NativeMethodInfoPtr_get_spritesPerSecond_Public_get_Single_0;

	// Token: 0x0400007C RID: 124
	private static readonly IntPtr NativeMethodInfoPtr_set_spriteDuration_Public_set_Void_Single_0;

	// Token: 0x0400007D RID: 125
	private static readonly IntPtr NativeMethodInfoPtr_get_spriteDuration_Public_get_Single_0;

	// Token: 0x0400007E RID: 126
	private static readonly IntPtr NativeMethodInfoPtr_set_state_Public_set_Void_AnimateState_0;

	// Token: 0x0400007F RID: 127
	private static readonly IntPtr NativeMethodInfoPtr_get_state_Public_get_AnimateState_0;

	// Token: 0x04000080 RID: 128
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04000081 RID: 129
	private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_0;

	// Token: 0x04000082 RID: 130
	private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Void_0;

	// Token: 0x04000083 RID: 131
	private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

	// Token: 0x04000084 RID: 132
	private static readonly IntPtr NativeMethodInfoPtr_ResetSprite_Private_Void_0;

	// Token: 0x04000085 RID: 133
	private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

	// Token: 0x04000086 RID: 134
	private static readonly IntPtr NativeMethodInfoPtr_SetSprite_Private_Void_0;

	// Token: 0x04000087 RID: 135
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04000088 RID: 136
	private static readonly IntPtr NativeMethodInfoPtr_PlayAnimation_Private_Void_0;

	// Token: 0x04000089 RID: 137
	private static readonly IntPtr NativeMethodInfoPtr_PlayAnimationFinished_Private_Void_0;

	// Token: 0x0400008A RID: 138
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000008 RID: 8
	public enum AnimateState
	{
		// Token: 0x0400008C RID: 140
		None,
		// Token: 0x0400008D RID: 141
		Playing,
		// Token: 0x0400008E RID: 142
		Pausing,
		// Token: 0x0400008F RID: 143
		Completed
	}

	// Token: 0x02000009 RID: 9
	public enum AnimateType
	{
		// Token: 0x04000091 RID: 145
		PlayOnce,
		// Token: 0x04000092 RID: 146
		PingPongOnce,
		// Token: 0x04000093 RID: 147
		Loop,
		// Token: 0x04000094 RID: 148
		PingPong
	}

	// Token: 0x0200000A RID: 10
	public enum AnimateDirection
	{
		// Token: 0x04000096 RID: 150
		Forward,
		// Token: 0x04000097 RID: 151
		Backward
	}
}
