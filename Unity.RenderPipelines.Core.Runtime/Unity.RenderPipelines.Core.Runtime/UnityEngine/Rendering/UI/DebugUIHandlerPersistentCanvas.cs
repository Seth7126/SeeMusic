using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.UI
{
	// Token: 0x020001BA RID: 442
	public class DebugUIHandlerPersistentCanvas : MonoBehaviour
	{
		// Token: 0x060014B5 RID: 5301 RVA: 0x00065090 File Offset: 0x00063290
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 940793, RefRangeEnd = 940794, XrefRangeStart = 940762, XrefRangeEnd = 940793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Toggle(DebugUI.Value widget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPersistentCanvas.NativeMethodInfoPtr_Toggle_Internal_Void_Value_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x000650EC File Offset: 0x000632EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940794, XrefRangeEnd = 940815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPersistentCanvas.NativeMethodInfoPtr_Clear_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x00065130 File Offset: 0x00063330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940815, XrefRangeEnd = 940824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerPersistentCanvas()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPersistentCanvas.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x0006517C File Offset: 0x0006337C
		// Note: this type is marked as 'beforefieldinit'.
		static DebugUIHandlerPersistentCanvas()
		{
			Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering.UI", "DebugUIHandlerPersistentCanvas");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas>.NativeClassPtr);
			DebugUIHandlerPersistentCanvas.NativeFieldInfoPtr_panel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas>.NativeClassPtr, "panel");
			DebugUIHandlerPersistentCanvas.NativeFieldInfoPtr_valuePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas>.NativeClassPtr, "valuePrefab");
			DebugUIHandlerPersistentCanvas.NativeFieldInfoPtr_m_Items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas>.NativeClassPtr, "m_Items");
			DebugUIHandlerPersistentCanvas.NativeMethodInfoPtr_Toggle_Internal_Void_Value_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas>.NativeClassPtr, 100665538);
			DebugUIHandlerPersistentCanvas.NativeMethodInfoPtr_Clear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas>.NativeClassPtr, 100665539);
			DebugUIHandlerPersistentCanvas.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas>.NativeClassPtr, 100665540);
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x000022B8 File Offset: 0x000004B8
		public DebugUIHandlerPersistentCanvas(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x00065224 File Offset: 0x00063424
		// (set) Token: 0x060014BB RID: 5307 RVA: 0x00065258 File Offset: 0x00063458
		public unsafe RectTransform panel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPersistentCanvas.NativeFieldInfoPtr_panel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPersistentCanvas.NativeFieldInfoPtr_panel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x00065280 File Offset: 0x00063480
		// (set) Token: 0x060014BD RID: 5309 RVA: 0x000652B4 File Offset: 0x000634B4
		public unsafe RectTransform valuePrefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPersistentCanvas.NativeFieldInfoPtr_valuePrefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPersistentCanvas.NativeFieldInfoPtr_valuePrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x000652DC File Offset: 0x000634DC
		// (set) Token: 0x060014BF RID: 5311 RVA: 0x00065310 File Offset: 0x00063510
		public unsafe List<DebugUIHandlerValue> m_Items
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPersistentCanvas.NativeFieldInfoPtr_m_Items);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DebugUIHandlerValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPersistentCanvas.NativeFieldInfoPtr_m_Items), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EF2 RID: 3826
		private static readonly IntPtr NativeFieldInfoPtr_panel;

		// Token: 0x04000EF3 RID: 3827
		private static readonly IntPtr NativeFieldInfoPtr_valuePrefab;

		// Token: 0x04000EF4 RID: 3828
		private static readonly IntPtr NativeFieldInfoPtr_m_Items;

		// Token: 0x04000EF5 RID: 3829
		private static readonly IntPtr NativeMethodInfoPtr_Toggle_Internal_Void_Value_0;

		// Token: 0x04000EF6 RID: 3830
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_0;

		// Token: 0x04000EF7 RID: 3831
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020001BB RID: 443
		[ObfuscatedName("UnityEngine.Rendering.UI.DebugUIHandlerPersistentCanvas/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedVawiUnique : Object
		{
			// Token: 0x060014C0 RID: 5312 RVA: 0x00065338 File Offset: 0x00063538
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedVawiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014C1 RID: 5313 RVA: 0x00065384 File Offset: 0x00063584
			[CallerCount(0)]
			public unsafe bool _Toggle_b__0(DebugUIHandlerValue x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique.NativeMethodInfoPtr__Toggle_b__0_Internal_Boolean_DebugUIHandlerValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060014C2 RID: 5314 RVA: 0x000653EC File Offset: 0x000635EC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedVawiUnique()
			{
				Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique>.NativeClassPtr);
				DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique.NativeFieldInfoPtr_widget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique>.NativeClassPtr, "widget");
				DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique>.NativeClassPtr, 100665541);
				DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique.NativeMethodInfoPtr__Toggle_b__0_Internal_Boolean_DebugUIHandlerValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique>.NativeClassPtr, 100665542);
			}

			// Token: 0x060014C3 RID: 5315 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedVawiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005B0 RID: 1456
			// (get) Token: 0x060014C4 RID: 5316 RVA: 0x00065454 File Offset: 0x00063654
			// (set) Token: 0x060014C5 RID: 5317 RVA: 0x00065488 File Offset: 0x00063688
			public unsafe DebugUI.Value widget
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique.NativeFieldInfoPtr_widget);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUI.Value>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPersistentCanvas.ObjectCompilerGeneratedNPrivateSealedVawiUnique.NativeFieldInfoPtr_widget), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000EF8 RID: 3832
			private static readonly IntPtr NativeFieldInfoPtr_widget;

			// Token: 0x04000EF9 RID: 3833
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000EFA RID: 3834
			private static readonly IntPtr NativeMethodInfoPtr__Toggle_b__0_Internal_Boolean_DebugUIHandlerValue_0;
		}
	}
}
