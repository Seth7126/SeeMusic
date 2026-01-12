using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200016D RID: 365
	public class RepeatButton : TextElement
	{
		// Token: 0x060012EE RID: 4846 RVA: 0x0005C058 File Offset: 0x0005A258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642426, XrefRangeEnd = 642435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RepeatButton()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RepeatButton>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RepeatButton.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0005C0A4 File Offset: 0x0005A2A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 642445, RefRangeEnd = 642447, XrefRangeStart = 642435, XrefRangeEnd = 642445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RepeatButton(Action clickEvent, long delay, long interval)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RepeatButton>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clickEvent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interval;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RepeatButton.NativeMethodInfoPtr__ctor_Public_Void_Action_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0005C12C File Offset: 0x0005A32C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 642462, RefRangeEnd = 642464, XrefRangeStart = 642447, XrefRangeEnd = 642462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAction(Action clickEvent, long delay, long interval)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clickEvent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interval;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RepeatButton.NativeMethodInfoPtr_SetAction_Public_Void_Action_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0005C1AC File Offset: 0x0005A3AC
		// Note: this type is marked as 'beforefieldinit'.
		static RepeatButton()
		{
			Il2CppClassPointerStore<RepeatButton>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "RepeatButton");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RepeatButton>.NativeClassPtr);
			RepeatButton.NativeFieldInfoPtr_m_Clickable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RepeatButton>.NativeClassPtr, "m_Clickable");
			RepeatButton.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RepeatButton>.NativeClassPtr, "ussClassName");
			RepeatButton.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RepeatButton>.NativeClassPtr, 100665511);
			RepeatButton.NativeMethodInfoPtr__ctor_Public_Void_Action_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RepeatButton>.NativeClassPtr, 100665512);
			RepeatButton.NativeMethodInfoPtr_SetAction_Public_Void_Action_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RepeatButton>.NativeClassPtr, 100665513);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x00050068 File Offset: 0x0004E268
		public RepeatButton(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x0005C240 File Offset: 0x0005A440
		// (set) Token: 0x060012F4 RID: 4852 RVA: 0x0005C274 File Offset: 0x0005A474
		public unsafe Clickable m_Clickable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepeatButton.NativeFieldInfoPtr_m_Clickable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Clickable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepeatButton.NativeFieldInfoPtr_m_Clickable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0005C29C File Offset: 0x0005A49C
		// (set) Token: 0x060012F6 RID: 4854 RVA: 0x0005C2BC File Offset: 0x0005A4BC
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RepeatButton.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RepeatButton.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000D3E RID: 3390
		private static readonly IntPtr NativeFieldInfoPtr_m_Clickable;

		// Token: 0x04000D3F RID: 3391
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000D40 RID: 3392
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000D41 RID: 3393
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Action_Int64_Int64_0;

		// Token: 0x04000D42 RID: 3394
		private static readonly IntPtr NativeMethodInfoPtr_SetAction_Public_Void_Action_Int64_Int64_0;

		// Token: 0x0200016E RID: 366
		public new class UxmlFactory : UxmlFactory<RepeatButton, RepeatButton.UxmlTraits>
		{
			// Token: 0x060012F7 RID: 4855 RVA: 0x0005C2D4 File Offset: 0x0005A4D4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 642402, RefRangeEnd = 642403, XrefRangeStart = 642399, XrefRangeEnd = 642402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RepeatButton.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RepeatButton.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012F8 RID: 4856 RVA: 0x0005C31F File Offset: 0x0005A51F
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<RepeatButton.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RepeatButton>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RepeatButton.UxmlFactory>.NativeClassPtr);
				RepeatButton.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RepeatButton.UxmlFactory>.NativeClassPtr, 100665515);
			}

			// Token: 0x060012F9 RID: 4857 RVA: 0x0005C353 File Offset: 0x0005A553
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000D43 RID: 3395
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200016F RID: 367
		public new class UxmlTraits : TextElement.UxmlTraits
		{
			// Token: 0x060012FA RID: 4858 RVA: 0x0005C35C File Offset: 0x0005A55C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642403, XrefRangeEnd = 642409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bag);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RepeatButton.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012FB RID: 4859 RVA: 0x0005C3F8 File Offset: 0x0005A5F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 642409, XrefRangeEnd = 642426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RepeatButton.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RepeatButton.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012FC RID: 4860 RVA: 0x0005C444 File Offset: 0x0005A644
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<RepeatButton.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RepeatButton>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RepeatButton.UxmlTraits>.NativeClassPtr);
				RepeatButton.UxmlTraits.NativeFieldInfoPtr_m_Delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RepeatButton.UxmlTraits>.NativeClassPtr, "m_Delay");
				RepeatButton.UxmlTraits.NativeFieldInfoPtr_m_Interval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RepeatButton.UxmlTraits>.NativeClassPtr, "m_Interval");
				RepeatButton.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RepeatButton.UxmlTraits>.NativeClassPtr, 100665516);
				RepeatButton.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RepeatButton.UxmlTraits>.NativeClassPtr, 100665517);
			}

			// Token: 0x060012FD RID: 4861 RVA: 0x00050247 File Offset: 0x0004E447
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700059D RID: 1437
			// (get) Token: 0x060012FE RID: 4862 RVA: 0x0005C4C0 File Offset: 0x0005A6C0
			// (set) Token: 0x060012FF RID: 4863 RVA: 0x0005C4F4 File Offset: 0x0005A6F4
			public unsafe UxmlLongAttributeDescription m_Delay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepeatButton.UxmlTraits.NativeFieldInfoPtr_m_Delay);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlLongAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepeatButton.UxmlTraits.NativeFieldInfoPtr_m_Delay), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700059E RID: 1438
			// (get) Token: 0x06001300 RID: 4864 RVA: 0x0005C51C File Offset: 0x0005A71C
			// (set) Token: 0x06001301 RID: 4865 RVA: 0x0005C550 File Offset: 0x0005A750
			public unsafe UxmlLongAttributeDescription m_Interval
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepeatButton.UxmlTraits.NativeFieldInfoPtr_m_Interval);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlLongAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RepeatButton.UxmlTraits.NativeFieldInfoPtr_m_Interval), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000D44 RID: 3396
			private static readonly IntPtr NativeFieldInfoPtr_m_Delay;

			// Token: 0x04000D45 RID: 3397
			private static readonly IntPtr NativeFieldInfoPtr_m_Interval;

			// Token: 0x04000D46 RID: 3398
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000D47 RID: 3399
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
