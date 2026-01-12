using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002FB RID: 763
	public sealed class RefreshPropertiesAttribute : Attribute
	{
		// Token: 0x06002C41 RID: 11329 RVA: 0x000DE468 File Offset: 0x000DC668
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RefreshPropertiesAttribute(RefreshProperties refresh)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref refresh;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RefreshPropertiesAttribute.NativeMethodInfoPtr__ctor_Public_Void_RefreshProperties_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06002C42 RID: 11330 RVA: 0x000DE4C8 File Offset: 0x000DC6C8
		public unsafe RefreshProperties RefreshProperties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RefreshPropertiesAttribute.NativeMethodInfoPtr_get_RefreshProperties_Public_get_RefreshProperties_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x000DE518 File Offset: 0x000DC718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615183, XrefRangeEnd = 615185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RefreshPropertiesAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x000DE580 File Offset: 0x000DC780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RefreshPropertiesAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x000DE5D0 File Offset: 0x000DC7D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615185, XrefRangeEnd = 615209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsDefaultAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RefreshPropertiesAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002C46 RID: 11334 RVA: 0x000DE620 File Offset: 0x000DC820
		// Note: this type is marked as 'beforefieldinit'.
		static RefreshPropertiesAttribute()
		{
			Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "RefreshPropertiesAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr);
			RefreshPropertiesAttribute.NativeFieldInfoPtr_All = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr, "All");
			RefreshPropertiesAttribute.NativeFieldInfoPtr_Repaint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr, "Repaint");
			RefreshPropertiesAttribute.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr, "Default");
			RefreshPropertiesAttribute.NativeFieldInfoPtr_refresh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr, "refresh");
			RefreshPropertiesAttribute.NativeMethodInfoPtr__ctor_Public_Void_RefreshProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr, 100668625);
			RefreshPropertiesAttribute.NativeMethodInfoPtr_get_RefreshProperties_Public_get_RefreshProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr, 100668626);
			RefreshPropertiesAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr, 100668627);
			RefreshPropertiesAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr, 100668628);
			RefreshPropertiesAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RefreshPropertiesAttribute>.NativeClassPtr, 100668629);
		}

		// Token: 0x06002C47 RID: 11335 RVA: 0x00003353 File Offset: 0x00001553
		public RefreshPropertiesAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06002C48 RID: 11336 RVA: 0x000DE704 File Offset: 0x000DC904
		// (set) Token: 0x06002C49 RID: 11337 RVA: 0x000DE72F File Offset: 0x000DC92F
		public unsafe static RefreshPropertiesAttribute All
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RefreshPropertiesAttribute.NativeFieldInfoPtr_All, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RefreshPropertiesAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RefreshPropertiesAttribute.NativeFieldInfoPtr_All, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06002C4A RID: 11338 RVA: 0x000DE744 File Offset: 0x000DC944
		// (set) Token: 0x06002C4B RID: 11339 RVA: 0x000DE76F File Offset: 0x000DC96F
		public unsafe static RefreshPropertiesAttribute Repaint
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RefreshPropertiesAttribute.NativeFieldInfoPtr_Repaint, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RefreshPropertiesAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RefreshPropertiesAttribute.NativeFieldInfoPtr_Repaint, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06002C4C RID: 11340 RVA: 0x000DE784 File Offset: 0x000DC984
		// (set) Token: 0x06002C4D RID: 11341 RVA: 0x000DE7AF File Offset: 0x000DC9AF
		public unsafe static RefreshPropertiesAttribute Default
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RefreshPropertiesAttribute.NativeFieldInfoPtr_Default, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RefreshPropertiesAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RefreshPropertiesAttribute.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06002C4E RID: 11342 RVA: 0x000DE7C4 File Offset: 0x000DC9C4
		// (set) Token: 0x06002C4F RID: 11343 RVA: 0x000DE7EC File Offset: 0x000DC9EC
		public unsafe RefreshProperties refresh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RefreshPropertiesAttribute.NativeFieldInfoPtr_refresh);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RefreshPropertiesAttribute.NativeFieldInfoPtr_refresh)) = value;
			}
		}

		// Token: 0x0400229D RID: 8861
		private static readonly IntPtr NativeFieldInfoPtr_All;

		// Token: 0x0400229E RID: 8862
		private static readonly IntPtr NativeFieldInfoPtr_Repaint;

		// Token: 0x0400229F RID: 8863
		private static readonly IntPtr NativeFieldInfoPtr_Default;

		// Token: 0x040022A0 RID: 8864
		private static readonly IntPtr NativeFieldInfoPtr_refresh;

		// Token: 0x040022A1 RID: 8865
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RefreshProperties_0;

		// Token: 0x040022A2 RID: 8866
		private static readonly IntPtr NativeMethodInfoPtr_get_RefreshProperties_Public_get_RefreshProperties_0;

		// Token: 0x040022A3 RID: 8867
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040022A4 RID: 8868
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040022A5 RID: 8869
		private static readonly IntPtr NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0;
	}
}
