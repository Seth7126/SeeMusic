using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002BD RID: 701
	public class ListChangedEventArgs : EventArgs
	{
		// Token: 0x060028C1 RID: 10433 RVA: 0x000CB4A4 File Offset: 0x000C96A4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 609394, RefRangeEnd = 609404, XrefRangeStart = 609390, XrefRangeEnd = 609394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListChangedEventArgs(ListChangedType listChangedType, int newIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref listChangedType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x000CB514 File Offset: 0x000C9714
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 609409, RefRangeEnd = 609410, XrefRangeStart = 609404, XrefRangeEnd = 609409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListChangedEventArgs(ListChangedType listChangedType, int newIndex, PropertyDescriptor propDesc)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref listChangedType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propDesc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_Int32_PropertyDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x000CB59C File Offset: 0x000C979C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 609415, RefRangeEnd = 609424, XrefRangeStart = 609410, XrefRangeEnd = 609415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListChangedEventArgs(ListChangedType listChangedType, PropertyDescriptor propDesc)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref listChangedType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propDesc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_PropertyDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x000CB614 File Offset: 0x000C9814
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 609428, RefRangeEnd = 609429, XrefRangeStart = 609424, XrefRangeEnd = 609428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListChangedEventArgs(ListChangedType listChangedType, int newIndex, int oldIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref listChangedType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x060028C5 RID: 10437 RVA: 0x000CB698 File Offset: 0x000C9898
		public unsafe ListChangedType ListChangedType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListChangedEventArgs.NativeMethodInfoPtr_get_ListChangedType_Public_get_ListChangedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x060028C6 RID: 10438 RVA: 0x000CB6E8 File Offset: 0x000C98E8
		public unsafe int NewIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListChangedEventArgs.NativeMethodInfoPtr_get_NewIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x060028C7 RID: 10439 RVA: 0x000CB738 File Offset: 0x000C9938
		public unsafe int OldIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListChangedEventArgs.NativeMethodInfoPtr_get_OldIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x000CB788 File Offset: 0x000C9988
		// Note: this type is marked as 'beforefieldinit'.
		static ListChangedEventArgs()
		{
			Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ListChangedEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr);
			ListChangedEventArgs.NativeFieldInfoPtr_field_Private_ListChangedType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr, "<ListChangedType>k__BackingField");
			ListChangedEventArgs.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr, "<NewIndex>k__BackingField");
			ListChangedEventArgs.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr, "<OldIndex>k__BackingField");
			ListChangedEventArgs.NativeFieldInfoPtr_field_Private_PropertyDescriptor_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr, "<PropertyDescriptor>k__BackingField");
			ListChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr, 100668156);
			ListChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_Int32_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr, 100668157);
			ListChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_PropertyDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr, 100668158);
			ListChangedEventArgs.NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr, 100668159);
			ListChangedEventArgs.NativeMethodInfoPtr_get_ListChangedType_Public_get_ListChangedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr, 100668160);
			ListChangedEventArgs.NativeMethodInfoPtr_get_NewIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr, 100668161);
			ListChangedEventArgs.NativeMethodInfoPtr_get_OldIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListChangedEventArgs>.NativeClassPtr, 100668162);
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x00031148 File Offset: 0x0002F348
		public ListChangedEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x060028CA RID: 10442 RVA: 0x000CB894 File Offset: 0x000C9A94
		// (set) Token: 0x060028CB RID: 10443 RVA: 0x000CB8BC File Offset: 0x000C9ABC
		public unsafe ListChangedType field_Private_ListChangedType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListChangedEventArgs.NativeFieldInfoPtr_field_Private_ListChangedType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListChangedEventArgs.NativeFieldInfoPtr_field_Private_ListChangedType_0)) = value;
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x060028CC RID: 10444 RVA: 0x000CB8E0 File Offset: 0x000C9AE0
		// (set) Token: 0x060028CD RID: 10445 RVA: 0x000CB908 File Offset: 0x000C9B08
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListChangedEventArgs.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListChangedEventArgs.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x060028CE RID: 10446 RVA: 0x000CB92C File Offset: 0x000C9B2C
		// (set) Token: 0x060028CF RID: 10447 RVA: 0x000CB954 File Offset: 0x000C9B54
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListChangedEventArgs.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListChangedEventArgs.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x060028D0 RID: 10448 RVA: 0x000CB978 File Offset: 0x000C9B78
		// (set) Token: 0x060028D1 RID: 10449 RVA: 0x000CB9AC File Offset: 0x000C9BAC
		public unsafe PropertyDescriptor field_Private_PropertyDescriptor_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListChangedEventArgs.NativeFieldInfoPtr_field_Private_PropertyDescriptor_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListChangedEventArgs.NativeFieldInfoPtr_field_Private_PropertyDescriptor_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400202E RID: 8238
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ListChangedType_0;

		// Token: 0x0400202F RID: 8239
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04002030 RID: 8240
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x04002031 RID: 8241
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PropertyDescriptor_0;

		// Token: 0x04002032 RID: 8242
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_Int32_0;

		// Token: 0x04002033 RID: 8243
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_Int32_PropertyDescriptor_0;

		// Token: 0x04002034 RID: 8244
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_PropertyDescriptor_0;

		// Token: 0x04002035 RID: 8245
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ListChangedType_Int32_Int32_0;

		// Token: 0x04002036 RID: 8246
		private static readonly IntPtr NativeMethodInfoPtr_get_ListChangedType_Public_get_ListChangedType_0;

		// Token: 0x04002037 RID: 8247
		private static readonly IntPtr NativeMethodInfoPtr_get_NewIndex_Public_get_Int32_0;

		// Token: 0x04002038 RID: 8248
		private static readonly IntPtr NativeMethodInfoPtr_get_OldIndex_Public_get_Int32_0;
	}
}
