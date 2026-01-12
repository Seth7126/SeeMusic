using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000003 RID: 3
	public sealed class CanvasGroup : Behaviour
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002110 File Offset: 0x00000310
		// (set) Token: 0x06000005 RID: 5 RVA: 0x00002160 File Offset: 0x00000360
		public unsafe float alpha
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1175812, RefRangeEnd = 1175825, XrefRangeStart = 1175810, XrefRangeEnd = 1175812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasGroup.NativeMethodInfoPtr_get_alpha_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(63)]
			[CachedScanResults(RefRangeStart = 1175827, RefRangeEnd = 1175890, XrefRangeStart = 1175825, XrefRangeEnd = 1175827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasGroup.NativeMethodInfoPtr_set_alpha_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000021B4 File Offset: 0x000003B4
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000023FE File Offset: 0x000005FE
		public unsafe bool interactable
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1175892, RefRangeEnd = 1175893, XrefRangeStart = 1175890, XrefRangeEnd = 1175892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasGroup.NativeMethodInfoPtr_get_interactable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				CanvasGroup.set_interactableDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002204 File Offset: 0x00000404
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002414 File Offset: 0x00000614
		public unsafe bool blocksRaycasts
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175893, XrefRangeEnd = 1175895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasGroup.NativeMethodInfoPtr_get_blocksRaycasts_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				CanvasGroup.set_blocksRaycastsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002254 File Offset: 0x00000454
		// (set) Token: 0x0600000E RID: 14 RVA: 0x0000242A File Offset: 0x0000062A
		public unsafe bool ignoreParentGroups
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1175897, RefRangeEnd = 1175899, XrefRangeStart = 1175895, XrefRangeEnd = 1175897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasGroup.NativeMethodInfoPtr_get_ignoreParentGroups_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				CanvasGroup.set_ignoreParentGroupsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022A4 File Offset: 0x000004A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sp;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventCamera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanvasGroup.NativeMethodInfoPtr_IsRaycastLocationValid_Public_Virtual_Final_New_Boolean_Vector2_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002320 File Offset: 0x00000520
		// Note: this type is marked as 'beforefieldinit'.
		static CanvasGroup()
		{
			Il2CppClassPointerStore<CanvasGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIModule.dll", "UnityEngine", "CanvasGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CanvasGroup>.NativeClassPtr);
			CanvasGroup.NativeMethodInfoPtr_get_alpha_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasGroup>.NativeClassPtr, 100663298);
			CanvasGroup.NativeMethodInfoPtr_set_alpha_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasGroup>.NativeClassPtr, 100663299);
			CanvasGroup.NativeMethodInfoPtr_get_interactable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasGroup>.NativeClassPtr, 100663300);
			CanvasGroup.NativeMethodInfoPtr_get_blocksRaycasts_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasGroup>.NativeClassPtr, 100663301);
			CanvasGroup.NativeMethodInfoPtr_get_ignoreParentGroups_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasGroup>.NativeClassPtr, 100663302);
			CanvasGroup.NativeMethodInfoPtr_IsRaycastLocationValid_Public_Virtual_Final_New_Boolean_Vector2_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanvasGroup>.NativeClassPtr, 100663303);
			CanvasGroup.set_interactableDelegateField = IL2CPP.ResolveICall<CanvasGroup.set_interactableDelegate>("UnityEngine.CanvasGroup::set_interactable");
			CanvasGroup.set_blocksRaycastsDelegateField = IL2CPP.ResolveICall<CanvasGroup.set_blocksRaycastsDelegate>("UnityEngine.CanvasGroup::set_blocksRaycasts");
			CanvasGroup.set_ignoreParentGroupsDelegateField = IL2CPP.ResolveICall<CanvasGroup.set_ignoreParentGroupsDelegate>("UnityEngine.CanvasGroup::set_ignoreParentGroups");
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023F5 File Offset: 0x000005F5
		public CanvasGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_get_alpha_Public_get_Single_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_set_alpha_Public_set_Void_Single_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_get_interactable_Public_get_Boolean_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_get_blocksRaycasts_Public_get_Boolean_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_get_ignoreParentGroups_Public_get_Boolean_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_IsRaycastLocationValid_Public_Virtual_Final_New_Boolean_Vector2_Camera_0;

		// Token: 0x04000008 RID: 8
		private static readonly CanvasGroup.set_interactableDelegate set_interactableDelegateField;

		// Token: 0x04000009 RID: 9
		private static readonly CanvasGroup.set_blocksRaycastsDelegate set_blocksRaycastsDelegateField;

		// Token: 0x0400000A RID: 10
		private static readonly CanvasGroup.set_ignoreParentGroupsDelegate set_ignoreParentGroupsDelegateField;

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000010 RID: 16
		private delegate void set_interactableDelegate(IntPtr @this, bool value);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x06000012 RID: 18
		private delegate void set_blocksRaycastsDelegate(IntPtr @this, bool value);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000014 RID: 20
		private delegate void set_ignoreParentGroupsDelegate(IntPtr @this, bool value);
	}
}
