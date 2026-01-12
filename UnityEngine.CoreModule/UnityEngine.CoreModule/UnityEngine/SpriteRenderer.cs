using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.Events;

namespace UnityEngine
{
	// Token: 0x0200065F RID: 1631
	public sealed class SpriteRenderer : Renderer
	{
		// Token: 0x0600221B RID: 8731 RVA: 0x0006DC30 File Offset: 0x0006BE30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 835989, XrefRangeEnd = 835996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeSpriteChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteRenderer.NativeMethodInfoPtr_InvokeSpriteChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x0006DC74 File Offset: 0x0006BE74
		// (set) Token: 0x0600221D RID: 8733 RVA: 0x0006DCCC File Offset: 0x0006BECC
		public unsafe Sprite sprite
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 835998, RefRangeEnd = 836000, XrefRangeStart = 835996, XrefRangeEnd = 835998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteRenderer.NativeMethodInfoPtr_get_sprite_Public_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
			[CallerCount(81)]
			[CachedScanResults(RefRangeStart = 836002, RefRangeEnd = 836083, XrefRangeStart = 836000, XrefRangeEnd = 836002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteRenderer.NativeMethodInfoPtr_set_sprite_Public_set_Void_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x0600222C RID: 8748 RVA: 0x0006E1E3 File Offset: 0x0006C3E3
		// (set) Token: 0x0600221E RID: 8734 RVA: 0x0006DD28 File Offset: 0x0006BF28
		public unsafe SpriteDrawMode drawMode
		{
			get
			{
				return SpriteRenderer.get_drawModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(59)]
			[CachedScanResults(RefRangeStart = 836085, RefRangeEnd = 836144, XrefRangeStart = 836083, XrefRangeEnd = 836085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteRenderer.NativeMethodInfoPtr_set_drawMode_Public_set_Void_SpriteDrawMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x0600221F RID: 8735 RVA: 0x0006DD7C File Offset: 0x0006BF7C
		// (set) Token: 0x06002220 RID: 8736 RVA: 0x0006DDCC File Offset: 0x0006BFCC
		public unsafe Vector2 size
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 836146, RefRangeEnd = 836148, XrefRangeStart = 836144, XrefRangeEnd = 836146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteRenderer.NativeMethodInfoPtr_get_size_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(40)]
			[CachedScanResults(RefRangeStart = 836150, RefRangeEnd = 836190, XrefRangeStart = 836148, XrefRangeEnd = 836150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteRenderer.NativeMethodInfoPtr_set_size_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06002231 RID: 8753 RVA: 0x0006E248 File Offset: 0x0006C448
		// (set) Token: 0x06002221 RID: 8737 RVA: 0x0006DE20 File Offset: 0x0006C020
		public unsafe Color color
		{
			get
			{
				Color color;
				this.get_color_Injected(out color);
				return color;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 836192, RefRangeEnd = 836212, XrefRangeStart = 836190, XrefRangeEnd = 836192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteRenderer.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x0006DE74 File Offset: 0x0006C074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836212, XrefRangeEnd = 836214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_size_Injected(out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteRenderer.NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x0006DECC File Offset: 0x0006C0CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836214, XrefRangeEnd = 836216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_size_Injected(ref Vector2 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteRenderer.NativeMethodInfoPtr_set_size_Injected_Private_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x0006DF24 File Offset: 0x0006C124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836216, XrefRangeEnd = 836218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_color_Injected(ref Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SpriteRenderer.NativeMethodInfoPtr_set_color_Injected_Private_Void_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x0006DF7C File Offset: 0x0006C17C
		// Note: this type is marked as 'beforefieldinit'.
		static SpriteRenderer()
		{
			Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "SpriteRenderer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr);
			SpriteRenderer.NativeFieldInfoPtr_m_SpriteChangeEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr, "m_SpriteChangeEvent");
			SpriteRenderer.NativeMethodInfoPtr_InvokeSpriteChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr, 100665878);
			SpriteRenderer.NativeMethodInfoPtr_get_sprite_Public_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr, 100665879);
			SpriteRenderer.NativeMethodInfoPtr_set_sprite_Public_set_Void_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr, 100665880);
			SpriteRenderer.NativeMethodInfoPtr_set_drawMode_Public_set_Void_SpriteDrawMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr, 100665881);
			SpriteRenderer.NativeMethodInfoPtr_get_size_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr, 100665882);
			SpriteRenderer.NativeMethodInfoPtr_set_size_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr, 100665883);
			SpriteRenderer.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr, 100665884);
			SpriteRenderer.NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr, 100665885);
			SpriteRenderer.NativeMethodInfoPtr_set_size_Injected_Private_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr, 100665886);
			SpriteRenderer.NativeMethodInfoPtr_set_color_Injected_Private_Void_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SpriteRenderer>.NativeClassPtr, 100665887);
			SpriteRenderer.get_shouldSupportTilingDelegateField = IL2CPP.ResolveICall<SpriteRenderer.get_shouldSupportTilingDelegate>("UnityEngine.SpriteRenderer::get_shouldSupportTiling");
			SpriteRenderer.get_drawModeDelegateField = IL2CPP.ResolveICall<SpriteRenderer.get_drawModeDelegate>("UnityEngine.SpriteRenderer::get_drawMode");
			SpriteRenderer.get_adaptiveModeThresholdDelegateField = IL2CPP.ResolveICall<SpriteRenderer.get_adaptiveModeThresholdDelegate>("UnityEngine.SpriteRenderer::get_adaptiveModeThreshold");
			SpriteRenderer.set_adaptiveModeThresholdDelegateField = IL2CPP.ResolveICall<SpriteRenderer.set_adaptiveModeThresholdDelegate>("UnityEngine.SpriteRenderer::set_adaptiveModeThreshold");
			SpriteRenderer.get_tileModeDelegateField = IL2CPP.ResolveICall<SpriteRenderer.get_tileModeDelegate>("UnityEngine.SpriteRenderer::get_tileMode");
			SpriteRenderer.set_tileModeDelegateField = IL2CPP.ResolveICall<SpriteRenderer.set_tileModeDelegate>("UnityEngine.SpriteRenderer::set_tileMode");
			SpriteRenderer.get_maskInteractionDelegateField = IL2CPP.ResolveICall<SpriteRenderer.get_maskInteractionDelegate>("UnityEngine.SpriteRenderer::get_maskInteraction");
			SpriteRenderer.set_maskInteractionDelegateField = IL2CPP.ResolveICall<SpriteRenderer.set_maskInteractionDelegate>("UnityEngine.SpriteRenderer::set_maskInteraction");
			SpriteRenderer.get_flipXDelegateField = IL2CPP.ResolveICall<SpriteRenderer.get_flipXDelegate>("UnityEngine.SpriteRenderer::get_flipX");
			SpriteRenderer.set_flipXDelegateField = IL2CPP.ResolveICall<SpriteRenderer.set_flipXDelegate>("UnityEngine.SpriteRenderer::set_flipX");
			SpriteRenderer.get_flipYDelegateField = IL2CPP.ResolveICall<SpriteRenderer.get_flipYDelegate>("UnityEngine.SpriteRenderer::get_flipY");
			SpriteRenderer.set_flipYDelegateField = IL2CPP.ResolveICall<SpriteRenderer.set_flipYDelegate>("UnityEngine.SpriteRenderer::set_flipY");
			SpriteRenderer.get_spriteSortPointDelegateField = IL2CPP.ResolveICall<SpriteRenderer.get_spriteSortPointDelegate>("UnityEngine.SpriteRenderer::get_spriteSortPoint");
			SpriteRenderer.set_spriteSortPointDelegateField = IL2CPP.ResolveICall<SpriteRenderer.set_spriteSortPointDelegate>("UnityEngine.SpriteRenderer::set_spriteSortPoint");
			SpriteRenderer.get_color_InjectedDelegateField = IL2CPP.ResolveICall<SpriteRenderer.get_color_InjectedDelegate>("UnityEngine.SpriteRenderer::get_color_Injected");
			SpriteRenderer.Internal_GetSpriteBounds_InjectedDelegateField = IL2CPP.ResolveICall<SpriteRenderer.Internal_GetSpriteBounds_InjectedDelegate>("UnityEngine.SpriteRenderer::Internal_GetSpriteBounds_Injected");
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x0003174B File Offset: 0x0002F94B
		public SpriteRenderer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06002227 RID: 8743 RVA: 0x0006E178 File Offset: 0x0006C378
		// (set) Token: 0x06002228 RID: 8744 RVA: 0x0006E1AC File Offset: 0x0006C3AC
		public unsafe UnityEngine.Events.UnityEvent<SpriteRenderer> m_SpriteChangeEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteRenderer.NativeFieldInfoPtr_m_SpriteChangeEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.Events.UnityEvent<SpriteRenderer>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteRenderer.NativeFieldInfoPtr_m_SpriteChangeEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RegisterSpriteChangeCallback(UnityEngine.Events.UnityAction<SpriteRenderer> callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x0000386C File Offset: 0x00001A6C
		public void UnregisterSpriteChangeCallback(UnityEngine.Events.UnityAction<SpriteRenderer> callback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x0600222B RID: 8747 RVA: 0x0006E1D1 File Offset: 0x0006C3D1
		public bool shouldSupportTiling
		{
			get
			{
				return SpriteRenderer.get_shouldSupportTilingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x0600222D RID: 8749 RVA: 0x0006E1F5 File Offset: 0x0006C3F5
		// (set) Token: 0x0600222E RID: 8750 RVA: 0x0006E207 File Offset: 0x0006C407
		public float adaptiveModeThreshold
		{
			get
			{
				return SpriteRenderer.get_adaptiveModeThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpriteRenderer.set_adaptiveModeThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600222F RID: 8751 RVA: 0x0006E21D File Offset: 0x0006C41D
		// (set) Token: 0x06002230 RID: 8752 RVA: 0x0006E22F File Offset: 0x0006C42F
		public SpriteTileMode tileMode
		{
			get
			{
				return SpriteRenderer.get_tileModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpriteRenderer.set_tileModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06002232 RID: 8754 RVA: 0x0006E25E File Offset: 0x0006C45E
		// (set) Token: 0x06002233 RID: 8755 RVA: 0x0006E270 File Offset: 0x0006C470
		public SpriteMaskInteraction maskInteraction
		{
			get
			{
				return SpriteRenderer.get_maskInteractionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpriteRenderer.set_maskInteractionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06002234 RID: 8756 RVA: 0x0006E286 File Offset: 0x0006C486
		// (set) Token: 0x06002235 RID: 8757 RVA: 0x0006E298 File Offset: 0x0006C498
		public bool flipX
		{
			get
			{
				return SpriteRenderer.get_flipXDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpriteRenderer.set_flipXDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06002236 RID: 8758 RVA: 0x0006E2AE File Offset: 0x0006C4AE
		// (set) Token: 0x06002237 RID: 8759 RVA: 0x0006E2C0 File Offset: 0x0006C4C0
		public bool flipY
		{
			get
			{
				return SpriteRenderer.get_flipYDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpriteRenderer.set_flipYDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06002238 RID: 8760 RVA: 0x0006E2D6 File Offset: 0x0006C4D6
		// (set) Token: 0x06002239 RID: 8761 RVA: 0x0006E2E8 File Offset: 0x0006C4E8
		public SpriteSortPoint spriteSortPoint
		{
			get
			{
				return SpriteRenderer.get_spriteSortPointDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SpriteRenderer.set_spriteSortPointDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x0006E300 File Offset: 0x0006C500
		public Bounds Internal_GetSpriteBounds(SpriteDrawMode mode)
		{
			Bounds bounds;
			this.Internal_GetSpriteBounds_Injected(mode, out bounds);
			return bounds;
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x0006E318 File Offset: 0x0006C518
		public Bounds GetSpriteBounds()
		{
			return this.Internal_GetSpriteBounds(this.drawMode);
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x0006E336 File Offset: 0x0006C536
		public void get_color_Injected(out Color ret)
		{
			SpriteRenderer.get_color_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x0006E34C File Offset: 0x0006C54C
		public void Internal_GetSpriteBounds_Injected(SpriteDrawMode mode, out Bounds ret)
		{
			SpriteRenderer.Internal_GetSpriteBounds_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), mode, out ret);
		}

		// Token: 0x04001538 RID: 5432
		private static readonly IntPtr NativeFieldInfoPtr_m_SpriteChangeEvent;

		// Token: 0x04001539 RID: 5433
		private static readonly IntPtr NativeMethodInfoPtr_InvokeSpriteChanged_Private_Void_0;

		// Token: 0x0400153A RID: 5434
		private static readonly IntPtr NativeMethodInfoPtr_get_sprite_Public_get_Sprite_0;

		// Token: 0x0400153B RID: 5435
		private static readonly IntPtr NativeMethodInfoPtr_set_sprite_Public_set_Void_Sprite_0;

		// Token: 0x0400153C RID: 5436
		private static readonly IntPtr NativeMethodInfoPtr_set_drawMode_Public_set_Void_SpriteDrawMode_0;

		// Token: 0x0400153D RID: 5437
		private static readonly IntPtr NativeMethodInfoPtr_get_size_Public_get_Vector2_0;

		// Token: 0x0400153E RID: 5438
		private static readonly IntPtr NativeMethodInfoPtr_set_size_Public_set_Void_Vector2_0;

		// Token: 0x0400153F RID: 5439
		private static readonly IntPtr NativeMethodInfoPtr_set_color_Public_set_Void_Color_0;

		// Token: 0x04001540 RID: 5440
		private static readonly IntPtr NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector2_0;

		// Token: 0x04001541 RID: 5441
		private static readonly IntPtr NativeMethodInfoPtr_set_size_Injected_Private_Void_byref_Vector2_0;

		// Token: 0x04001542 RID: 5442
		private static readonly IntPtr NativeMethodInfoPtr_set_color_Injected_Private_Void_byref_Color_0;

		// Token: 0x04001543 RID: 5443
		private static readonly SpriteRenderer.get_shouldSupportTilingDelegate get_shouldSupportTilingDelegateField;

		// Token: 0x04001544 RID: 5444
		private static readonly SpriteRenderer.get_drawModeDelegate get_drawModeDelegateField;

		// Token: 0x04001545 RID: 5445
		private static readonly SpriteRenderer.get_adaptiveModeThresholdDelegate get_adaptiveModeThresholdDelegateField;

		// Token: 0x04001546 RID: 5446
		private static readonly SpriteRenderer.set_adaptiveModeThresholdDelegate set_adaptiveModeThresholdDelegateField;

		// Token: 0x04001547 RID: 5447
		private static readonly SpriteRenderer.get_tileModeDelegate get_tileModeDelegateField;

		// Token: 0x04001548 RID: 5448
		private static readonly SpriteRenderer.set_tileModeDelegate set_tileModeDelegateField;

		// Token: 0x04001549 RID: 5449
		private static readonly SpriteRenderer.get_maskInteractionDelegate get_maskInteractionDelegateField;

		// Token: 0x0400154A RID: 5450
		private static readonly SpriteRenderer.set_maskInteractionDelegate set_maskInteractionDelegateField;

		// Token: 0x0400154B RID: 5451
		private static readonly SpriteRenderer.get_flipXDelegate get_flipXDelegateField;

		// Token: 0x0400154C RID: 5452
		private static readonly SpriteRenderer.set_flipXDelegate set_flipXDelegateField;

		// Token: 0x0400154D RID: 5453
		private static readonly SpriteRenderer.get_flipYDelegate get_flipYDelegateField;

		// Token: 0x0400154E RID: 5454
		private static readonly SpriteRenderer.set_flipYDelegate set_flipYDelegateField;

		// Token: 0x0400154F RID: 5455
		private static readonly SpriteRenderer.get_spriteSortPointDelegate get_spriteSortPointDelegateField;

		// Token: 0x04001550 RID: 5456
		private static readonly SpriteRenderer.set_spriteSortPointDelegate set_spriteSortPointDelegateField;

		// Token: 0x04001551 RID: 5457
		private static readonly SpriteRenderer.get_color_InjectedDelegate get_color_InjectedDelegateField;

		// Token: 0x04001552 RID: 5458
		private static readonly SpriteRenderer.Internal_GetSpriteBounds_InjectedDelegate Internal_GetSpriteBounds_InjectedDelegateField;

		// Token: 0x02000660 RID: 1632
		// (Invoke) Token: 0x0600223F RID: 8767
		private delegate bool get_shouldSupportTilingDelegate(IntPtr @this);

		// Token: 0x02000661 RID: 1633
		// (Invoke) Token: 0x06002241 RID: 8769
		private delegate SpriteDrawMode get_drawModeDelegate(IntPtr @this);

		// Token: 0x02000662 RID: 1634
		// (Invoke) Token: 0x06002243 RID: 8771
		private delegate float get_adaptiveModeThresholdDelegate(IntPtr @this);

		// Token: 0x02000663 RID: 1635
		// (Invoke) Token: 0x06002245 RID: 8773
		private delegate void set_adaptiveModeThresholdDelegate(IntPtr @this, float value);

		// Token: 0x02000664 RID: 1636
		// (Invoke) Token: 0x06002247 RID: 8775
		private delegate SpriteTileMode get_tileModeDelegate(IntPtr @this);

		// Token: 0x02000665 RID: 1637
		// (Invoke) Token: 0x06002249 RID: 8777
		private delegate void set_tileModeDelegate(IntPtr @this, SpriteTileMode value);

		// Token: 0x02000666 RID: 1638
		// (Invoke) Token: 0x0600224B RID: 8779
		private delegate SpriteMaskInteraction get_maskInteractionDelegate(IntPtr @this);

		// Token: 0x02000667 RID: 1639
		// (Invoke) Token: 0x0600224D RID: 8781
		private delegate void set_maskInteractionDelegate(IntPtr @this, SpriteMaskInteraction value);

		// Token: 0x02000668 RID: 1640
		// (Invoke) Token: 0x0600224F RID: 8783
		private delegate bool get_flipXDelegate(IntPtr @this);

		// Token: 0x02000669 RID: 1641
		// (Invoke) Token: 0x06002251 RID: 8785
		private delegate void set_flipXDelegate(IntPtr @this, bool value);

		// Token: 0x0200066A RID: 1642
		// (Invoke) Token: 0x06002253 RID: 8787
		private delegate bool get_flipYDelegate(IntPtr @this);

		// Token: 0x0200066B RID: 1643
		// (Invoke) Token: 0x06002255 RID: 8789
		private delegate void set_flipYDelegate(IntPtr @this, bool value);

		// Token: 0x0200066C RID: 1644
		// (Invoke) Token: 0x06002257 RID: 8791
		private delegate SpriteSortPoint get_spriteSortPointDelegate(IntPtr @this);

		// Token: 0x0200066D RID: 1645
		// (Invoke) Token: 0x06002259 RID: 8793
		private delegate void set_spriteSortPointDelegate(IntPtr @this, SpriteSortPoint value);

		// Token: 0x0200066E RID: 1646
		// (Invoke) Token: 0x0600225B RID: 8795
		private delegate void get_color_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200066F RID: 1647
		// (Invoke) Token: 0x0600225D RID: 8797
		private delegate void Internal_GetSpriteBounds_InjectedDelegate(IntPtr @this, SpriteDrawMode mode, [Out] IntPtr ret);
	}
}
