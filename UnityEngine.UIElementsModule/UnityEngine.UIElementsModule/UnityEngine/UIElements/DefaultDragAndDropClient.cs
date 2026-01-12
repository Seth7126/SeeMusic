using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020001AB RID: 427
	public class DefaultDragAndDropClient : DragAndDropData
	{
		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001765 RID: 5989 RVA: 0x0006E7F0 File Offset: 0x0006C9F0
		public unsafe override Object source
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647540, XrefRangeEnd = 647542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultDragAndDropClient.NativeMethodInfoPtr_get_source_Public_Virtual_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x0006E854 File Offset: 0x0006CA54
		[CallerCount(0)]
		public unsafe override Object GetGenericData(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultDragAndDropClient.NativeMethodInfoPtr_GetGenericData_Public_Virtual_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x0006E8CC File Offset: 0x0006CACC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647542, XrefRangeEnd = 647596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void StartDrag(StartDragArgs args, Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(args));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultDragAndDropClient.NativeMethodInfoPtr_StartDrag_Public_Virtual_Final_New_Void_StartDragArgs_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x0006E940 File Offset: 0x0006CB40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647596, XrefRangeEnd = 647605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateDrag(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultDragAndDropClient.NativeMethodInfoPtr_UpdateDrag_Public_Virtual_Final_New_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x0006E994 File Offset: 0x0006CB94
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AcceptDrag()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultDragAndDropClient.NativeMethodInfoPtr_AcceptDrag_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x0006E9D8 File Offset: 0x0006CBD8
		[CallerCount(0)]
		public unsafe virtual void SetVisualMode(DragVisualMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultDragAndDropClient.NativeMethodInfoPtr_SetVisualMode_Public_Virtual_Final_New_Void_DragVisualMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x0006EA2C File Offset: 0x0006CC2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647605, XrefRangeEnd = 647607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DragCleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultDragAndDropClient.NativeMethodInfoPtr_DragCleanup_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x0600176C RID: 5996 RVA: 0x0006EA70 File Offset: 0x0006CC70
		public unsafe virtual DragAndDropData data
		{
			[CallerCount(941)]
			[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultDragAndDropClient.NativeMethodInfoPtr_get_data_Public_Virtual_Final_New_get_DragAndDropData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DragAndDropData>(intPtr3) : null;
			}
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x0006EAC8 File Offset: 0x0006CCC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 647614, RefRangeEnd = 647616, XrefRangeStart = 647607, XrefRangeEnd = 647614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultDragAndDropClient()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultDragAndDropClient.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x0006EB14 File Offset: 0x0006CD14
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultDragAndDropClient()
		{
			Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DefaultDragAndDropClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr);
			DefaultDragAndDropClient.NativeFieldInfoPtr_m_GenericData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, "m_GenericData");
			DefaultDragAndDropClient.NativeFieldInfoPtr_m_DraggedInfoLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, "m_DraggedInfoLabel");
			DefaultDragAndDropClient.NativeFieldInfoPtr_m_VisualMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, "m_VisualMode");
			DefaultDragAndDropClient.NativeFieldInfoPtr_m_UnityObjectReferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, "m_UnityObjectReferences");
			DefaultDragAndDropClient.NativeMethodInfoPtr_get_source_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, 100665934);
			DefaultDragAndDropClient.NativeMethodInfoPtr_GetGenericData_Public_Virtual_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, 100665935);
			DefaultDragAndDropClient.NativeMethodInfoPtr_StartDrag_Public_Virtual_Final_New_Void_StartDragArgs_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, 100665936);
			DefaultDragAndDropClient.NativeMethodInfoPtr_UpdateDrag_Public_Virtual_Final_New_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, 100665937);
			DefaultDragAndDropClient.NativeMethodInfoPtr_AcceptDrag_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, 100665938);
			DefaultDragAndDropClient.NativeMethodInfoPtr_SetVisualMode_Public_Virtual_Final_New_Void_DragVisualMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, 100665939);
			DefaultDragAndDropClient.NativeMethodInfoPtr_DragCleanup_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, 100665940);
			DefaultDragAndDropClient.NativeMethodInfoPtr_get_data_Public_Virtual_Final_New_get_DragAndDropData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, 100665941);
			DefaultDragAndDropClient.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultDragAndDropClient>.NativeClassPtr, 100665942);
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x0006EC48 File Offset: 0x0006CE48
		public DefaultDragAndDropClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06001770 RID: 6000 RVA: 0x0006EC54 File Offset: 0x0006CE54
		// (set) Token: 0x06001771 RID: 6001 RVA: 0x0006EC88 File Offset: 0x0006CE88
		public unsafe Hashtable m_GenericData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDragAndDropClient.NativeFieldInfoPtr_m_GenericData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDragAndDropClient.NativeFieldInfoPtr_m_GenericData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001772 RID: 6002 RVA: 0x0006ECB0 File Offset: 0x0006CEB0
		// (set) Token: 0x06001773 RID: 6003 RVA: 0x0006ECE4 File Offset: 0x0006CEE4
		public unsafe Label m_DraggedInfoLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDragAndDropClient.NativeFieldInfoPtr_m_DraggedInfoLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Label>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDragAndDropClient.NativeFieldInfoPtr_m_DraggedInfoLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001774 RID: 6004 RVA: 0x0006ED0C File Offset: 0x0006CF0C
		// (set) Token: 0x06001775 RID: 6005 RVA: 0x0006ED34 File Offset: 0x0006CF34
		public unsafe DragVisualMode m_VisualMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDragAndDropClient.NativeFieldInfoPtr_m_VisualMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDragAndDropClient.NativeFieldInfoPtr_m_VisualMode)) = value;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001776 RID: 6006 RVA: 0x0006ED58 File Offset: 0x0006CF58
		// (set) Token: 0x06001777 RID: 6007 RVA: 0x0006ED8C File Offset: 0x0006CF8C
		public unsafe IEnumerable<Object> m_UnityObjectReferences
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDragAndDropClient.NativeFieldInfoPtr_m_UnityObjectReferences);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultDragAndDropClient.NativeFieldInfoPtr_m_UnityObjectReferences), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001778 RID: 6008 RVA: 0x0006EDB1 File Offset: 0x0006CFB1
		public override DragVisualMode visualMode
		{
			get
			{
				return this.m_VisualMode;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001779 RID: 6009 RVA: 0x0006EDB9 File Offset: 0x0006CFB9
		public override IEnumerable<Object> unityObjectReferences
		{
			get
			{
				return this.m_UnityObjectReferences;
			}
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x0006EDC1 File Offset: 0x0006CFC1
		public override void SetGenericData(string key, Object value)
		{
			this.m_GenericData[key] = value;
		}

		// Token: 0x04000FF2 RID: 4082
		private static readonly IntPtr NativeFieldInfoPtr_m_GenericData;

		// Token: 0x04000FF3 RID: 4083
		private static readonly IntPtr NativeFieldInfoPtr_m_DraggedInfoLabel;

		// Token: 0x04000FF4 RID: 4084
		private static readonly IntPtr NativeFieldInfoPtr_m_VisualMode;

		// Token: 0x04000FF5 RID: 4085
		private static readonly IntPtr NativeFieldInfoPtr_m_UnityObjectReferences;

		// Token: 0x04000FF6 RID: 4086
		private static readonly IntPtr NativeMethodInfoPtr_get_source_Public_Virtual_get_Object_0;

		// Token: 0x04000FF7 RID: 4087
		private static readonly IntPtr NativeMethodInfoPtr_GetGenericData_Public_Virtual_Object_String_0;

		// Token: 0x04000FF8 RID: 4088
		private static readonly IntPtr NativeMethodInfoPtr_StartDrag_Public_Virtual_Final_New_Void_StartDragArgs_Vector3_0;

		// Token: 0x04000FF9 RID: 4089
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDrag_Public_Virtual_Final_New_Void_Vector3_0;

		// Token: 0x04000FFA RID: 4090
		private static readonly IntPtr NativeMethodInfoPtr_AcceptDrag_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000FFB RID: 4091
		private static readonly IntPtr NativeMethodInfoPtr_SetVisualMode_Public_Virtual_Final_New_Void_DragVisualMode_0;

		// Token: 0x04000FFC RID: 4092
		private static readonly IntPtr NativeMethodInfoPtr_DragCleanup_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000FFD RID: 4093
		private static readonly IntPtr NativeMethodInfoPtr_get_data_Public_Virtual_Final_New_get_DragAndDropData_0;

		// Token: 0x04000FFE RID: 4094
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
