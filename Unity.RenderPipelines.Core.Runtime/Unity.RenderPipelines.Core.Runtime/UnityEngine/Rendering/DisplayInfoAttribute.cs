using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200008F RID: 143
	public class DisplayInfoAttribute : Attribute
	{
		// Token: 0x0600079D RID: 1949 RVA: 0x00023D94 File Offset: 0x00021F94
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisplayInfoAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisplayInfoAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayInfoAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00023DE0 File Offset: 0x00021FE0
		// Note: this type is marked as 'beforefieldinit'.
		static DisplayInfoAttribute()
		{
			Il2CppClassPointerStore<DisplayInfoAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DisplayInfoAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisplayInfoAttribute>.NativeClassPtr);
			DisplayInfoAttribute.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayInfoAttribute>.NativeClassPtr, "name");
			DisplayInfoAttribute.NativeFieldInfoPtr_order = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayInfoAttribute>.NativeClassPtr, "order");
			DisplayInfoAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayInfoAttribute>.NativeClassPtr, 100664016);
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x000020D4 File Offset: 0x000002D4
		public DisplayInfoAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00023E4C File Offset: 0x0002204C
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x00023E75 File Offset: 0x00022075
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayInfoAttribute.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayInfoAttribute.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00023E9C File Offset: 0x0002209C
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x00023EC4 File Offset: 0x000220C4
		public unsafe int order
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayInfoAttribute.NativeFieldInfoPtr_order);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayInfoAttribute.NativeFieldInfoPtr_order)) = value;
			}
		}

		// Token: 0x04000562 RID: 1378
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000563 RID: 1379
		private static readonly IntPtr NativeFieldInfoPtr_order;

		// Token: 0x04000564 RID: 1380
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
