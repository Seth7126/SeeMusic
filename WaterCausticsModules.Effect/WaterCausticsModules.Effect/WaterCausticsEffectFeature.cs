using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MH.WaterCausticsModules
{
	// Token: 0x0200000A RID: 10
	public class WaterCausticsEffectFeature : ScriptableRendererFeature
	{
		// Token: 0x06000207 RID: 519 RVA: 0x0000A2C8 File Offset: 0x000084C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163510, XrefRangeEnd = 1163519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_onCamRender(Action<Camera> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffectFeature.NativeMethodInfoPtr_add_onCamRender_Public_Static_add_Void_Action_1_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000A314 File Offset: 0x00008514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163519, XrefRangeEnd = 1163528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_onCamRender(Action<Camera> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffectFeature.NativeMethodInfoPtr_remove_onCamRender_Public_Static_rem_Void_Action_1_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000A360 File Offset: 0x00008560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163528, XrefRangeEnd = 1163537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_onEnqueue(Action<ScriptableRenderer, Camera> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffectFeature.NativeMethodInfoPtr_add_onEnqueue_Public_Static_add_Void_Action_2_ScriptableRenderer_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000A3AC File Offset: 0x000085AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1163546, RefRangeEnd = 1163550, XrefRangeStart = 1163537, XrefRangeEnd = 1163546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_onEnqueue(Action<ScriptableRenderer, Camera> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffectFeature.NativeMethodInfoPtr_remove_onEnqueue_Public_Static_rem_Void_Action_2_ScriptableRenderer_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000A3F8 File Offset: 0x000085F8
		public unsafe static bool effective
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163550, XrefRangeEnd = 1163558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffectFeature.NativeMethodInfoPtr_get_effective_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000A43C File Offset: 0x0000863C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163558, XrefRangeEnd = 1163561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnAddedByScript()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffectFeature.NativeMethodInfoPtr_OnAddedByScript_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000A470 File Offset: 0x00008670
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Create()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaterCausticsEffectFeature.NativeMethodInfoPtr_Create_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000A4C0 File Offset: 0x000086C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163561, XrefRangeEnd = 1163569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData rendData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(rendData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaterCausticsEffectFeature.NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000A540 File Offset: 0x00008740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1163569, XrefRangeEnd = 1163570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WaterCausticsEffectFeature()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaterCausticsEffectFeature.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000A58C File Offset: 0x0000878C
		// Note: this type is marked as 'beforefieldinit'.
		static WaterCausticsEffectFeature()
		{
			Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("WaterCausticsModules.Effect.dll", "MH.WaterCausticsModules", "WaterCausticsEffectFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr);
			WaterCausticsEffectFeature.NativeFieldInfoPtr_s_ins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, "s_ins");
			WaterCausticsEffectFeature.NativeFieldInfoPtr_onCamRender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, "onCamRender");
			WaterCausticsEffectFeature.NativeFieldInfoPtr_onEnqueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, "onEnqueue");
			WaterCausticsEffectFeature.NativeFieldInfoPtr_s_lastFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, "s_lastFrame");
			WaterCausticsEffectFeature.NativeMethodInfoPtr_add_onCamRender_Public_Static_add_Void_Action_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, 100663485);
			WaterCausticsEffectFeature.NativeMethodInfoPtr_remove_onCamRender_Public_Static_rem_Void_Action_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, 100663486);
			WaterCausticsEffectFeature.NativeMethodInfoPtr_add_onEnqueue_Public_Static_add_Void_Action_2_ScriptableRenderer_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, 100663487);
			WaterCausticsEffectFeature.NativeMethodInfoPtr_remove_onEnqueue_Public_Static_rem_Void_Action_2_ScriptableRenderer_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, 100663488);
			WaterCausticsEffectFeature.NativeMethodInfoPtr_get_effective_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, 100663489);
			WaterCausticsEffectFeature.NativeMethodInfoPtr_OnAddedByScript_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, 100663490);
			WaterCausticsEffectFeature.NativeMethodInfoPtr_Create_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, 100663491);
			WaterCausticsEffectFeature.NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, 100663492);
			WaterCausticsEffectFeature.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaterCausticsEffectFeature>.NativeClassPtr, 100663493);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000A6C0 File Offset: 0x000088C0
		public WaterCausticsEffectFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0000A6CC File Offset: 0x000088CC
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0000A6F7 File Offset: 0x000088F7
		public unsafe static WaterCausticsEffectFeature s_ins
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffectFeature.NativeFieldInfoPtr_s_ins, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaterCausticsEffectFeature>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffectFeature.NativeFieldInfoPtr_s_ins, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000A70C File Offset: 0x0000890C
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000A737 File Offset: 0x00008937
		public unsafe static Action<Camera> onCamRender
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffectFeature.NativeFieldInfoPtr_onCamRender, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Camera>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffectFeature.NativeFieldInfoPtr_onCamRender, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000A74C File Offset: 0x0000894C
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000A777 File Offset: 0x00008977
		public unsafe static Action<ScriptableRenderer, Camera> onEnqueue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffectFeature.NativeFieldInfoPtr_onEnqueue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ScriptableRenderer, Camera>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffectFeature.NativeFieldInfoPtr_onEnqueue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000A78C File Offset: 0x0000898C
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000A7AA File Offset: 0x000089AA
		public unsafe static int s_lastFrame
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaterCausticsEffectFeature.NativeFieldInfoPtr_s_lastFrame, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaterCausticsEffectFeature.NativeFieldInfoPtr_s_lastFrame, (void*)(&value));
			}
		}

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeFieldInfoPtr_s_ins;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeFieldInfoPtr_onCamRender;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeFieldInfoPtr_onEnqueue;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeFieldInfoPtr_s_lastFrame;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_add_onCamRender_Public_Static_add_Void_Action_1_Camera_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_remove_onCamRender_Public_Static_rem_Void_Action_1_Camera_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_add_onEnqueue_Public_Static_add_Void_Action_2_ScriptableRenderer_Camera_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_remove_onEnqueue_Public_Static_rem_Void_Action_2_ScriptableRenderer_Camera_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_get_effective_Internal_Static_get_Boolean_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_OnAddedByScript_Internal_Static_Void_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Virtual_Void_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_AddRenderPasses_Public_Virtual_Void_ScriptableRenderer_byref_RenderingData_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
