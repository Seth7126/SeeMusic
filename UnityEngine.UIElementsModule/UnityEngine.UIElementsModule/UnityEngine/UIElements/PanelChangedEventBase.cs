using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000213 RID: 531
	public class PanelChangedEventBase<T> : EventBase<T> where T : PanelChangedEventBase<T>, new()
	{
		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x00080DD0 File Offset: 0x0007EFD0
		// (set) Token: 0x06001B17 RID: 6935 RVA: 0x00080E28 File Offset: 0x0007F028
		public unsafe IPanel originPanel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelChangedEventBase<T>.NativeMethodInfoPtr_get_originPanel_Public_get_IPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelChangedEventBase<T>.NativeMethodInfoPtr_set_originPanel_Private_set_Void_IPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x00080E84 File Offset: 0x0007F084
		// (set) Token: 0x06001B19 RID: 6937 RVA: 0x00080EDC File Offset: 0x0007F0DC
		public unsafe IPanel destinationPanel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelChangedEventBase<T>.NativeMethodInfoPtr_get_destinationPanel_Public_get_IPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelChangedEventBase<T>.NativeMethodInfoPtr_set_destinationPanel_Private_set_Void_IPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x00080F38 File Offset: 0x0007F138
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 648805, RefRangeEnd = 648807, XrefRangeStart = 648805, XrefRangeEnd = 648807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PanelChangedEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x00080F88 File Offset: 0x0007F188
		[CallerCount(0)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelChangedEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x00080FCC File Offset: 0x0007F1CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 651112, RefRangeEnd = 651114, XrefRangeStart = 651103, XrefRangeEnd = 651112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled(IPanel originPanel, IPanel destinationPanel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(originPanel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationPanel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelChangedEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_IPanel_IPanel_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x0008103C File Offset: 0x0007F23C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 648828, RefRangeEnd = 648832, XrefRangeStart = 648828, XrefRangeEnd = 648832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PanelChangedEventBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelChangedEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x00081088 File Offset: 0x0007F288
		// Note: this type is marked as 'beforefieldinit'.
		static PanelChangedEventBase()
		{
			Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PanelChangedEventBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr);
			PanelChangedEventBase<T>.NativeFieldInfoPtr_field_Private_IPanel_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr, "<originPanel>k__BackingField");
			PanelChangedEventBase<T>.NativeFieldInfoPtr_field_Private_IPanel_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr, "<destinationPanel>k__BackingField");
			PanelChangedEventBase<T>.NativeMethodInfoPtr_get_originPanel_Public_get_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr, 100666447);
			PanelChangedEventBase<T>.NativeMethodInfoPtr_set_originPanel_Private_set_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr, 100666448);
			PanelChangedEventBase<T>.NativeMethodInfoPtr_get_destinationPanel_Public_get_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr, 100666449);
			PanelChangedEventBase<T>.NativeMethodInfoPtr_set_destinationPanel_Private_set_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr, 100666450);
			PanelChangedEventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr, 100666451);
			PanelChangedEventBase<T>.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr, 100666452);
			PanelChangedEventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_IPanel_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr, 100666453);
			PanelChangedEventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelChangedEventBase<T>>.NativeClassPtr, 100666454);
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x00073A6B File Offset: 0x00071C6B
		public PanelChangedEventBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x000811BC File Offset: 0x0007F3BC
		// (set) Token: 0x06001B21 RID: 6945 RVA: 0x000811F0 File Offset: 0x0007F3F0
		public unsafe IPanel field_Private_IPanel_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelChangedEventBase<T>.NativeFieldInfoPtr_field_Private_IPanel_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelChangedEventBase<T>.NativeFieldInfoPtr_field_Private_IPanel_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x00081218 File Offset: 0x0007F418
		// (set) Token: 0x06001B23 RID: 6947 RVA: 0x0008124C File Offset: 0x0007F44C
		public unsafe IPanel field_Private_IPanel_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelChangedEventBase<T>.NativeFieldInfoPtr_field_Private_IPanel_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelChangedEventBase<T>.NativeFieldInfoPtr_field_Private_IPanel_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040012AC RID: 4780
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IPanel_0;

		// Token: 0x040012AD RID: 4781
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IPanel_1;

		// Token: 0x040012AE RID: 4782
		private static readonly IntPtr NativeMethodInfoPtr_get_originPanel_Public_get_IPanel_0;

		// Token: 0x040012AF RID: 4783
		private static readonly IntPtr NativeMethodInfoPtr_set_originPanel_Private_set_Void_IPanel_0;

		// Token: 0x040012B0 RID: 4784
		private static readonly IntPtr NativeMethodInfoPtr_get_destinationPanel_Public_get_IPanel_0;

		// Token: 0x040012B1 RID: 4785
		private static readonly IntPtr NativeMethodInfoPtr_set_destinationPanel_Private_set_Void_IPanel_0;

		// Token: 0x040012B2 RID: 4786
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x040012B3 RID: 4787
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x040012B4 RID: 4788
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_T_IPanel_IPanel_0;

		// Token: 0x040012B5 RID: 4789
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
