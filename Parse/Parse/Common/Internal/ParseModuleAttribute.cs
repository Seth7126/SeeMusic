using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Parse.Common.Internal
{
	// Token: 0x020000D7 RID: 215
	public class ParseModuleAttribute : Attribute
	{
		// Token: 0x060007ED RID: 2029 RVA: 0x0002A3C0 File Offset: 0x000285C0
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseModuleAttribute(Type ModuleType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseModuleAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ModuleType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x0002A424 File Offset: 0x00028624
		// (set) Token: 0x060007EF RID: 2031 RVA: 0x0002A47C File Offset: 0x0002867C
		public unsafe Type ModuleType
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleAttribute.NativeMethodInfoPtr_get_ModuleType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseModuleAttribute.NativeMethodInfoPtr_set_ModuleType_Private_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0002A4D8 File Offset: 0x000286D8
		// Note: this type is marked as 'beforefieldinit'.
		static ParseModuleAttribute()
		{
			Il2CppClassPointerStore<ParseModuleAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "ParseModuleAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseModuleAttribute>.NativeClassPtr);
			ParseModuleAttribute.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseModuleAttribute>.NativeClassPtr, "<ModuleType>k__BackingField");
			ParseModuleAttribute.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleAttribute>.NativeClassPtr, 100664254);
			ParseModuleAttribute.NativeMethodInfoPtr_get_ModuleType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleAttribute>.NativeClassPtr, 100664255);
			ParseModuleAttribute.NativeMethodInfoPtr_set_ModuleType_Private_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseModuleAttribute>.NativeClassPtr, 100664256);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x000047B0 File Offset: 0x000029B0
		public ParseModuleAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x0002A558 File Offset: 0x00028758
		// (set) Token: 0x060007F3 RID: 2035 RVA: 0x0002A58C File Offset: 0x0002878C
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseModuleAttribute.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseModuleAttribute.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000584 RID: 1412
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x04000585 RID: 1413
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;

		// Token: 0x04000586 RID: 1414
		private static readonly IntPtr NativeMethodInfoPtr_get_ModuleType_Public_get_Type_0;

		// Token: 0x04000587 RID: 1415
		private static readonly IntPtr NativeMethodInfoPtr_set_ModuleType_Private_set_Void_Type_0;
	}
}
