using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002F9 RID: 761
	public sealed class NotifyParentPropertyAttribute : Attribute
	{
		// Token: 0x06002C32 RID: 11314 RVA: 0x000DE0C0 File Offset: 0x000DC2C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotifyParentPropertyAttribute(bool notifyParent)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref notifyParent;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyParentPropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06002C33 RID: 11315 RVA: 0x000DE120 File Offset: 0x000DC320
		public unsafe bool NotifyParent
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyParentPropertyAttribute.NativeMethodInfoPtr_get_NotifyParent_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C34 RID: 11316 RVA: 0x000DE170 File Offset: 0x000DC370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615160, XrefRangeEnd = 615162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyParentPropertyAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C35 RID: 11317 RVA: 0x000DE1D8 File Offset: 0x000DC3D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyParentPropertyAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002C36 RID: 11318 RVA: 0x000DE228 File Offset: 0x000DC428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615162, XrefRangeEnd = 615183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsDefaultAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyParentPropertyAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x000DE278 File Offset: 0x000DC478
		// Note: this type is marked as 'beforefieldinit'.
		static NotifyParentPropertyAttribute()
		{
			Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "NotifyParentPropertyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr);
			NotifyParentPropertyAttribute.NativeFieldInfoPtr_Yes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr, "Yes");
			NotifyParentPropertyAttribute.NativeFieldInfoPtr_No = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr, "No");
			NotifyParentPropertyAttribute.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr, "Default");
			NotifyParentPropertyAttribute.NativeFieldInfoPtr_notifyParent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr, "notifyParent");
			NotifyParentPropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr, 100668619);
			NotifyParentPropertyAttribute.NativeMethodInfoPtr_get_NotifyParent_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr, 100668620);
			NotifyParentPropertyAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr, 100668621);
			NotifyParentPropertyAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr, 100668622);
			NotifyParentPropertyAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyParentPropertyAttribute>.NativeClassPtr, 100668623);
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x00003353 File Offset: 0x00001553
		public NotifyParentPropertyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06002C39 RID: 11321 RVA: 0x000DE35C File Offset: 0x000DC55C
		// (set) Token: 0x06002C3A RID: 11322 RVA: 0x000DE387 File Offset: 0x000DC587
		public unsafe static NotifyParentPropertyAttribute Yes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotifyParentPropertyAttribute.NativeFieldInfoPtr_Yes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NotifyParentPropertyAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotifyParentPropertyAttribute.NativeFieldInfoPtr_Yes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06002C3B RID: 11323 RVA: 0x000DE39C File Offset: 0x000DC59C
		// (set) Token: 0x06002C3C RID: 11324 RVA: 0x000DE3C7 File Offset: 0x000DC5C7
		public unsafe static NotifyParentPropertyAttribute No
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotifyParentPropertyAttribute.NativeFieldInfoPtr_No, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NotifyParentPropertyAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotifyParentPropertyAttribute.NativeFieldInfoPtr_No, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06002C3D RID: 11325 RVA: 0x000DE3DC File Offset: 0x000DC5DC
		// (set) Token: 0x06002C3E RID: 11326 RVA: 0x000DE407 File Offset: 0x000DC607
		public unsafe static NotifyParentPropertyAttribute Default
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotifyParentPropertyAttribute.NativeFieldInfoPtr_Default, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NotifyParentPropertyAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotifyParentPropertyAttribute.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06002C3F RID: 11327 RVA: 0x000DE41C File Offset: 0x000DC61C
		// (set) Token: 0x06002C40 RID: 11328 RVA: 0x000DE444 File Offset: 0x000DC644
		public unsafe bool notifyParent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyParentPropertyAttribute.NativeFieldInfoPtr_notifyParent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NotifyParentPropertyAttribute.NativeFieldInfoPtr_notifyParent)) = value;
			}
		}

		// Token: 0x04002290 RID: 8848
		private static readonly IntPtr NativeFieldInfoPtr_Yes;

		// Token: 0x04002291 RID: 8849
		private static readonly IntPtr NativeFieldInfoPtr_No;

		// Token: 0x04002292 RID: 8850
		private static readonly IntPtr NativeFieldInfoPtr_Default;

		// Token: 0x04002293 RID: 8851
		private static readonly IntPtr NativeFieldInfoPtr_notifyParent;

		// Token: 0x04002294 RID: 8852
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04002295 RID: 8853
		private static readonly IntPtr NativeMethodInfoPtr_get_NotifyParent_Public_get_Boolean_0;

		// Token: 0x04002296 RID: 8854
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04002297 RID: 8855
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04002298 RID: 8856
		private static readonly IntPtr NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0;
	}
}
