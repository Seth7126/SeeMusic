using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000242 RID: 578
	public class NavigateFocusRing : Object
	{
		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x00088508 File Offset: 0x00086708
		public unsafe FocusController focusController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.NativeMethodInfoPtr_get_focusController_Private_get_FocusController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusController>(intPtr3) : null;
			}
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x00088560 File Offset: 0x00086760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652361, XrefRangeEnd = 652369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NavigateFocusRing(VisualElement root)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x000885C4 File Offset: 0x000867C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652369, XrefRangeEnd = 652394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual FocusChangeDirection GetFocusChangeDirection(Focusable currentFocusable, EventBase e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentFocusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.NativeMethodInfoPtr_GetFocusChangeDirection_Public_Virtual_Final_New_FocusChangeDirection_Focusable_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr3) : null;
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x0008864C File Offset: 0x0008684C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652394, XrefRangeEnd = 652399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Focusable GetNextFocusable(Focusable currentFocusable, FocusChangeDirection direction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentFocusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(direction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NavigateFocusRing.NativeMethodInfoPtr_GetNextFocusable_Public_Virtual_New_Focusable_Focusable_FocusChangeDirection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x000886DC File Offset: 0x000868DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652399, XrefRangeEnd = 652471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Focusable GetNextFocusable2D(Focusable currentFocusable, NavigateFocusRing.ChangeDirection direction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentFocusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(direction);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.NativeMethodInfoPtr_GetNextFocusable2D_Private_Focusable_Focusable_ChangeDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x00088764 File Offset: 0x00086964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652471, XrefRangeEnd = 652475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsActive(VisualElement v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(v);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.NativeMethodInfoPtr_IsActive_Private_Static_Boolean_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x000887BC File Offset: 0x000869BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652475, XrefRangeEnd = 652477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNavigable(Focusable focusable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(focusable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.NativeMethodInfoPtr_IsNavigable_Private_Static_Boolean_Focusable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x00088814 File Offset: 0x00086A14
		// Note: this type is marked as 'beforefieldinit'.
		static NavigateFocusRing()
		{
			Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "NavigateFocusRing");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr);
			NavigateFocusRing.NativeFieldInfoPtr_Left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, "Left");
			NavigateFocusRing.NativeFieldInfoPtr_Right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, "Right");
			NavigateFocusRing.NativeFieldInfoPtr_Up = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, "Up");
			NavigateFocusRing.NativeFieldInfoPtr_Down = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, "Down");
			NavigateFocusRing.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, "Next");
			NavigateFocusRing.NativeFieldInfoPtr_Previous = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, "Previous");
			NavigateFocusRing.NativeFieldInfoPtr_m_Root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, "m_Root");
			NavigateFocusRing.NativeFieldInfoPtr_m_Ring = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, "m_Ring");
			NavigateFocusRing.NativeMethodInfoPtr_get_focusController_Private_get_FocusController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, 100666664);
			NavigateFocusRing.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, 100666665);
			NavigateFocusRing.NativeMethodInfoPtr_GetFocusChangeDirection_Public_Virtual_Final_New_FocusChangeDirection_Focusable_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, 100666666);
			NavigateFocusRing.NativeMethodInfoPtr_GetNextFocusable_Public_Virtual_New_Focusable_Focusable_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, 100666667);
			NavigateFocusRing.NativeMethodInfoPtr_GetNextFocusable2D_Private_Focusable_Focusable_ChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, 100666668);
			NavigateFocusRing.NativeMethodInfoPtr_IsActive_Private_Static_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, 100666669);
			NavigateFocusRing.NativeMethodInfoPtr_IsNavigable_Private_Static_Boolean_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, 100666670);
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x000022B4 File Offset: 0x000004B4
		public NavigateFocusRing(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x00088970 File Offset: 0x00086B70
		// (set) Token: 0x06001CE3 RID: 7395 RVA: 0x0008899B File Offset: 0x00086B9B
		public unsafe static NavigateFocusRing.ChangeDirection Left
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NavigateFocusRing.NativeFieldInfoPtr_Left, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NavigateFocusRing.ChangeDirection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NavigateFocusRing.NativeFieldInfoPtr_Left, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x000889B0 File Offset: 0x00086BB0
		// (set) Token: 0x06001CE5 RID: 7397 RVA: 0x000889DB File Offset: 0x00086BDB
		public unsafe static NavigateFocusRing.ChangeDirection Right
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NavigateFocusRing.NativeFieldInfoPtr_Right, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NavigateFocusRing.ChangeDirection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NavigateFocusRing.NativeFieldInfoPtr_Right, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x000889F0 File Offset: 0x00086BF0
		// (set) Token: 0x06001CE7 RID: 7399 RVA: 0x00088A1B File Offset: 0x00086C1B
		public unsafe static NavigateFocusRing.ChangeDirection Up
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NavigateFocusRing.NativeFieldInfoPtr_Up, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NavigateFocusRing.ChangeDirection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NavigateFocusRing.NativeFieldInfoPtr_Up, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x00088A30 File Offset: 0x00086C30
		// (set) Token: 0x06001CE9 RID: 7401 RVA: 0x00088A5B File Offset: 0x00086C5B
		public unsafe static NavigateFocusRing.ChangeDirection Down
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NavigateFocusRing.NativeFieldInfoPtr_Down, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NavigateFocusRing.ChangeDirection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NavigateFocusRing.NativeFieldInfoPtr_Down, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06001CEA RID: 7402 RVA: 0x00088A70 File Offset: 0x00086C70
		// (set) Token: 0x06001CEB RID: 7403 RVA: 0x00088A9B File Offset: 0x00086C9B
		public unsafe static NavigateFocusRing.ChangeDirection Next
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NavigateFocusRing.NativeFieldInfoPtr_Next, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NavigateFocusRing.ChangeDirection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NavigateFocusRing.NativeFieldInfoPtr_Next, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06001CEC RID: 7404 RVA: 0x00088AB0 File Offset: 0x00086CB0
		// (set) Token: 0x06001CED RID: 7405 RVA: 0x00088ADB File Offset: 0x00086CDB
		public unsafe static NavigateFocusRing.ChangeDirection Previous
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NavigateFocusRing.NativeFieldInfoPtr_Previous, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NavigateFocusRing.ChangeDirection>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NavigateFocusRing.NativeFieldInfoPtr_Previous, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06001CEE RID: 7406 RVA: 0x00088AF0 File Offset: 0x00086CF0
		// (set) Token: 0x06001CEF RID: 7407 RVA: 0x00088B24 File Offset: 0x00086D24
		public unsafe VisualElement m_Root
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.NativeFieldInfoPtr_m_Root);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.NativeFieldInfoPtr_m_Root), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06001CF0 RID: 7408 RVA: 0x00088B4C File Offset: 0x00086D4C
		// (set) Token: 0x06001CF1 RID: 7409 RVA: 0x00088B80 File Offset: 0x00086D80
		public unsafe VisualElementFocusRing m_Ring
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.NativeFieldInfoPtr_m_Ring);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElementFocusRing>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.NativeFieldInfoPtr_m_Ring), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040013C9 RID: 5065
		private static readonly IntPtr NativeFieldInfoPtr_Left;

		// Token: 0x040013CA RID: 5066
		private static readonly IntPtr NativeFieldInfoPtr_Right;

		// Token: 0x040013CB RID: 5067
		private static readonly IntPtr NativeFieldInfoPtr_Up;

		// Token: 0x040013CC RID: 5068
		private static readonly IntPtr NativeFieldInfoPtr_Down;

		// Token: 0x040013CD RID: 5069
		private static readonly IntPtr NativeFieldInfoPtr_Next;

		// Token: 0x040013CE RID: 5070
		private static readonly IntPtr NativeFieldInfoPtr_Previous;

		// Token: 0x040013CF RID: 5071
		private static readonly IntPtr NativeFieldInfoPtr_m_Root;

		// Token: 0x040013D0 RID: 5072
		private static readonly IntPtr NativeFieldInfoPtr_m_Ring;

		// Token: 0x040013D1 RID: 5073
		private static readonly IntPtr NativeMethodInfoPtr_get_focusController_Private_get_FocusController_0;

		// Token: 0x040013D2 RID: 5074
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_VisualElement_0;

		// Token: 0x040013D3 RID: 5075
		private static readonly IntPtr NativeMethodInfoPtr_GetFocusChangeDirection_Public_Virtual_Final_New_FocusChangeDirection_Focusable_EventBase_0;

		// Token: 0x040013D4 RID: 5076
		private static readonly IntPtr NativeMethodInfoPtr_GetNextFocusable_Public_Virtual_New_Focusable_Focusable_FocusChangeDirection_0;

		// Token: 0x040013D5 RID: 5077
		private static readonly IntPtr NativeMethodInfoPtr_GetNextFocusable2D_Private_Focusable_Focusable_ChangeDirection_0;

		// Token: 0x040013D6 RID: 5078
		private static readonly IntPtr NativeMethodInfoPtr_IsActive_Private_Static_Boolean_VisualElement_0;

		// Token: 0x040013D7 RID: 5079
		private static readonly IntPtr NativeMethodInfoPtr_IsNavigable_Private_Static_Boolean_Focusable_0;

		// Token: 0x02000243 RID: 579
		public class ChangeDirection : FocusChangeDirection
		{
			// Token: 0x06001CF2 RID: 7410 RVA: 0x00088BA8 File Offset: 0x00086DA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652289, XrefRangeEnd = 652293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ChangeDirection(int i)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NavigateFocusRing.ChangeDirection>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.ChangeDirection.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001CF3 RID: 7411 RVA: 0x00088C05 File Offset: 0x00086E05
			// Note: this type is marked as 'beforefieldinit'.
			static ChangeDirection()
			{
				Il2CppClassPointerStore<NavigateFocusRing.ChangeDirection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, "ChangeDirection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NavigateFocusRing.ChangeDirection>.NativeClassPtr);
				NavigateFocusRing.ChangeDirection.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing.ChangeDirection>.NativeClassPtr, 100666672);
			}

			// Token: 0x06001CF4 RID: 7412 RVA: 0x00038F7C File Offset: 0x0003717C
			public ChangeDirection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040013D8 RID: 5080
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;
		}

		// Token: 0x02000244 RID: 580
		public sealed class FocusableHierarchyTraversal : ValueType
		{
			// Token: 0x06001CF5 RID: 7413 RVA: 0x00088C3C File Offset: 0x00086E3C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 652303, RefRangeEnd = 652304, XrefRangeStart = 652293, XrefRangeEnd = 652303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ValidateHierarchyTraversal(VisualElement v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(v);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_ValidateHierarchyTraversal_Private_Boolean_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001CF6 RID: 7414 RVA: 0x00088CA8 File Offset: 0x00086EA8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 652311, RefRangeEnd = 652312, XrefRangeStart = 652304, XrefRangeEnd = 652311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ValidateElement(VisualElement v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(v);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_ValidateElement_Private_Boolean_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001CF7 RID: 7415 RVA: 0x00088D14 File Offset: 0x00086F14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652312, XrefRangeEnd = 652316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int Order(VisualElement a, VisualElement b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_Order_Private_Int32_VisualElement_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CF8 RID: 7416 RVA: 0x00088D98 File Offset: 0x00086F98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652316, XrefRangeEnd = 652319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int StrictOrder(VisualElement a, VisualElement b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_StrictOrder_Private_Int32_VisualElement_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CF9 RID: 7417 RVA: 0x00088E1C File Offset: 0x0008701C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 652343, RefRangeEnd = 652345, XrefRangeStart = 652319, XrefRangeEnd = 652343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int StrictOrder(Rect ra, Rect rb)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ra;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rb;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_StrictOrder_Private_Int32_Rect_Rect_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CFA RID: 7418 RVA: 0x00088E98 File Offset: 0x00087098
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 652352, RefRangeEnd = 652353, XrefRangeStart = 652345, XrefRangeEnd = 652352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int TieBreaker(Rect ra, Rect rb)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ra;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rb;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_TieBreaker_Private_Int32_Rect_Rect_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CFB RID: 7419 RVA: 0x00088F14 File Offset: 0x00087114
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 652358, RefRangeEnd = 652361, XrefRangeStart = 652353, XrefRangeEnd = 652358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VisualElement GetBestOverall(VisualElement candidate, VisualElement bestSoFar = null)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(candidate);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bestSoFar);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_GetBestOverall_Public_VisualElement_VisualElement_VisualElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}

			// Token: 0x06001CFC RID: 7420 RVA: 0x00088FA0 File Offset: 0x000871A0
			// Note: this type is marked as 'beforefieldinit'.
			static FocusableHierarchyTraversal()
			{
				Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NavigateFocusRing>.NativeClassPtr, "FocusableHierarchyTraversal");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr);
				NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_currentFocusable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr, "currentFocusable");
				NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_validRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr, "validRect");
				NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_firstPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr, "firstPass");
				NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr, "direction");
				NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_ValidateHierarchyTraversal_Private_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr, 100666673);
				NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_ValidateElement_Private_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr, 100666674);
				NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_Order_Private_Int32_VisualElement_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr, 100666675);
				NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_StrictOrder_Private_Int32_VisualElement_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr, 100666676);
				NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_StrictOrder_Private_Int32_Rect_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr, 100666677);
				NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_TieBreaker_Private_Int32_Rect_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr, 100666678);
				NavigateFocusRing.FocusableHierarchyTraversal.NativeMethodInfoPtr_GetBestOverall_Public_VisualElement_VisualElement_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr, 100666679);
			}

			// Token: 0x06001CFD RID: 7421 RVA: 0x0000679C File Offset: 0x0000499C
			public FocusableHierarchyTraversal(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001CFE RID: 7422 RVA: 0x000890A7 File Offset: 0x000872A7
			public FocusableHierarchyTraversal()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NavigateFocusRing.FocusableHierarchyTraversal>.NativeClassPtr))
			{
			}

			// Token: 0x170008AC RID: 2220
			// (get) Token: 0x06001CFF RID: 7423 RVA: 0x000890BC File Offset: 0x000872BC
			// (set) Token: 0x06001D00 RID: 7424 RVA: 0x000890F0 File Offset: 0x000872F0
			public unsafe VisualElement currentFocusable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_currentFocusable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_currentFocusable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008AD RID: 2221
			// (get) Token: 0x06001D01 RID: 7425 RVA: 0x00089118 File Offset: 0x00087318
			// (set) Token: 0x06001D02 RID: 7426 RVA: 0x00089140 File Offset: 0x00087340
			public unsafe Rect validRect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_validRect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_validRect)) = value;
				}
			}

			// Token: 0x170008AE RID: 2222
			// (get) Token: 0x06001D03 RID: 7427 RVA: 0x00089164 File Offset: 0x00087364
			// (set) Token: 0x06001D04 RID: 7428 RVA: 0x0008918C File Offset: 0x0008738C
			public unsafe bool firstPass
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_firstPass);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_firstPass)) = value;
				}
			}

			// Token: 0x170008AF RID: 2223
			// (get) Token: 0x06001D05 RID: 7429 RVA: 0x000891B0 File Offset: 0x000873B0
			// (set) Token: 0x06001D06 RID: 7430 RVA: 0x000891E4 File Offset: 0x000873E4
			public unsafe NavigateFocusRing.ChangeDirection direction
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_direction);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NavigateFocusRing.ChangeDirection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NavigateFocusRing.FocusableHierarchyTraversal.NativeFieldInfoPtr_direction), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040013D9 RID: 5081
			private static readonly IntPtr NativeFieldInfoPtr_currentFocusable;

			// Token: 0x040013DA RID: 5082
			private static readonly IntPtr NativeFieldInfoPtr_validRect;

			// Token: 0x040013DB RID: 5083
			private static readonly IntPtr NativeFieldInfoPtr_firstPass;

			// Token: 0x040013DC RID: 5084
			private static readonly IntPtr NativeFieldInfoPtr_direction;

			// Token: 0x040013DD RID: 5085
			private static readonly IntPtr NativeMethodInfoPtr_ValidateHierarchyTraversal_Private_Boolean_VisualElement_0;

			// Token: 0x040013DE RID: 5086
			private static readonly IntPtr NativeMethodInfoPtr_ValidateElement_Private_Boolean_VisualElement_0;

			// Token: 0x040013DF RID: 5087
			private static readonly IntPtr NativeMethodInfoPtr_Order_Private_Int32_VisualElement_VisualElement_0;

			// Token: 0x040013E0 RID: 5088
			private static readonly IntPtr NativeMethodInfoPtr_StrictOrder_Private_Int32_VisualElement_VisualElement_0;

			// Token: 0x040013E1 RID: 5089
			private static readonly IntPtr NativeMethodInfoPtr_StrictOrder_Private_Int32_Rect_Rect_0;

			// Token: 0x040013E2 RID: 5090
			private static readonly IntPtr NativeMethodInfoPtr_TieBreaker_Private_Int32_Rect_Rect_0;

			// Token: 0x040013E3 RID: 5091
			private static readonly IntPtr NativeMethodInfoPtr_GetBestOverall_Public_VisualElement_VisualElement_VisualElement_0;
		}
	}
}
