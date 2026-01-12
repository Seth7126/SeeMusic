using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F6 RID: 246
	public class VisualElementPanelActivator : Object
	{
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0003A440 File Offset: 0x00038640
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x0003A490 File Offset: 0x00038690
		public unsafe bool isActive
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementPanelActivator.NativeMethodInfoPtr_get_isActive_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementPanelActivator.NativeMethodInfoPtr_set_isActive_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0003A4E4 File Offset: 0x000386E4
		// (set) Token: 0x06000B6E RID: 2926 RVA: 0x0003A534 File Offset: 0x00038734
		public unsafe bool isDetaching
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementPanelActivator.NativeMethodInfoPtr_get_isDetaching_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementPanelActivator.NativeMethodInfoPtr_set_isDetaching_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0003A588 File Offset: 0x00038788
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElementPanelActivator(IVisualElementPanelActivatable activatable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(activatable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementPanelActivator.NativeMethodInfoPtr__ctor_Public_Void_IVisualElementPanelActivatable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0003A5EC File Offset: 0x000387EC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 634087, RefRangeEnd = 634093, XrefRangeStart = 634061, XrefRangeEnd = 634087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetActive(bool action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementPanelActivator.NativeMethodInfoPtr_SetActive_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0003A640 File Offset: 0x00038840
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634098, RefRangeEnd = 634099, XrefRangeStart = 634093, XrefRangeEnd = 634098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendActivation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementPanelActivator.NativeMethodInfoPtr_SendActivation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0003A684 File Offset: 0x00038884
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634104, RefRangeEnd = 634106, XrefRangeStart = 634099, XrefRangeEnd = 634104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendDeactivation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementPanelActivator.NativeMethodInfoPtr_SendDeactivation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0003A6C8 File Offset: 0x000388C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634106, XrefRangeEnd = 634107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnter(AttachToPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementPanelActivator.NativeMethodInfoPtr_OnEnter_Private_Void_AttachToPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0003A724 File Offset: 0x00038924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634107, XrefRangeEnd = 634109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnLeave(DetachFromPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementPanelActivator.NativeMethodInfoPtr_OnLeave_Private_Void_DetachFromPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0003A780 File Offset: 0x00038980
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElementPanelActivator()
		{
			Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElementPanelActivator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr);
			VisualElementPanelActivator.NativeFieldInfoPtr_m_Activatable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, "m_Activatable");
			VisualElementPanelActivator.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, "<isActive>k__BackingField");
			VisualElementPanelActivator.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, "<isDetaching>k__BackingField");
			VisualElementPanelActivator.NativeMethodInfoPtr_get_isActive_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, 100664723);
			VisualElementPanelActivator.NativeMethodInfoPtr_set_isActive_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, 100664724);
			VisualElementPanelActivator.NativeMethodInfoPtr_get_isDetaching_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, 100664725);
			VisualElementPanelActivator.NativeMethodInfoPtr_set_isDetaching_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, 100664726);
			VisualElementPanelActivator.NativeMethodInfoPtr__ctor_Public_Void_IVisualElementPanelActivatable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, 100664727);
			VisualElementPanelActivator.NativeMethodInfoPtr_SetActive_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, 100664728);
			VisualElementPanelActivator.NativeMethodInfoPtr_SendActivation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, 100664729);
			VisualElementPanelActivator.NativeMethodInfoPtr_SendDeactivation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, 100664730);
			VisualElementPanelActivator.NativeMethodInfoPtr_OnEnter_Private_Void_AttachToPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, 100664731);
			VisualElementPanelActivator.NativeMethodInfoPtr_OnLeave_Private_Void_DetachFromPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementPanelActivator>.NativeClassPtr, 100664732);
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x000022B4 File Offset: 0x000004B4
		public VisualElementPanelActivator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0003A8B4 File Offset: 0x00038AB4
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x0003A8E8 File Offset: 0x00038AE8
		public unsafe IVisualElementPanelActivatable m_Activatable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementPanelActivator.NativeFieldInfoPtr_m_Activatable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IVisualElementPanelActivatable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementPanelActivator.NativeFieldInfoPtr_m_Activatable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0003A910 File Offset: 0x00038B10
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x0003A938 File Offset: 0x00038B38
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementPanelActivator.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementPanelActivator.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0003A95C File Offset: 0x00038B5C
		// (set) Token: 0x06000B7C RID: 2940 RVA: 0x0003A984 File Offset: 0x00038B84
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementPanelActivator.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualElementPanelActivator.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x04000857 RID: 2135
		private static readonly IntPtr NativeFieldInfoPtr_m_Activatable;

		// Token: 0x04000858 RID: 2136
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000859 RID: 2137
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400085A RID: 2138
		private static readonly IntPtr NativeMethodInfoPtr_get_isActive_Public_get_Boolean_0;

		// Token: 0x0400085B RID: 2139
		private static readonly IntPtr NativeMethodInfoPtr_set_isActive_Private_set_Void_Boolean_0;

		// Token: 0x0400085C RID: 2140
		private static readonly IntPtr NativeMethodInfoPtr_get_isDetaching_Public_get_Boolean_0;

		// Token: 0x0400085D RID: 2141
		private static readonly IntPtr NativeMethodInfoPtr_set_isDetaching_Private_set_Void_Boolean_0;

		// Token: 0x0400085E RID: 2142
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IVisualElementPanelActivatable_0;

		// Token: 0x0400085F RID: 2143
		private static readonly IntPtr NativeMethodInfoPtr_SetActive_Public_Void_Boolean_0;

		// Token: 0x04000860 RID: 2144
		private static readonly IntPtr NativeMethodInfoPtr_SendActivation_Public_Void_0;

		// Token: 0x04000861 RID: 2145
		private static readonly IntPtr NativeMethodInfoPtr_SendDeactivation_Public_Void_0;

		// Token: 0x04000862 RID: 2146
		private static readonly IntPtr NativeMethodInfoPtr_OnEnter_Private_Void_AttachToPanelEvent_0;

		// Token: 0x04000863 RID: 2147
		private static readonly IntPtr NativeMethodInfoPtr_OnLeave_Private_Void_DetachFromPanelEvent_0;
	}
}
