using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x0200029E RID: 670
	public class CollectionChangeEventArgs : EventArgs
	{
		// Token: 0x0600277B RID: 10107 RVA: 0x000C48F8 File Offset: 0x000C2AF8
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 606730, RefRangeEnd = 606748, XrefRangeStart = 606725, XrefRangeEnd = 606730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CollectionChangeEventArgs(CollectionChangeAction action, Object element)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CollectionChangeEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(element);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionChangeEventArgs.NativeMethodInfoPtr__ctor_Public_Void_CollectionChangeAction_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x0600277C RID: 10108 RVA: 0x000C4970 File Offset: 0x000C2B70
		public unsafe virtual CollectionChangeAction Action
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionChangeEventArgs.NativeMethodInfoPtr_get_Action_Public_Virtual_New_get_CollectionChangeAction_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x0600277D RID: 10109 RVA: 0x000C49CC File Offset: 0x000C2BCC
		public unsafe virtual Object Element
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionChangeEventArgs.NativeMethodInfoPtr_get_Element_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x000C4A30 File Offset: 0x000C2C30
		// Note: this type is marked as 'beforefieldinit'.
		static CollectionChangeEventArgs()
		{
			Il2CppClassPointerStore<CollectionChangeEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "CollectionChangeEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CollectionChangeEventArgs>.NativeClassPtr);
			CollectionChangeEventArgs.NativeFieldInfoPtr_field_Private_CollectionChangeAction_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CollectionChangeEventArgs>.NativeClassPtr, "<Action>k__BackingField");
			CollectionChangeEventArgs.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CollectionChangeEventArgs>.NativeClassPtr, "<Element>k__BackingField");
			CollectionChangeEventArgs.NativeMethodInfoPtr__ctor_Public_Void_CollectionChangeAction_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionChangeEventArgs>.NativeClassPtr, 100667976);
			CollectionChangeEventArgs.NativeMethodInfoPtr_get_Action_Public_Virtual_New_get_CollectionChangeAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionChangeEventArgs>.NativeClassPtr, 100667977);
			CollectionChangeEventArgs.NativeMethodInfoPtr_get_Element_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionChangeEventArgs>.NativeClassPtr, 100667978);
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x00031148 File Offset: 0x0002F348
		public CollectionChangeEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06002780 RID: 10112 RVA: 0x000C4AC4 File Offset: 0x000C2CC4
		// (set) Token: 0x06002781 RID: 10113 RVA: 0x000C4AEC File Offset: 0x000C2CEC
		public unsafe CollectionChangeAction field_Private_CollectionChangeAction_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CollectionChangeEventArgs.NativeFieldInfoPtr_field_Private_CollectionChangeAction_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CollectionChangeEventArgs.NativeFieldInfoPtr_field_Private_CollectionChangeAction_0)) = value;
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06002782 RID: 10114 RVA: 0x000C4B10 File Offset: 0x000C2D10
		// (set) Token: 0x06002783 RID: 10115 RVA: 0x000C4B44 File Offset: 0x000C2D44
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CollectionChangeEventArgs.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CollectionChangeEventArgs.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001F55 RID: 8021
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CollectionChangeAction_0;

		// Token: 0x04001F56 RID: 8022
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04001F57 RID: 8023
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CollectionChangeAction_Object_0;

		// Token: 0x04001F58 RID: 8024
		private static readonly IntPtr NativeMethodInfoPtr_get_Action_Public_Virtual_New_get_CollectionChangeAction_0;

		// Token: 0x04001F59 RID: 8025
		private static readonly IntPtr NativeMethodInfoPtr_get_Element_Public_Virtual_New_get_Object_0;
	}
}
