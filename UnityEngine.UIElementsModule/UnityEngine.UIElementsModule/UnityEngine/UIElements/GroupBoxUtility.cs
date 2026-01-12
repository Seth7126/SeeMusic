using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x02000033 RID: 51
	public static class GroupBoxUtility : Object
	{
		// Token: 0x06000258 RID: 600 RVA: 0x0000C8D8 File Offset: 0x0000AAD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622608, RefRangeEnd = 622609, XrefRangeStart = 622589, XrefRangeEnd = 622608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterGroupBoxOptionCallbacks<T>(this T option) where T : VisualElement
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = option;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref option;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GroupBoxUtility.MethodInfoStoreGeneric_RegisterGroupBoxOptionCallbacks_Public_Static_Void_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000C960 File Offset: 0x0000AB60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622625, RefRangeEnd = 622626, XrefRangeStart = 622609, XrefRangeEnd = 622625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnOptionSelected<T>(this T selectedOption) where T : VisualElement
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = selectedOption;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref selectedOption;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GroupBoxUtility.MethodInfoStoreGeneric_OnOptionSelected_Public_Static_Void_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000C9E8 File Offset: 0x0000ABE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622626, XrefRangeEnd = 622655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnOptionAttachToPanel(AttachToPanelEvent evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroupBoxUtility.NativeMethodInfoPtr_OnOptionAttachToPanel_Private_Static_Void_AttachToPanelEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000CA34 File Offset: 0x0000AC34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622655, XrefRangeEnd = 622678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnOptionDetachFromPanel(DetachFromPanelEvent evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroupBoxUtility.NativeMethodInfoPtr_OnOptionDetachFromPanel_Private_Static_Void_DetachFromPanelEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000CA80 File Offset: 0x0000AC80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 622745, RefRangeEnd = 622747, XrefRangeStart = 622678, XrefRangeEnd = 622745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IGroupManager FindOrCreateGroupManager(IGroupBox groupBox)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(groupBox);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroupBoxUtility.NativeMethodInfoPtr_FindOrCreateGroupManager_Private_Static_IGroupManager_IGroupBox_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IGroupManager>(intPtr3) : null;
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000CAE0 File Offset: 0x0000ACE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622747, XrefRangeEnd = 622758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnGroupBoxDetachedFromPanel(DetachFromPanelEvent evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroupBoxUtility.NativeMethodInfoPtr_OnGroupBoxDetachedFromPanel_Private_Static_Void_DetachFromPanelEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000CB2C File Offset: 0x0000AD2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622758, XrefRangeEnd = 622776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnPanelDestroyed(BaseVisualElementPanel panel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GroupBoxUtility.NativeMethodInfoPtr_OnPanelDestroyed_Private_Static_Void_BaseVisualElementPanel_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000CB78 File Offset: 0x0000AD78
		// Note: this type is marked as 'beforefieldinit'.
		static GroupBoxUtility()
		{
			Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "GroupBoxUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr);
			GroupBoxUtility.NativeFieldInfoPtr_s_GroupManagers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr, "s_GroupManagers");
			GroupBoxUtility.NativeFieldInfoPtr_s_GroupOptionManagerCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr, "s_GroupOptionManagerCache");
			GroupBoxUtility.NativeFieldInfoPtr_k_GenericGroupBoxType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr, "k_GenericGroupBoxType");
			GroupBoxUtility.NativeMethodInfoPtr_RegisterGroupBoxOptionCallbacks_Public_Static_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr, 100663550);
			GroupBoxUtility.NativeMethodInfoPtr_OnOptionSelected_Public_Static_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr, 100663551);
			GroupBoxUtility.NativeMethodInfoPtr_OnOptionAttachToPanel_Private_Static_Void_AttachToPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr, 100663552);
			GroupBoxUtility.NativeMethodInfoPtr_OnOptionDetachFromPanel_Private_Static_Void_DetachFromPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr, 100663553);
			GroupBoxUtility.NativeMethodInfoPtr_FindOrCreateGroupManager_Private_Static_IGroupManager_IGroupBox_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr, 100663554);
			GroupBoxUtility.NativeMethodInfoPtr_OnGroupBoxDetachedFromPanel_Private_Static_Void_DetachFromPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr, 100663555);
			GroupBoxUtility.NativeMethodInfoPtr_OnPanelDestroyed_Private_Static_Void_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr, 100663556);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x000022B4 File Offset: 0x000004B4
		public GroupBoxUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000CC70 File Offset: 0x0000AE70
		// (set) Token: 0x06000262 RID: 610 RVA: 0x0000CC9B File Offset: 0x0000AE9B
		public unsafe static Dictionary<IGroupBox, IGroupManager> s_GroupManagers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GroupBoxUtility.NativeFieldInfoPtr_s_GroupManagers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IGroupBox, IGroupManager>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GroupBoxUtility.NativeFieldInfoPtr_s_GroupManagers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		// (set) Token: 0x06000264 RID: 612 RVA: 0x0000CCDB File Offset: 0x0000AEDB
		public unsafe static Dictionary<IGroupBoxOption, IGroupManager> s_GroupOptionManagerCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GroupBoxUtility.NativeFieldInfoPtr_s_GroupOptionManagerCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IGroupBoxOption, IGroupManager>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GroupBoxUtility.NativeFieldInfoPtr_s_GroupOptionManagerCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
		// (set) Token: 0x06000266 RID: 614 RVA: 0x0000CD1B File Offset: 0x0000AF1B
		public unsafe static Type k_GenericGroupBoxType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GroupBoxUtility.NativeFieldInfoPtr_k_GenericGroupBoxType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GroupBoxUtility.NativeFieldInfoPtr_k_GenericGroupBoxType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00003789 File Offset: 0x00001989
		public static IGroupBoxOption GetSelectedOption(IGroupBox groupBox)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00003789 File Offset: 0x00001989
		public static IGroupManager GetGroupManager(IGroupBox groupBox)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeFieldInfoPtr_s_GroupManagers;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeFieldInfoPtr_s_GroupOptionManagerCache;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeFieldInfoPtr_k_GenericGroupBoxType;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_RegisterGroupBoxOptionCallbacks_Public_Static_Void_T_0;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeMethodInfoPtr_OnOptionSelected_Public_Static_Void_T_0;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_OnOptionAttachToPanel_Private_Static_Void_AttachToPanelEvent_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr_OnOptionDetachFromPanel_Private_Static_Void_DetachFromPanelEvent_0;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_FindOrCreateGroupManager_Private_Static_IGroupManager_IGroupBox_0;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeMethodInfoPtr_OnGroupBoxDetachedFromPanel_Private_Static_Void_DetachFromPanelEvent_0;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeMethodInfoPtr_OnPanelDestroyed_Private_Static_Void_BaseVisualElementPanel_0;

		// Token: 0x02000034 RID: 52
		private sealed class MethodInfoStoreGeneric_RegisterGroupBoxOptionCallbacks_Public_Static_Void_T_0<T>
		{
			// Token: 0x0400018D RID: 397
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GroupBoxUtility.NativeMethodInfoPtr_RegisterGroupBoxOptionCallbacks_Public_Static_Void_T_0, Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000035 RID: 53
		private sealed class MethodInfoStoreGeneric_OnOptionSelected_Public_Static_Void_T_0<T>
		{
			// Token: 0x0400018E RID: 398
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GroupBoxUtility.NativeMethodInfoPtr_OnOptionSelected_Public_Static_Void_T_0, Il2CppClassPointerStore<GroupBoxUtility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
