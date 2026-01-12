using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000109 RID: 265
	public sealed class SwitchLevelAttribute : Attribute
	{
		// Token: 0x06000E34 RID: 3636 RVA: 0x000492C0 File Offset: 0x000474C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578544, XrefRangeEnd = 578557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SwitchLevelAttribute(Type switchLevelType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SwitchLevelAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(switchLevelType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchLevelAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x00049324 File Offset: 0x00047524
		// (set) Token: 0x06000E36 RID: 3638 RVA: 0x0004937C File Offset: 0x0004757C
		public unsafe Type SwitchLevelType
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchLevelAttribute.NativeMethodInfoPtr_get_SwitchLevelType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 578557, XrefRangeEnd = 578569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SwitchLevelAttribute.NativeMethodInfoPtr_set_SwitchLevelType_Public_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x000493D8 File Offset: 0x000475D8
		// Note: this type is marked as 'beforefieldinit'.
		static SwitchLevelAttribute()
		{
			Il2CppClassPointerStore<SwitchLevelAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "SwitchLevelAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SwitchLevelAttribute>.NativeClassPtr);
			SwitchLevelAttribute.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SwitchLevelAttribute>.NativeClassPtr, "type");
			SwitchLevelAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchLevelAttribute>.NativeClassPtr, 100665025);
			SwitchLevelAttribute.NativeMethodInfoPtr_get_SwitchLevelType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchLevelAttribute>.NativeClassPtr, 100665026);
			SwitchLevelAttribute.NativeMethodInfoPtr_set_SwitchLevelType_Public_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SwitchLevelAttribute>.NativeClassPtr, 100665027);
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x00003353 File Offset: 0x00001553
		public SwitchLevelAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x00049458 File Offset: 0x00047658
		// (set) Token: 0x06000E3A RID: 3642 RVA: 0x0004948C File Offset: 0x0004768C
		public unsafe Type type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchLevelAttribute.NativeFieldInfoPtr_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SwitchLevelAttribute.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B10 RID: 2832
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04000B11 RID: 2833
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

		// Token: 0x04000B12 RID: 2834
		private static readonly IntPtr NativeMethodInfoPtr_get_SwitchLevelType_Public_get_Type_0;

		// Token: 0x04000B13 RID: 2835
		private static readonly IntPtr NativeMethodInfoPtr_set_SwitchLevelType_Public_set_Void_Type_0;
	}
}
