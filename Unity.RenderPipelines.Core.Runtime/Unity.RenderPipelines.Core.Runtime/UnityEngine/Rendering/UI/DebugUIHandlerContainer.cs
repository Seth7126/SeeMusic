using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.UI
{
	// Token: 0x020001AC RID: 428
	public class DebugUIHandlerContainer : MonoBehaviour
	{
		// Token: 0x060013CF RID: 5071 RVA: 0x00061068 File Offset: 0x0005F268
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 940252, RefRangeEnd = 940263, XrefRangeStart = 940246, XrefRangeEnd = 940252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerWidget GetFirstItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerContainer.NativeMethodInfoPtr_GetFirstItem_Internal_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr3) : null;
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x000610C0 File Offset: 0x0005F2C0
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 940269, RefRangeEnd = 940278, XrefRangeStart = 940263, XrefRangeEnd = 940269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerWidget GetLastItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerContainer.NativeMethodInfoPtr_GetLastItem_Internal_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr3) : null;
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00061118 File Offset: 0x0005F318
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 940294, RefRangeEnd = 940303, XrefRangeStart = 940278, XrefRangeEnd = 940294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDirectChild(DebugUIHandlerWidget widget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerContainer.NativeMethodInfoPtr_IsDirectChild_Internal_Boolean_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x00061180 File Offset: 0x0005F380
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 940342, RefRangeEnd = 940345, XrefRangeStart = 940303, XrefRangeEnd = 940342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<DebugUIHandlerWidget> GetActiveChildren()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerContainer.NativeMethodInfoPtr_GetActiveChildren_Private_List_1_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<DebugUIHandlerWidget>>(intPtr3) : null;
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x000611D8 File Offset: 0x0005F3D8
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerContainer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerContainer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerContainer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x00061224 File Offset: 0x0005F424
		// Note: this type is marked as 'beforefieldinit'.
		static DebugUIHandlerContainer()
		{
			Il2CppClassPointerStore<DebugUIHandlerContainer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering.UI", "DebugUIHandlerContainer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerContainer>.NativeClassPtr);
			DebugUIHandlerContainer.NativeFieldInfoPtr_contentHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerContainer>.NativeClassPtr, "contentHolder");
			DebugUIHandlerContainer.NativeMethodInfoPtr_GetFirstItem_Internal_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerContainer>.NativeClassPtr, 100665449);
			DebugUIHandlerContainer.NativeMethodInfoPtr_GetLastItem_Internal_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerContainer>.NativeClassPtr, 100665450);
			DebugUIHandlerContainer.NativeMethodInfoPtr_IsDirectChild_Internal_Boolean_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerContainer>.NativeClassPtr, 100665451);
			DebugUIHandlerContainer.NativeMethodInfoPtr_GetActiveChildren_Private_List_1_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerContainer>.NativeClassPtr, 100665452);
			DebugUIHandlerContainer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerContainer>.NativeClassPtr, 100665453);
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x000022B8 File Offset: 0x000004B8
		public DebugUIHandlerContainer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x000612CC File Offset: 0x0005F4CC
		// (set) Token: 0x060013D7 RID: 5079 RVA: 0x00061300 File Offset: 0x0005F500
		public unsafe RectTransform contentHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerContainer.NativeFieldInfoPtr_contentHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerContainer.NativeFieldInfoPtr_contentHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E61 RID: 3681
		private static readonly IntPtr NativeFieldInfoPtr_contentHolder;

		// Token: 0x04000E62 RID: 3682
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstItem_Internal_DebugUIHandlerWidget_0;

		// Token: 0x04000E63 RID: 3683
		private static readonly IntPtr NativeMethodInfoPtr_GetLastItem_Internal_DebugUIHandlerWidget_0;

		// Token: 0x04000E64 RID: 3684
		private static readonly IntPtr NativeMethodInfoPtr_IsDirectChild_Internal_Boolean_DebugUIHandlerWidget_0;

		// Token: 0x04000E65 RID: 3685
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveChildren_Private_List_1_DebugUIHandlerWidget_0;

		// Token: 0x04000E66 RID: 3686
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020001AD RID: 429
		[ObfuscatedName("UnityEngine.Rendering.UI.DebugUIHandlerContainer/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedDewiUnique : Object
		{
			// Token: 0x060013D8 RID: 5080 RVA: 0x00061328 File Offset: 0x0005F528
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedDewiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013D9 RID: 5081 RVA: 0x00061374 File Offset: 0x0005F574
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940242, XrefRangeEnd = 940246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _IsDirectChild_b__0(DebugUIHandlerWidget x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique.NativeMethodInfoPtr__IsDirectChild_b__0_Internal_Boolean_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060013DA RID: 5082 RVA: 0x000613DC File Offset: 0x0005F5DC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedDewiUnique()
			{
				Il2CppClassPointerStore<DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUIHandlerContainer>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique>.NativeClassPtr);
				DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique.NativeFieldInfoPtr_widget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique>.NativeClassPtr, "widget");
				DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique>.NativeClassPtr, 100665454);
				DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique.NativeMethodInfoPtr__IsDirectChild_b__0_Internal_Boolean_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique>.NativeClassPtr, 100665455);
			}

			// Token: 0x060013DB RID: 5083 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedDewiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000573 RID: 1395
			// (get) Token: 0x060013DC RID: 5084 RVA: 0x00061444 File Offset: 0x0005F644
			// (set) Token: 0x060013DD RID: 5085 RVA: 0x00061478 File Offset: 0x0005F678
			public unsafe DebugUIHandlerWidget widget
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique.NativeFieldInfoPtr_widget);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerContainer.ObjectCompilerGeneratedNPrivateSealedDewiUnique.NativeFieldInfoPtr_widget), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E67 RID: 3687
			private static readonly IntPtr NativeFieldInfoPtr_widget;

			// Token: 0x04000E68 RID: 3688
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000E69 RID: 3689
			private static readonly IntPtr NativeMethodInfoPtr__IsDirectChild_b__0_Internal_Boolean_DebugUIHandlerWidget_0;
		}
	}
}
