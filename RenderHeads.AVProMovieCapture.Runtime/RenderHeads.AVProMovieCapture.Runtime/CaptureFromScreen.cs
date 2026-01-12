using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000015 RID: 21
	public class CaptureFromScreen : CaptureBase
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0000A2D4 File Offset: 0x000084D4
		// (set) Token: 0x060001CF RID: 463 RVA: 0x0000A324 File Offset: 0x00008524
		public unsafe bool CaptureMouseCursor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen.NativeMethodInfoPtr_get_CaptureMouseCursor_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen.NativeMethodInfoPtr_set_CaptureMouseCursor_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000A378 File Offset: 0x00008578
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x0000A3D0 File Offset: 0x000085D0
		public unsafe MouseCursor MouseCursor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen.NativeMethodInfoPtr_get_MouseCursor_Public_get_MouseCursor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MouseCursor>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen.NativeMethodInfoPtr_set_MouseCursor_Public_set_Void_MouseCursor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000A42C File Offset: 0x0000862C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049540, XrefRangeEnd = 1049561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool PrepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromScreen.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000A488 File Offset: 0x00008688
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1049608, RefRangeEnd = 1049609, XrefRangeStart = 1049561, XrefRangeEnd = 1049608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyRenderTargetToTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen.NativeMethodInfoPtr_CopyRenderTargetToTexture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000A4CC File Offset: 0x000086CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1049619, RefRangeEnd = 1049621, XrefRangeStart = 1049609, XrefRangeEnd = 1049619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeRenderResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen.NativeMethodInfoPtr_FreeRenderResources_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000A510 File Offset: 0x00008710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049621, XrefRangeEnd = 1049639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UnprepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromScreen.NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000A560 File Offset: 0x00008760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049639, XrefRangeEnd = 1049644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator FinalRenderCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000A5B8 File Offset: 0x000087B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049644, XrefRangeEnd = 1049645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromScreen.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000A608 File Offset: 0x00008808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049645, XrefRangeEnd = 1049651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureFromScreen()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000A654 File Offset: 0x00008854
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureFromScreen()
		{
			Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureFromScreen");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr);
			CaptureFromScreen.NativeFieldInfoPtr__captureMouseCursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, "_captureMouseCursor");
			CaptureFromScreen.NativeFieldInfoPtr__mouseCursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, "_mouseCursor");
			CaptureFromScreen.NativeFieldInfoPtr__targetNativePointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, "_targetNativePointer");
			CaptureFromScreen.NativeFieldInfoPtr__resolveTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, "_resolveTexture");
			CaptureFromScreen.NativeFieldInfoPtr__commandBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, "_commandBuffer");
			CaptureFromScreen.NativeFieldInfoPtr__finalRenderCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, "_finalRenderCapture");
			CaptureFromScreen.NativeFieldInfoPtr__doFinalRenderCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, "_doFinalRenderCapture");
			CaptureFromScreen.NativeMethodInfoPtr_get_CaptureMouseCursor_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, 100663492);
			CaptureFromScreen.NativeMethodInfoPtr_set_CaptureMouseCursor_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, 100663493);
			CaptureFromScreen.NativeMethodInfoPtr_get_MouseCursor_Public_get_MouseCursor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, 100663494);
			CaptureFromScreen.NativeMethodInfoPtr_set_MouseCursor_Public_set_Void_MouseCursor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, 100663495);
			CaptureFromScreen.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, 100663496);
			CaptureFromScreen.NativeMethodInfoPtr_CopyRenderTargetToTexture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, 100663497);
			CaptureFromScreen.NativeMethodInfoPtr_FreeRenderResources_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, 100663498);
			CaptureFromScreen.NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, 100663499);
			CaptureFromScreen.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, 100663500);
			CaptureFromScreen.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, 100663501);
			CaptureFromScreen.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, 100663502);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00006B04 File Offset: 0x00004D04
		public CaptureFromScreen(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000A7EC File Offset: 0x000089EC
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000A814 File Offset: 0x00008A14
		public unsafe bool _captureMouseCursor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__captureMouseCursor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__captureMouseCursor)) = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000A838 File Offset: 0x00008A38
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000A86C File Offset: 0x00008A6C
		public unsafe MouseCursor _mouseCursor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__mouseCursor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MouseCursor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__mouseCursor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000A894 File Offset: 0x00008A94
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000A8BC File Offset: 0x00008ABC
		public unsafe IntPtr _targetNativePointer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__targetNativePointer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__targetNativePointer)) = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000A8E0 File Offset: 0x00008AE0
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000A914 File Offset: 0x00008B14
		public unsafe RenderTexture _resolveTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__resolveTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__resolveTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000A93C File Offset: 0x00008B3C
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000A970 File Offset: 0x00008B70
		public unsafe CommandBuffer _commandBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__commandBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__commandBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000A998 File Offset: 0x00008B98
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000A9CC File Offset: 0x00008BCC
		public unsafe IEnumerator _finalRenderCapture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__finalRenderCapture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__finalRenderCapture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000A9F4 File Offset: 0x00008BF4
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000AA1C File Offset: 0x00008C1C
		public unsafe bool _doFinalRenderCapture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__doFinalRenderCapture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen.NativeFieldInfoPtr__doFinalRenderCapture)) = value;
			}
		}

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeFieldInfoPtr__captureMouseCursor;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeFieldInfoPtr__mouseCursor;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeFieldInfoPtr__targetNativePointer;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeFieldInfoPtr__resolveTexture;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeFieldInfoPtr__commandBuffer;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeFieldInfoPtr__finalRenderCapture;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeFieldInfoPtr__doFinalRenderCapture;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_get_CaptureMouseCursor_Public_get_Boolean_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_set_CaptureMouseCursor_Public_set_Void_Boolean_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_get_MouseCursor_Public_get_MouseCursor_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_set_MouseCursor_Public_set_Void_MouseCursor_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_CopyRenderTargetToTexture_Private_Void_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr_FreeRenderResources_Private_Void_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_Void_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000016 RID: 22
		[ObfuscatedName("RenderHeads.Media.AVProMovieCapture.CaptureFromScreen/<FinalRenderCapture>d__17")]
		public sealed class _FinalRenderCapture_d__17 : global::Il2CppSystem.Object
		{
			// Token: 0x060001E9 RID: 489 RVA: 0x0000AA40 File Offset: 0x00008C40
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _FinalRenderCapture_d__17(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001EA RID: 490 RVA: 0x0000AAA0 File Offset: 0x00008CA0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001EB RID: 491 RVA: 0x0000AAE4 File Offset: 0x00008CE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049521, XrefRangeEnd = 1049534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x060001EC RID: 492 RVA: 0x0000AB34 File Offset: 0x00008D34
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060001ED RID: 493 RVA: 0x0000AB8C File Offset: 0x00008D8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049534, XrefRangeEnd = 1049540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x060001EE RID: 494 RVA: 0x0000ABD0 File Offset: 0x00008DD0
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060001EF RID: 495 RVA: 0x0000AC28 File Offset: 0x00008E28
			// Note: this type is marked as 'beforefieldinit'.
			static _FinalRenderCapture_d__17()
			{
				Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CaptureFromScreen>.NativeClassPtr, "<FinalRenderCapture>d__17");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr);
				CaptureFromScreen._FinalRenderCapture_d__17.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr, "<>1__state");
				CaptureFromScreen._FinalRenderCapture_d__17.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr, "<>2__current");
				CaptureFromScreen._FinalRenderCapture_d__17.NativeFieldInfoPtr_field_Public_CaptureFromScreen_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr, "<>4__this");
				CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr, 100663503);
				CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr, 100663504);
				CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr, 100663505);
				CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr, 100663506);
				CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr, 100663507);
				CaptureFromScreen._FinalRenderCapture_d__17.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromScreen._FinalRenderCapture_d__17>.NativeClassPtr, 100663508);
			}

			// Token: 0x060001F0 RID: 496 RVA: 0x0000714F File Offset: 0x0000534F
			public _FinalRenderCapture_d__17(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000AD08 File Offset: 0x00008F08
			// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000AD30 File Offset: 0x00008F30
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen._FinalRenderCapture_d__17.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen._FinalRenderCapture_d__17.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000AD54 File Offset: 0x00008F54
			// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000AD88 File Offset: 0x00008F88
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen._FinalRenderCapture_d__17.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen._FinalRenderCapture_d__17.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000ADB0 File Offset: 0x00008FB0
			// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000ADE4 File Offset: 0x00008FE4
			public unsafe CaptureFromScreen field_Public_CaptureFromScreen_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen._FinalRenderCapture_d__17.NativeFieldInfoPtr_field_Public_CaptureFromScreen_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureFromScreen>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromScreen._FinalRenderCapture_d__17.NativeFieldInfoPtr_field_Public_CaptureFromScreen_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400015A RID: 346
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400015B RID: 347
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400015C RID: 348
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CaptureFromScreen_0;

			// Token: 0x0400015D RID: 349
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400015E RID: 350
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400015F RID: 351
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000160 RID: 352
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000161 RID: 353
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000162 RID: 354
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
