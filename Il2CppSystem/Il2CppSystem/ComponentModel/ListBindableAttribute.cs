using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002BC RID: 700
	public sealed class ListBindableAttribute : Attribute
	{
		// Token: 0x060028B0 RID: 10416 RVA: 0x000CB09C File Offset: 0x000C929C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 609383, RefRangeEnd = 609384, XrefRangeStart = 609382, XrefRangeEnd = 609383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListBindableAttribute(bool listBindable)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref listBindable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBindableAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x060028B1 RID: 10417 RVA: 0x000CB0FC File Offset: 0x000C92FC
		public unsafe bool ListBindable
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBindableAttribute.NativeMethodInfoPtr_get_ListBindable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x000CB14C File Offset: 0x000C934C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 609384, XrefRangeEnd = 609386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBindableAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x000CB1B4 File Offset: 0x000C93B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBindableAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x000CB204 File Offset: 0x000C9404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 609386, XrefRangeEnd = 609390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsDefaultAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListBindableAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x000CB254 File Offset: 0x000C9454
		// Note: this type is marked as 'beforefieldinit'.
		static ListBindableAttribute()
		{
			Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ListBindableAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr);
			ListBindableAttribute.NativeFieldInfoPtr_Yes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr, "Yes");
			ListBindableAttribute.NativeFieldInfoPtr_No = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr, "No");
			ListBindableAttribute.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr, "Default");
			ListBindableAttribute.NativeFieldInfoPtr__isDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr, "_isDefault");
			ListBindableAttribute.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr, "<ListBindable>k__BackingField");
			ListBindableAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr, 100668150);
			ListBindableAttribute.NativeMethodInfoPtr_get_ListBindable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr, 100668151);
			ListBindableAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr, 100668152);
			ListBindableAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr, 100668153);
			ListBindableAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListBindableAttribute>.NativeClassPtr, 100668154);
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x00003353 File Offset: 0x00001553
		public ListBindableAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x060028B7 RID: 10423 RVA: 0x000CB34C File Offset: 0x000C954C
		// (set) Token: 0x060028B8 RID: 10424 RVA: 0x000CB377 File Offset: 0x000C9577
		public unsafe static ListBindableAttribute Yes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListBindableAttribute.NativeFieldInfoPtr_Yes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListBindableAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListBindableAttribute.NativeFieldInfoPtr_Yes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x060028B9 RID: 10425 RVA: 0x000CB38C File Offset: 0x000C958C
		// (set) Token: 0x060028BA RID: 10426 RVA: 0x000CB3B7 File Offset: 0x000C95B7
		public unsafe static ListBindableAttribute No
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListBindableAttribute.NativeFieldInfoPtr_No, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListBindableAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListBindableAttribute.NativeFieldInfoPtr_No, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x060028BB RID: 10427 RVA: 0x000CB3CC File Offset: 0x000C95CC
		// (set) Token: 0x060028BC RID: 10428 RVA: 0x000CB3F7 File Offset: 0x000C95F7
		public unsafe static ListBindableAttribute Default
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ListBindableAttribute.NativeFieldInfoPtr_Default, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListBindableAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ListBindableAttribute.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x060028BD RID: 10429 RVA: 0x000CB40C File Offset: 0x000C960C
		// (set) Token: 0x060028BE RID: 10430 RVA: 0x000CB434 File Offset: 0x000C9634
		public unsafe bool _isDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListBindableAttribute.NativeFieldInfoPtr__isDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListBindableAttribute.NativeFieldInfoPtr__isDefault)) = value;
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x060028BF RID: 10431 RVA: 0x000CB458 File Offset: 0x000C9658
		// (set) Token: 0x060028C0 RID: 10432 RVA: 0x000CB480 File Offset: 0x000C9680
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListBindableAttribute.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListBindableAttribute.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04002024 RID: 8228
		private static readonly IntPtr NativeFieldInfoPtr_Yes;

		// Token: 0x04002025 RID: 8229
		private static readonly IntPtr NativeFieldInfoPtr_No;

		// Token: 0x04002026 RID: 8230
		private static readonly IntPtr NativeFieldInfoPtr_Default;

		// Token: 0x04002027 RID: 8231
		private static readonly IntPtr NativeFieldInfoPtr__isDefault;

		// Token: 0x04002028 RID: 8232
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04002029 RID: 8233
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x0400202A RID: 8234
		private static readonly IntPtr NativeMethodInfoPtr_get_ListBindable_Public_get_Boolean_0;

		// Token: 0x0400202B RID: 8235
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400202C RID: 8236
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400202D RID: 8237
		private static readonly IntPtr NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0;
	}
}
