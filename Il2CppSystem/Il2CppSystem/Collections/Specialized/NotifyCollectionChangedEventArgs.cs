using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Collections.Specialized
{
	// Token: 0x02000320 RID: 800
	public class NotifyCollectionChangedEventArgs : EventArgs
	{
		// Token: 0x06002DEC RID: 11756 RVA: 0x000E6F38 File Offset: 0x000E5138
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 616225, RefRangeEnd = 616227, XrefRangeStart = 616219, XrefRangeEnd = 616225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyCollectionChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002DED RID: 11757 RVA: 0x000E6F98 File Offset: 0x000E5198
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 616234, RefRangeEnd = 616238, XrefRangeStart = 616227, XrefRangeEnd = 616234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, Object changedItem, int index)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(changedItem);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyCollectionChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DEE RID: 11758 RVA: 0x000E7020 File Offset: 0x000E5220
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 616252, RefRangeEnd = 616255, XrefRangeStart = 616238, XrefRangeEnd = 616252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, Object newItem, Object oldItem, int index)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newItem);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldItem);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyCollectionChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_Object_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DEF RID: 11759 RVA: 0x000E70C0 File Offset: 0x000E52C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 616260, RefRangeEnd = 616262, XrefRangeStart = 616255, XrefRangeEnd = 616260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList newItems, IList oldItems, int startingIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newItems);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldItems);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startingIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyCollectionChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_IList_IList_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DF0 RID: 11760 RVA: 0x000E7160 File Offset: 0x000E5360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616262, XrefRangeEnd = 616263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeAddOrRemove(NotifyCollectionChangedAction action, IList changedItems, int startingIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(changedItems);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startingIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyCollectionChangedEventArgs.NativeMethodInfoPtr_InitializeAddOrRemove_Private_Void_NotifyCollectionChangedAction_IList_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DF1 RID: 11761 RVA: 0x000E71E0 File Offset: 0x000E53E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 616263, XrefRangeEnd = 616270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeAdd(NotifyCollectionChangedAction action, IList newItems, int newStartingIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newItems);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newStartingIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyCollectionChangedEventArgs.NativeMethodInfoPtr_InitializeAdd_Private_Void_NotifyCollectionChangedAction_IList_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x000E7260 File Offset: 0x000E5460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 616277, RefRangeEnd = 616278, XrefRangeStart = 616270, XrefRangeEnd = 616277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeRemove(NotifyCollectionChangedAction action, IList oldItems, int oldStartingIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldItems);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldStartingIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyCollectionChangedEventArgs.NativeMethodInfoPtr_InitializeRemove_Private_Void_NotifyCollectionChangedAction_IList_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x000E72E0 File Offset: 0x000E54E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 616291, RefRangeEnd = 616293, XrefRangeStart = 616278, XrefRangeEnd = 616291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeMoveOrReplace(NotifyCollectionChangedAction action, IList newItems, IList oldItems, int startingIndex, int oldStartingIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newItems);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldItems);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startingIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldStartingIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyCollectionChangedEventArgs.NativeMethodInfoPtr_InitializeMoveOrReplace_Private_Void_NotifyCollectionChangedAction_IList_IList_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x000E738C File Offset: 0x000E558C
		// Note: this type is marked as 'beforefieldinit'.
		static NotifyCollectionChangedEventArgs()
		{
			Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Collections.Specialized", "NotifyCollectionChangedEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr);
			NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, "_action");
			NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__newItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, "_newItems");
			NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__oldItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, "_oldItems");
			NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__newStartingIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, "_newStartingIndex");
			NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__oldStartingIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, "_oldStartingIndex");
			NotifyCollectionChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, 100668857);
			NotifyCollectionChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, 100668858);
			NotifyCollectionChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_Object_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, 100668859);
			NotifyCollectionChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_IList_IList_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, 100668860);
			NotifyCollectionChangedEventArgs.NativeMethodInfoPtr_InitializeAddOrRemove_Private_Void_NotifyCollectionChangedAction_IList_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, 100668861);
			NotifyCollectionChangedEventArgs.NativeMethodInfoPtr_InitializeAdd_Private_Void_NotifyCollectionChangedAction_IList_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, 100668862);
			NotifyCollectionChangedEventArgs.NativeMethodInfoPtr_InitializeRemove_Private_Void_NotifyCollectionChangedAction_IList_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, 100668863);
			NotifyCollectionChangedEventArgs.NativeMethodInfoPtr_InitializeMoveOrReplace_Private_Void_NotifyCollectionChangedAction_IList_IList_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyCollectionChangedEventArgs>.NativeClassPtr, 100668864);
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x00031148 File Offset: 0x0002F348
		public NotifyCollectionChangedEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06002DF6 RID: 11766 RVA: 0x000E74C0 File Offset: 0x000E56C0
		// (set) Token: 0x06002DF7 RID: 11767 RVA: 0x000E74E8 File Offset: 0x000E56E8
		public unsafe NotifyCollectionChangedAction _action
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__action);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__action)) = value;
			}
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06002DF8 RID: 11768 RVA: 0x000E750C File Offset: 0x000E570C
		// (set) Token: 0x06002DF9 RID: 11769 RVA: 0x000E7540 File Offset: 0x000E5740
		public unsafe IList _newItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__newItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__newItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06002DFA RID: 11770 RVA: 0x000E7568 File Offset: 0x000E5768
		// (set) Token: 0x06002DFB RID: 11771 RVA: 0x000E759C File Offset: 0x000E579C
		public unsafe IList _oldItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__oldItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__oldItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06002DFC RID: 11772 RVA: 0x000E75C4 File Offset: 0x000E57C4
		// (set) Token: 0x06002DFD RID: 11773 RVA: 0x000E75EC File Offset: 0x000E57EC
		public unsafe int _newStartingIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__newStartingIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__newStartingIndex)) = value;
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06002DFE RID: 11774 RVA: 0x000E7610 File Offset: 0x000E5810
		// (set) Token: 0x06002DFF RID: 11775 RVA: 0x000E7638 File Offset: 0x000E5838
		public unsafe int _oldStartingIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__oldStartingIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyCollectionChangedEventArgs.NativeFieldInfoPtr__oldStartingIndex)) = value;
			}
		}

		// Token: 0x040023CA RID: 9162
		private static readonly IntPtr NativeFieldInfoPtr__action;

		// Token: 0x040023CB RID: 9163
		private static readonly IntPtr NativeFieldInfoPtr__newItems;

		// Token: 0x040023CC RID: 9164
		private static readonly IntPtr NativeFieldInfoPtr__oldItems;

		// Token: 0x040023CD RID: 9165
		private static readonly IntPtr NativeFieldInfoPtr__newStartingIndex;

		// Token: 0x040023CE RID: 9166
		private static readonly IntPtr NativeFieldInfoPtr__oldStartingIndex;

		// Token: 0x040023CF RID: 9167
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_0;

		// Token: 0x040023D0 RID: 9168
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_Object_Int32_0;

		// Token: 0x040023D1 RID: 9169
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_Object_Object_Int32_0;

		// Token: 0x040023D2 RID: 9170
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NotifyCollectionChangedAction_IList_IList_Int32_0;

		// Token: 0x040023D3 RID: 9171
		private static readonly IntPtr NativeMethodInfoPtr_InitializeAddOrRemove_Private_Void_NotifyCollectionChangedAction_IList_Int32_0;

		// Token: 0x040023D4 RID: 9172
		private static readonly IntPtr NativeMethodInfoPtr_InitializeAdd_Private_Void_NotifyCollectionChangedAction_IList_Int32_0;

		// Token: 0x040023D5 RID: 9173
		private static readonly IntPtr NativeMethodInfoPtr_InitializeRemove_Private_Void_NotifyCollectionChangedAction_IList_Int32_0;

		// Token: 0x040023D6 RID: 9174
		private static readonly IntPtr NativeMethodInfoPtr_InitializeMoveOrReplace_Private_Void_NotifyCollectionChangedAction_IList_IList_Int32_Int32_0;
	}
}
