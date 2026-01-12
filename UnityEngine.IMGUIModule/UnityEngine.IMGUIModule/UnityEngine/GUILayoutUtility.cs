using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngineInternal;

namespace UnityEngine
{
	// Token: 0x02000041 RID: 65
	public class GUILayoutUtility : Object
	{
		// Token: 0x06000308 RID: 776 RVA: 0x0000E538 File Offset: 0x0000C738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1086714, XrefRangeEnd = 1086719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect Internal_GetWindowRect(int windowID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref windowID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_Internal_GetWindowRect_Private_Static_Rect_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000E58C File Offset: 0x0000C78C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1086719, XrefRangeEnd = 1086724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_MoveWindow(int windowID, Rect r)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref windowID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref r;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_Internal_MoveWindow_Private_Static_Void_Int32_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0000E5E4 File Offset: 0x0000C7E4
		// (set) Token: 0x0600030B RID: 779 RVA: 0x0000E628 File Offset: 0x0000C828
		public unsafe static int unbalancedgroupscount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1086724, XrefRangeEnd = 1086728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_get_unbalancedgroupscount_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1086728, XrefRangeEnd = 1086732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_set_unbalancedgroupscount_Internal_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000E670 File Offset: 0x0000C870
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1086757, RefRangeEnd = 1086762, XrefRangeStart = 1086732, XrefRangeEnd = 1086757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUILayoutUtility.LayoutCache SelectIDList(int instanceID, bool isWindow)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isWindow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_SelectIDList_Internal_Static_LayoutCache_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutUtility.LayoutCache>(intPtr3) : null;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000E6DC File Offset: 0x0000C8DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086779, RefRangeEnd = 1086780, XrefRangeStart = 1086762, XrefRangeEnd = 1086779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Begin(int instanceID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_Begin_Internal_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000E724 File Offset: 0x0000C924
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086803, RefRangeEnd = 1086804, XrefRangeStart = 1086780, XrefRangeEnd = 1086803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginContainer(GUILayoutUtility.LayoutCache cache)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cache);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_BeginContainer_Internal_Static_Void_LayoutCache_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000E770 File Offset: 0x0000C970
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086821, RefRangeEnd = 1086822, XrefRangeStart = 1086804, XrefRangeEnd = 1086821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginWindow(int windowID, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref windowID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_BeginWindow_Internal_Static_Void_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000E7E8 File Offset: 0x0000C9E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1086831, RefRangeEnd = 1086833, XrefRangeStart = 1086822, XrefRangeEnd = 1086831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Layout()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_Layout_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000E81C File Offset: 0x0000CA1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086843, RefRangeEnd = 1086844, XrefRangeStart = 1086833, XrefRangeEnd = 1086843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LayoutFromEditorWindow()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_LayoutFromEditorWindow_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000E850 File Offset: 0x0000CA50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086854, RefRangeEnd = 1086855, XrefRangeStart = 1086844, XrefRangeEnd = 1086854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LayoutFromContainer(float w, float h)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref w;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref h;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_LayoutFromContainer_Internal_Static_Void_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000E8A8 File Offset: 0x0000CAA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086900, RefRangeEnd = 1086901, XrefRangeStart = 1086855, XrefRangeEnd = 1086900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LayoutFreeGroup(GUILayoutGroup toplevel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toplevel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_LayoutFreeGroup_Internal_Static_Void_GUILayoutGroup_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000E8F4 File Offset: 0x0000CAF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1086918, RefRangeEnd = 1086919, XrefRangeStart = 1086901, XrefRangeEnd = 1086918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LayoutSingleGroup(GUILayoutGroup i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_LayoutSingleGroup_Private_Static_Void_GUILayoutGroup_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000E940 File Offset: 0x0000CB40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1086928, RefRangeEnd = 1086930, XrefRangeStart = 1086919, XrefRangeEnd = 1086928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUILayoutGroup CreateGUILayoutGroupInstanceOfType(Type LayoutType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(LayoutType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_CreateGUILayoutGroupInstanceOfType_Private_Static_GUILayoutGroup_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutGroup>(intPtr3) : null;
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000E9A0 File Offset: 0x0000CBA0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1086966, RefRangeEnd = 1086971, XrefRangeStart = 1086930, XrefRangeEnd = 1086966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUILayoutGroup BeginLayoutGroup(GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options, Type layoutType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(style);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(layoutType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_BeginLayoutGroup_Internal_Static_GUILayoutGroup_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutGroup>(intPtr3) : null;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000EA30 File Offset: 0x0000CC30
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1086997, RefRangeEnd = 1087003, XrefRangeStart = 1086971, XrefRangeEnd = 1086997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndLayoutGroup()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_EndLayoutGroup_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000EA64 File Offset: 0x0000CC64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1087027, RefRangeEnd = 1087028, XrefRangeStart = 1087003, XrefRangeEnd = 1087027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GUILayoutGroup BeginLayoutArea(GUIStyle style, Type layoutType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(style);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(layoutType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_BeginLayoutArea_Internal_Static_GUILayoutGroup_GUIStyle_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutGroup>(intPtr3) : null;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000EADC File Offset: 0x0000CCDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087028, XrefRangeEnd = 1087032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect GetRect(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_GetRect_Public_Static_Rect_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000EB7C File Offset: 0x0000CD7C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1087079, RefRangeEnd = 1087089, XrefRangeStart = 1087032, XrefRangeEnd = 1087079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect DoGetRect(GUIContent content, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(content);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_DoGetRect_Private_Static_Rect_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000EC04 File Offset: 0x0000CE04
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1087097, RefRangeEnd = 1087103, XrefRangeStart = 1087089, XrefRangeEnd = 1087097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect GetRect(float width, float height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_GetRect_Public_Static_Rect_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000EC6C File Offset: 0x0000CE6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1087111, RefRangeEnd = 1087113, XrefRangeStart = 1087103, XrefRangeEnd = 1087111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect GetRect(float width, float height, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_GetRect_Public_Static_Rect_Single_Single_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000ED00 File Offset: 0x0000CF00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087113, XrefRangeEnd = 1087117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect GetRect(float width, float height, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options = null)
		{
			if (options == null)
			{
				options = new Il2CppReferenceArray<GUILayoutOption>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_GetRect_Public_Static_Rect_Single_Single_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000EDAC File Offset: 0x0000CFAC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1087139, RefRangeEnd = 1087145, XrefRangeStart = 1087117, XrefRangeEnd = 1087139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect DoGetRect(float minWidth, float maxWidth, float minHeight, float maxHeight, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxWidth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minHeight;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxHeight;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(style);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_DoGetRect_Private_Static_Rect_Single_Single_Single_Single_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000EE68 File Offset: 0x0000D068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1087153, RefRangeEnd = 1087154, XrefRangeStart = 1087145, XrefRangeEnd = 1087153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect GetLastRect()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_GetLastRect_Public_Static_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000EEAC File Offset: 0x0000D0AC
		public unsafe static GUIStyle spaceStyle
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1087173, RefRangeEnd = 1087176, XrefRangeStart = 1087154, XrefRangeEnd = 1087173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_get_spaceStyle_Internal_Static_get_GUIStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr3) : null;
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000EEF4 File Offset: 0x0000D0F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087176, XrefRangeEnd = 1087178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_GetWindowRect_Injected(int windowID, out Rect ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref windowID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_Internal_GetWindowRect_Injected_Private_Static_Void_Int32_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000EF50 File Offset: 0x0000D150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1087178, XrefRangeEnd = 1087180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_MoveWindow_Injected(int windowID, ref Rect r)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref windowID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &r;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.NativeMethodInfoPtr_Internal_MoveWindow_Injected_Private_Static_Void_Int32_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000EFA9 File Offset: 0x0000D1A9
		public static Rect GetRect(GUIContent content, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayoutUtility.GetRect(content, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000EFC1 File Offset: 0x0000D1C1
		public static Rect GetRect(float width, float height, params GUILayoutOption[] options)
		{
			return GUILayoutUtility.GetRect(width, height, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000EFD9 File Offset: 0x0000D1D9
		public static Rect GetRect(float width, float height, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayoutUtility.GetRect(width, height, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000EFF8 File Offset: 0x0000D1F8
		// Note: this type is marked as 'beforefieldinit'.
		static GUILayoutUtility()
		{
			Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.IMGUIModule.dll", "UnityEngine", "GUILayoutUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr);
			GUILayoutUtility.NativeFieldInfoPtr_s_StoredLayouts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, "s_StoredLayouts");
			GUILayoutUtility.NativeFieldInfoPtr_s_StoredWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, "s_StoredWindows");
			GUILayoutUtility.NativeFieldInfoPtr_current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, "current");
			GUILayoutUtility.NativeFieldInfoPtr_kDummyRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, "kDummyRect");
			GUILayoutUtility.NativeFieldInfoPtr_field_Private_Static_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, "<unbalancedgroupscount>k__BackingField");
			GUILayoutUtility.NativeFieldInfoPtr_s_SpaceStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, "s_SpaceStyle");
			GUILayoutUtility.NativeMethodInfoPtr_Internal_GetWindowRect_Private_Static_Rect_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663568);
			GUILayoutUtility.NativeMethodInfoPtr_Internal_MoveWindow_Private_Static_Void_Int32_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663569);
			GUILayoutUtility.NativeMethodInfoPtr_get_unbalancedgroupscount_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663570);
			GUILayoutUtility.NativeMethodInfoPtr_set_unbalancedgroupscount_Internal_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663571);
			GUILayoutUtility.NativeMethodInfoPtr_SelectIDList_Internal_Static_LayoutCache_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663572);
			GUILayoutUtility.NativeMethodInfoPtr_Begin_Internal_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663573);
			GUILayoutUtility.NativeMethodInfoPtr_BeginContainer_Internal_Static_Void_LayoutCache_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663574);
			GUILayoutUtility.NativeMethodInfoPtr_BeginWindow_Internal_Static_Void_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663575);
			GUILayoutUtility.NativeMethodInfoPtr_Layout_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663576);
			GUILayoutUtility.NativeMethodInfoPtr_LayoutFromEditorWindow_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663577);
			GUILayoutUtility.NativeMethodInfoPtr_LayoutFromContainer_Internal_Static_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663578);
			GUILayoutUtility.NativeMethodInfoPtr_LayoutFreeGroup_Internal_Static_Void_GUILayoutGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663579);
			GUILayoutUtility.NativeMethodInfoPtr_LayoutSingleGroup_Private_Static_Void_GUILayoutGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663580);
			GUILayoutUtility.NativeMethodInfoPtr_CreateGUILayoutGroupInstanceOfType_Private_Static_GUILayoutGroup_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663581);
			GUILayoutUtility.NativeMethodInfoPtr_BeginLayoutGroup_Internal_Static_GUILayoutGroup_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663582);
			GUILayoutUtility.NativeMethodInfoPtr_EndLayoutGroup_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663583);
			GUILayoutUtility.NativeMethodInfoPtr_BeginLayoutArea_Internal_Static_GUILayoutGroup_GUIStyle_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663584);
			GUILayoutUtility.NativeMethodInfoPtr_GetRect_Public_Static_Rect_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663585);
			GUILayoutUtility.NativeMethodInfoPtr_DoGetRect_Private_Static_Rect_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663586);
			GUILayoutUtility.NativeMethodInfoPtr_GetRect_Public_Static_Rect_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663587);
			GUILayoutUtility.NativeMethodInfoPtr_GetRect_Public_Static_Rect_Single_Single_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663588);
			GUILayoutUtility.NativeMethodInfoPtr_GetRect_Public_Static_Rect_Single_Single_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663589);
			GUILayoutUtility.NativeMethodInfoPtr_DoGetRect_Private_Static_Rect_Single_Single_Single_Single_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663590);
			GUILayoutUtility.NativeMethodInfoPtr_GetLastRect_Public_Static_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663591);
			GUILayoutUtility.NativeMethodInfoPtr_get_spaceStyle_Internal_Static_get_GUIStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663592);
			GUILayoutUtility.NativeMethodInfoPtr_Internal_GetWindowRect_Injected_Private_Static_Void_Int32_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663594);
			GUILayoutUtility.NativeMethodInfoPtr_Internal_MoveWindow_Injected_Private_Static_Void_Int32_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, 100663595);
			GUILayoutUtility.GetWindowsBounds_InjectedDelegateField = IL2CPP.ResolveICall<GUILayoutUtility.GetWindowsBounds_InjectedDelegate>("UnityEngine.GUILayoutUtility::GetWindowsBounds_Injected");
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000036CA File Offset: 0x000018CA
		public GUILayoutUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0000F2CC File Offset: 0x0000D4CC
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0000F2F7 File Offset: 0x0000D4F7
		public unsafe static Dictionary<int, GUILayoutUtility.LayoutCache> s_StoredLayouts
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUILayoutUtility.NativeFieldInfoPtr_s_StoredLayouts, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, GUILayoutUtility.LayoutCache>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUILayoutUtility.NativeFieldInfoPtr_s_StoredLayouts, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000F30C File Offset: 0x0000D50C
		// (set) Token: 0x0600032B RID: 811 RVA: 0x0000F337 File Offset: 0x0000D537
		public unsafe static Dictionary<int, GUILayoutUtility.LayoutCache> s_StoredWindows
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUILayoutUtility.NativeFieldInfoPtr_s_StoredWindows, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, GUILayoutUtility.LayoutCache>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUILayoutUtility.NativeFieldInfoPtr_s_StoredWindows, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000F34C File Offset: 0x0000D54C
		// (set) Token: 0x0600032D RID: 813 RVA: 0x0000F377 File Offset: 0x0000D577
		public unsafe static GUILayoutUtility.LayoutCache current
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUILayoutUtility.NativeFieldInfoPtr_current, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUILayoutUtility.LayoutCache>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUILayoutUtility.NativeFieldInfoPtr_current, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0000F38C File Offset: 0x0000D58C
		// (set) Token: 0x0600032F RID: 815 RVA: 0x0000F3AA File Offset: 0x0000D5AA
		public unsafe static Rect kDummyRect
		{
			get
			{
				Rect rect;
				IL2CPP.il2cpp_field_static_get_value(GUILayoutUtility.NativeFieldInfoPtr_kDummyRect, (void*)(&rect));
				return rect;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUILayoutUtility.NativeFieldInfoPtr_kDummyRect, (void*)(&value));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000330 RID: 816 RVA: 0x0000F3BC File Offset: 0x0000D5BC
		// (set) Token: 0x06000331 RID: 817 RVA: 0x0000F3DA File Offset: 0x0000D5DA
		public unsafe static int field_Private_Static_Int32_0
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(GUILayoutUtility.NativeFieldInfoPtr_field_Private_Static_Int32_0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUILayoutUtility.NativeFieldInfoPtr_field_Private_Static_Int32_0, (void*)(&value));
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000F3EC File Offset: 0x0000D5EC
		// (set) Token: 0x06000333 RID: 819 RVA: 0x0000F417 File Offset: 0x0000D617
		public unsafe static GUIStyle s_SpaceStyle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GUILayoutUtility.NativeFieldInfoPtr_s_SpaceStyle, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GUILayoutUtility.NativeFieldInfoPtr_s_SpaceStyle, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000F42C File Offset: 0x0000D62C
		public static Rect GetWindowsBounds()
		{
			Rect rect;
			GUILayoutUtility.GetWindowsBounds_Injected(out rect);
			return rect;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000F441 File Offset: 0x0000D641
		public static void CleanupRoots()
		{
			GUILayoutUtility.s_SpaceStyle = null;
			GUILayoutUtility.s_StoredLayouts.Clear();
			GUILayoutUtility.s_StoredWindows.Clear();
			GUILayoutUtility.current = new GUILayoutUtility.LayoutCache(-1);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x000037D1 File Offset: 0x000019D1
		public static void BeginGroup(string GroupName)
		{
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000037D1 File Offset: 0x000019D1
		public static void EndGroup(string groupName)
		{
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000F46C File Offset: 0x0000D66C
		public static float LayoutFromInspector(float width)
		{
			bool flag = GUILayoutUtility.current.topLevel != null && GUILayoutUtility.current.topLevel.windowID == -1;
			float num;
			if (flag)
			{
				GUILayoutUtility.current.topLevel.CalcWidth();
				GUILayoutUtility.current.topLevel.SetHorizontal(0f, width);
				GUILayoutUtility.current.topLevel.CalcHeight();
				GUILayoutUtility.current.topLevel.SetVertical(0f, Mathf.Min((float)Screen.height / GUIUtility.pixelsPerPoint, GUILayoutUtility.current.topLevel.maxHeight));
				float minHeight = GUILayoutUtility.current.topLevel.minHeight;
				GUILayoutUtility.LayoutFreeGroup(GUILayoutUtility.current.windows);
				num = minHeight;
			}
			else
			{
				bool flag2 = GUILayoutUtility.current.topLevel != null;
				if (flag2)
				{
					GUILayoutUtility.LayoutSingleGroup(GUILayoutUtility.current.topLevel);
				}
				num = 0f;
			}
			return num;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000F55C File Offset: 0x0000D75C
		public static GUILayoutGroup DoBeginLayoutArea(GUIStyle style, Type layoutType)
		{
			return GUILayoutUtility.BeginLayoutArea(style, layoutType);
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000F575 File Offset: 0x0000D775
		public static GUILayoutGroup topLevel
		{
			get
			{
				return GUILayoutUtility.current.topLevel;
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000F584 File Offset: 0x0000D784
		public static Rect GetRect(GUIContent content, GUIStyle style)
		{
			return GUILayoutUtility.DoGetRect(content, style, null);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000F5A0 File Offset: 0x0000D7A0
		public static Rect GetRect(float width, float height, GUIStyle style)
		{
			return GUILayoutUtility.DoGetRect(width, width, height, height, style, null);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000F5C0 File Offset: 0x0000D7C0
		public static Rect GetRect(float minWidth, float maxWidth, float minHeight, float maxHeight)
		{
			return GUILayoutUtility.DoGetRect(minWidth, maxWidth, minHeight, maxHeight, GUIStyle.none, null);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000F5E4 File Offset: 0x0000D7E4
		public static Rect GetRect(float minWidth, float maxWidth, float minHeight, float maxHeight, GUIStyle style)
		{
			return GUILayoutUtility.DoGetRect(minWidth, maxWidth, minHeight, maxHeight, style, null);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000F604 File Offset: 0x0000D804
		public static Rect GetRect(float minWidth, float maxWidth, float minHeight, float maxHeight, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayoutUtility.DoGetRect(minWidth, maxWidth, minHeight, maxHeight, GUIStyle.none, options);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000F626 File Offset: 0x0000D826
		public static Rect GetRect(float minWidth, float maxWidth, float minHeight, float maxHeight, params GUILayoutOption[] options)
		{
			return GUILayoutUtility.GetRect(minWidth, maxWidth, minHeight, maxHeight, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000F648 File Offset: 0x0000D848
		public static Rect GetRect(float minWidth, float maxWidth, float minHeight, float maxHeight, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayoutUtility.DoGetRect(minWidth, maxWidth, minHeight, maxHeight, style, options);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000F667 File Offset: 0x0000D867
		public static Rect GetRect(float minWidth, float maxWidth, float minHeight, float maxHeight, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayoutUtility.GetRect(minWidth, maxWidth, minHeight, maxHeight, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000F68C File Offset: 0x0000D88C
		public static Rect GetAspectRect(float aspect)
		{
			return GUILayoutUtility.DoGetAspectRect(aspect, null);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000F6A8 File Offset: 0x0000D8A8
		public static Rect GetAspectRect(float aspect, GUIStyle style)
		{
			return GUILayoutUtility.DoGetAspectRect(aspect, null);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000F6C4 File Offset: 0x0000D8C4
		public static Rect GetAspectRect(float aspect, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayoutUtility.DoGetAspectRect(aspect, options);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000F6DD File Offset: 0x0000D8DD
		public static Rect GetAspectRect(float aspect, params GUILayoutOption[] options)
		{
			return GUILayoutUtility.GetAspectRect(aspect, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000F6F4 File Offset: 0x0000D8F4
		public static Rect GetAspectRect(float aspect, GUIStyle style, Il2CppReferenceArray<GUILayoutOption> options)
		{
			return GUILayoutUtility.DoGetAspectRect(aspect, options);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000F70D File Offset: 0x0000D90D
		public static Rect GetAspectRect(float aspect, GUIStyle style, params GUILayoutOption[] options)
		{
			return GUILayoutUtility.GetAspectRect(aspect, style, new Il2CppReferenceArray<GUILayoutOption>(options));
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000F728 File Offset: 0x0000D928
		public static Rect DoGetAspectRect(float aspect, Il2CppReferenceArray<GUILayoutOption> options)
		{
			EventType type = Event.current.type;
			EventType eventType = type;
			Rect rect;
			if (eventType != EventType.Layout)
			{
				if (eventType != EventType.Used)
				{
					rect = GUILayoutUtility.current.topLevel.GetNext().rect;
				}
				else
				{
					rect = GUILayoutUtility.kDummyRect;
				}
			}
			else
			{
				GUILayoutUtility.current.topLevel.Add(new GUIAspectSizer(aspect, options));
				rect = GUILayoutUtility.kDummyRect;
			}
			return rect;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000F78F File Offset: 0x0000D98F
		public static void GetWindowsBounds_Injected(out Rect ret)
		{
			GUILayoutUtility.GetWindowsBounds_InjectedDelegateField(out ret);
		}

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeFieldInfoPtr_s_StoredLayouts;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeFieldInfoPtr_s_StoredWindows;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeFieldInfoPtr_current;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeFieldInfoPtr_kDummyRect;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Int32_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeFieldInfoPtr_s_SpaceStyle;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetWindowRect_Private_Static_Rect_Int32_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr_Internal_MoveWindow_Private_Static_Void_Int32_Rect_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr_get_unbalancedgroupscount_Internal_Static_get_Int32_0;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeMethodInfoPtr_set_unbalancedgroupscount_Internal_Static_set_Void_Int32_0;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeMethodInfoPtr_SelectIDList_Internal_Static_LayoutCache_Int32_Boolean_0;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_Begin_Internal_Static_Void_Int32_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr_BeginContainer_Internal_Static_Void_LayoutCache_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr_BeginWindow_Internal_Static_Void_Int32_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr_Layout_Internal_Static_Void_0;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr_LayoutFromEditorWindow_Internal_Static_Void_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr_LayoutFromContainer_Internal_Static_Void_Single_Single_0;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr_LayoutFreeGroup_Internal_Static_Void_GUILayoutGroup_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr_LayoutSingleGroup_Private_Static_Void_GUILayoutGroup_0;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr_CreateGUILayoutGroupInstanceOfType_Private_Static_GUILayoutGroup_Type_0;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeMethodInfoPtr_BeginLayoutGroup_Internal_Static_GUILayoutGroup_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_Type_0;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeMethodInfoPtr_EndLayoutGroup_Internal_Static_Void_0;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr_BeginLayoutArea_Internal_Static_GUILayoutGroup_GUIStyle_Type_0;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr_GetRect_Public_Static_Rect_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeMethodInfoPtr_DoGetRect_Private_Static_Rect_GUIContent_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeMethodInfoPtr_GetRect_Public_Static_Rect_Single_Single_0;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeMethodInfoPtr_GetRect_Public_Static_Rect_Single_Single_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr_GetRect_Public_Static_Rect_Single_Single_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr_DoGetRect_Private_Static_Rect_Single_Single_Single_Single_GUIStyle_Il2CppReferenceArray_1_GUILayoutOption_0;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_GetLastRect_Public_Static_Rect_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_get_spaceStyle_Internal_Static_get_GUIStyle_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetWindowRect_Injected_Private_Static_Void_Int32_byref_Rect_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_Internal_MoveWindow_Injected_Private_Static_Void_Int32_byref_Rect_0;

		// Token: 0x040001C9 RID: 457
		private static readonly GUILayoutUtility.GetWindowsBounds_InjectedDelegate GetWindowsBounds_InjectedDelegateField;

		// Token: 0x02000042 RID: 66
		public sealed class LayoutCache : Object
		{
			// Token: 0x1700006A RID: 106
			// (set) Token: 0x0600034B RID: 843 RVA: 0x0000F7A0 File Offset: 0x0000D9A0
			public unsafe int id
			{
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.LayoutCache.NativeMethodInfoPtr_set_id_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x0600034C RID: 844 RVA: 0x0000F7F4 File Offset: 0x0000D9F4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1086693, RefRangeEnd = 1086695, XrefRangeStart = 1086677, XrefRangeEnd = 1086693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LayoutCache(int instanceID = -1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GUILayoutUtility.LayoutCache>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instanceID;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.LayoutCache.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600034D RID: 845 RVA: 0x0000F854 File Offset: 0x0000DA54
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1086713, RefRangeEnd = 1086714, XrefRangeStart = 1086695, XrefRangeEnd = 1086713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ResetCursor()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GUILayoutUtility.LayoutCache.NativeMethodInfoPtr_ResetCursor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600034E RID: 846 RVA: 0x0000F898 File Offset: 0x0000DA98
			// Note: this type is marked as 'beforefieldinit'.
			static LayoutCache()
			{
				Il2CppClassPointerStore<GUILayoutUtility.LayoutCache>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GUILayoutUtility>.NativeClassPtr, "LayoutCache");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GUILayoutUtility.LayoutCache>.NativeClassPtr);
				GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutUtility.LayoutCache>.NativeClassPtr, "<id>k__BackingField");
				GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_topLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutUtility.LayoutCache>.NativeClassPtr, "topLevel");
				GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_layoutGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutUtility.LayoutCache>.NativeClassPtr, "layoutGroups");
				GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_windows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GUILayoutUtility.LayoutCache>.NativeClassPtr, "windows");
				GUILayoutUtility.LayoutCache.NativeMethodInfoPtr_set_id_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility.LayoutCache>.NativeClassPtr, 100663596);
				GUILayoutUtility.LayoutCache.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility.LayoutCache>.NativeClassPtr, 100663597);
				GUILayoutUtility.LayoutCache.NativeMethodInfoPtr_ResetCursor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GUILayoutUtility.LayoutCache>.NativeClassPtr, 100663598);
			}

			// Token: 0x0600034F RID: 847 RVA: 0x000036CA File Offset: 0x000018CA
			public LayoutCache(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x06000350 RID: 848 RVA: 0x0000F950 File Offset: 0x0000DB50
			// (set) Token: 0x06000351 RID: 849 RVA: 0x0000F978 File Offset: 0x0000DB78
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000352 RID: 850 RVA: 0x0000F99C File Offset: 0x0000DB9C
			// (set) Token: 0x06000353 RID: 851 RVA: 0x0000F9D0 File Offset: 0x0000DBD0
			public unsafe GUILayoutGroup topLevel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_topLevel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUILayoutGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_topLevel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x06000354 RID: 852 RVA: 0x0000F9F8 File Offset: 0x0000DBF8
			// (set) Token: 0x06000355 RID: 853 RVA: 0x0000FA2C File Offset: 0x0000DC2C
			public unsafe GenericStack layoutGroups
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_layoutGroups);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GenericStack>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_layoutGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x06000356 RID: 854 RVA: 0x0000FA54 File Offset: 0x0000DC54
			// (set) Token: 0x06000357 RID: 855 RVA: 0x0000FA88 File Offset: 0x0000DC88
			public unsafe GUILayoutGroup windows
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_windows);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUILayoutGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GUILayoutUtility.LayoutCache.NativeFieldInfoPtr_windows), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001CA RID: 458
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040001CB RID: 459
			private static readonly IntPtr NativeFieldInfoPtr_topLevel;

			// Token: 0x040001CC RID: 460
			private static readonly IntPtr NativeFieldInfoPtr_layoutGroups;

			// Token: 0x040001CD RID: 461
			private static readonly IntPtr NativeFieldInfoPtr_windows;

			// Token: 0x040001CE RID: 462
			private static readonly IntPtr NativeMethodInfoPtr_set_id_Private_set_Void_Int32_0;

			// Token: 0x040001CF RID: 463
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

			// Token: 0x040001D0 RID: 464
			private static readonly IntPtr NativeMethodInfoPtr_ResetCursor_Public_Void_0;
		}

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x06000359 RID: 857
		private delegate void GetWindowsBounds_InjectedDelegate([Out] IntPtr ret);
	}
}
