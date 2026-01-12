using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020000C7 RID: 199
	public static class UIEventRegistration : Object
	{
		// Token: 0x060009FD RID: 2557 RVA: 0x00033E30 File Offset: 0x00032030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632483, XrefRangeEnd = 632491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterUIElementSystem(IUIElementsUtility utility)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(utility);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.NativeMethodInfoPtr_RegisterUIElementSystem_Internal_Static_Void_IUIElementsUtility_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00033E7C File Offset: 0x0003207C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632514, RefRangeEnd = 632515, XrefRangeStart = 632491, XrefRangeEnd = 632514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TakeCapture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.NativeMethodInfoPtr_TakeCapture_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00033EB0 File Offset: 0x000320B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632538, RefRangeEnd = 632539, XrefRangeStart = 632515, XrefRangeEnd = 632538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseCapture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.NativeMethodInfoPtr_ReleaseCapture_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00033EE4 File Offset: 0x000320E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632564, RefRangeEnd = 632565, XrefRangeStart = 632539, XrefRangeEnd = 632564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndContainerGUIFromException(Exception exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.NativeMethodInfoPtr_EndContainerGUIFromException_Private_Static_Boolean_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00033F3C File Offset: 0x0003213C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632589, RefRangeEnd = 632590, XrefRangeStart = 632565, XrefRangeEnd = 632589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProcessEvent(int instanceID, IntPtr nativeEventPtr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nativeEventPtr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.NativeMethodInfoPtr_ProcessEvent_Private_Static_Boolean_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00033FA4 File Offset: 0x000321A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632613, RefRangeEnd = 632614, XrefRangeStart = 632590, XrefRangeEnd = 632613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CleanupRoots()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.NativeMethodInfoPtr_CleanupRoots_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00033FD8 File Offset: 0x000321D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632637, RefRangeEnd = 632638, XrefRangeStart = 632614, XrefRangeEnd = 632637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MakeCurrentIMGUIContainerDirty()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.NativeMethodInfoPtr_MakeCurrentIMGUIContainerDirty_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0003400C File Offset: 0x0003220C
		// Note: this type is marked as 'beforefieldinit'.
		static UIEventRegistration()
		{
			Il2CppClassPointerStore<UIEventRegistration>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UIEventRegistration");
			UIEventRegistration.NativeFieldInfoPtr_s_Utilities = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIEventRegistration>.NativeClassPtr, "s_Utilities");
			UIEventRegistration.NativeMethodInfoPtr_RegisterUIElementSystem_Internal_Static_Void_IUIElementsUtility_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration>.NativeClassPtr, 100664563);
			UIEventRegistration.NativeMethodInfoPtr_TakeCapture_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration>.NativeClassPtr, 100664564);
			UIEventRegistration.NativeMethodInfoPtr_ReleaseCapture_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration>.NativeClassPtr, 100664565);
			UIEventRegistration.NativeMethodInfoPtr_EndContainerGUIFromException_Private_Static_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration>.NativeClassPtr, 100664566);
			UIEventRegistration.NativeMethodInfoPtr_ProcessEvent_Private_Static_Boolean_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration>.NativeClassPtr, 100664567);
			UIEventRegistration.NativeMethodInfoPtr_CleanupRoots_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration>.NativeClassPtr, 100664568);
			UIEventRegistration.NativeMethodInfoPtr_MakeCurrentIMGUIContainerDirty_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration>.NativeClassPtr, 100664569);
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x000022B4 File Offset: 0x000004B4
		public UIEventRegistration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x000340D4 File Offset: 0x000322D4
		// (set) Token: 0x06000A07 RID: 2567 RVA: 0x000340FF File Offset: 0x000322FF
		public unsafe static List<IUIElementsUtility> s_Utilities
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIEventRegistration.NativeFieldInfoPtr_s_Utilities, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IUIElementsUtility>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIEventRegistration.NativeFieldInfoPtr_s_Utilities, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00003789 File Offset: 0x00001989
		public static void UpdateSchedulers()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00003789 File Offset: 0x00001989
		public static void RequestRepaintForPanels(Action<ScriptableObject> repaintCallback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400074A RID: 1866
		private static readonly IntPtr NativeFieldInfoPtr_s_Utilities;

		// Token: 0x0400074B RID: 1867
		private static readonly IntPtr NativeMethodInfoPtr_RegisterUIElementSystem_Internal_Static_Void_IUIElementsUtility_0;

		// Token: 0x0400074C RID: 1868
		private static readonly IntPtr NativeMethodInfoPtr_TakeCapture_Private_Static_Void_0;

		// Token: 0x0400074D RID: 1869
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseCapture_Private_Static_Void_0;

		// Token: 0x0400074E RID: 1870
		private static readonly IntPtr NativeMethodInfoPtr_EndContainerGUIFromException_Private_Static_Boolean_Exception_0;

		// Token: 0x0400074F RID: 1871
		private static readonly IntPtr NativeMethodInfoPtr_ProcessEvent_Private_Static_Boolean_Int32_IntPtr_0;

		// Token: 0x04000750 RID: 1872
		private static readonly IntPtr NativeMethodInfoPtr_CleanupRoots_Private_Static_Void_0;

		// Token: 0x04000751 RID: 1873
		private static readonly IntPtr NativeMethodInfoPtr_MakeCurrentIMGUIContainerDirty_Internal_Static_Void_0;

		// Token: 0x020000C8 RID: 200
		[ObfuscatedName("UnityEngine.UIElements.UIEventRegistration/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x06000A0A RID: 2570 RVA: 0x00034114 File Offset: 0x00032314
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A0B RID: 2571 RVA: 0x00034160 File Offset: 0x00032360
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632459, XrefRangeEnd = 632463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__1_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A0C RID: 2572 RVA: 0x000341A4 File Offset: 0x000323A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632463, XrefRangeEnd = 632467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__1_1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_1_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A0D RID: 2573 RVA: 0x000341E8 File Offset: 0x000323E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632467, XrefRangeEnd = 632471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __cctor_b__1_2(int i, IntPtr ptr)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr2;
				checked
				{
					ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr2 = ref i;
				}
				ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_2_Internal_Boolean_Int32_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000A0E RID: 2574 RVA: 0x00034260 File Offset: 0x00032460
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632471, XrefRangeEnd = 632475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__1_3()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_3_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A0F RID: 2575 RVA: 0x000342A4 File Offset: 0x000324A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632475, XrefRangeEnd = 632479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __cctor_b__1_4(Exception exception)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_4_Internal_Boolean_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A10 RID: 2576 RVA: 0x0003430C File Offset: 0x0003250C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632479, XrefRangeEnd = 632483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__1_5()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_5_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A11 RID: 2577 RVA: 0x00034350 File Offset: 0x00032550
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIEventRegistration>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664571);
				UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664572);
				UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_1_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664573);
				UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_2_Internal_Boolean_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664574);
				UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_3_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664575);
				UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_4_Internal_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664576);
				UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__1_5_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664577);
			}

			// Token: 0x06000A12 RID: 2578 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002FF RID: 767
			// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0003441C File Offset: 0x0003261C
			// (set) Token: 0x06000A14 RID: 2580 RVA: 0x00034447 File Offset: 0x00032647
			public unsafe static UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIEventRegistration.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000752 RID: 1874
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000753 RID: 1875
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000754 RID: 1876
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_0_Internal_Void_0;

			// Token: 0x04000755 RID: 1877
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_1_Internal_Void_0;

			// Token: 0x04000756 RID: 1878
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_2_Internal_Boolean_Int32_IntPtr_0;

			// Token: 0x04000757 RID: 1879
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_3_Internal_Void_0;

			// Token: 0x04000758 RID: 1880
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_4_Internal_Boolean_Exception_0;

			// Token: 0x04000759 RID: 1881
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__1_5_Internal_Void_0;
		}

		// Token: 0x020000C9 RID: 201
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
